#!/usr/bin/env bash
# ==============================================================================
# CoreBiz Suite - Auto Launcher (macOS / Linux)
# ==============================================================================
# CÁCH DÙNG NHANH:
#   1. Bấm đúp file `run.command` trong Finder (hoặc chạy `./run.command`)
#      -> Chạy toàn bộ project đang bật `true` ở mục CẤU HÌNH bên dưới (mặc định cả 4).
#   2. Tinh chỉnh chạy từng project:
#      - Cách A: Sửa `true` / `false` ngay ở 4 dòng CẤU HÌNH bên dưới rồi lưu lại.
#      - Cách B: Chạy kèm tham số trong Terminal:
#          ./run.command all                 # Chạy cả 4 project
#          ./run.command erp                 # Chỉ chạy cụm ERP (Erp.Api + Erp.Web)
#          ./run.command public              # Chỉ chạy cụm Public (Public.Api + Public.Web)
#          ./run.command erp-api erp-web     # Tự ghép các project muốn chạy
#          ./run.command --pick              # Mở menu chọn từng project bằng số
#          ./run.command --stop              # Dừng các process CoreBiz đang chạy ngầm
# ==============================================================================

set -u

# ------------------------------------------------------------------------------
# [CẤU HÌNH MẶC ĐỊNH] Đổi true <-> false để bật/tắt từng project khi bấm chạy
# ------------------------------------------------------------------------------
RUN_ERP_API=true       # 1. CoreBiz.Erp.Api     -> http://localhost:5101/swagger
RUN_ERP_WEB=true       # 2. CoreBiz.Erp.Web     -> http://localhost:5201
RUN_PUBLIC_API=true    # 3. CoreBiz.Public.Api  -> http://localhost:5102/swagger
RUN_PUBLIC_WEB=true    # 4. CoreBiz.Public.Web  -> http://localhost:5202

AUTO_BUILD=true        # true: build 1 lần trước khi chạy | false: bỏ qua bước build
OPEN_BROWSER=false     # true: tự mở trình duyệt khi các port sẵn sàng
# ------------------------------------------------------------------------------

SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"
cd "$SCRIPT_DIR" || exit 1

if ! command -v dotnet >/dev/null 2>&1 && [ -x "/usr/local/share/dotnet/dotnet" ]; then
  export PATH="/usr/local/share/dotnet:$PATH"
fi
if [ -z "${HOME:-}" ] || [ ! -w "$HOME" ]; then
  export DOTNET_CLI_HOME="${DOTNET_CLI_HOME:-/tmp}"
fi

# Màu hiển thị trong terminal (tắt màu nếu không phải TTY)
if [ -t 1 ]; then
  C_RESET='\033[0m'
  C_BOLD='\033[1m'
  C_CYAN='\033[0;36m'
  C_GREEN='\033[0;32m'
  C_YELLOW='\033[0;33m'
  C_RED='\033[0;31m'
else
  C_RESET=''
  C_BOLD=''
  C_CYAN=''
  C_GREEN=''
  C_YELLOW=''
  C_RED=''
fi

ERP_API_PROJ="src/Erp/CoreBiz.Erp.Api/CoreBiz.Erp.Api.csproj"
ERP_WEB_PROJ="src/Erp/CoreBiz.Erp.Web/CoreBiz.Erp.Web.csproj"
PUBLIC_API_PROJ="src/Public/CoreBiz.Public.Api/CoreBiz.Public.Api.csproj"
PUBLIC_WEB_PROJ="src/Public/CoreBiz.Public.Web/CoreBiz.Public.Web.csproj"

PIDS=()
LABELS=()
PORTS=()
CLEANED_UP=false
DRY_RUN=false
PICK_MODE=false
STOP_MODE=false
EXPLICIT_SELECTION=false

print_help() {
  cat <<'EOF'
CoreBiz Suite Auto Launcher

Cách dùng:
  ./run.command                     Chạy theo cấu hình true/false đầu file (mặc định cả 4)
  ./run.command all                 Chạy tất cả 4 project
  ./run.command erp                 Chỉ chạy cụm ERP (Erp.Api + Erp.Web)
  ./run.command public              Chỉ chạy cụm Public (Public.Api + Public.Web)
  ./run.command <tên...>            Chọn lẻ từng project:
                                      erp-api | 1
                                      erp-web | 2
                                      public-api | 3
                                      public-web | 4
  ./run.command --pick   (-p)       Hiện menu tương tác để chọn project
  ./run.command --open   (-o)       Tự mở trình duyệt sau khi khởi động
  ./run.command --no-build          Bỏ qua bước build (chạy nhanh bản đã build)
  ./run.command --dry-run           Xem trước project sẽ chạy (không khởi động)
  ./run.command --stop              Dừng các project CoreBiz đang chạy trên port 5101-5202
  ./run.command --help   (-h)       Hiện hướng dẫn này

Ví dụ:
  ./run.command erp-api erp-web --open
  ./run.command 1 2
  ./run.command public --no-build
EOF
}

reset_all_toggles() {
  RUN_ERP_API=false
  RUN_ERP_WEB=false
  RUN_PUBLIC_API=false
  RUN_PUBLIC_WEB=false
}

enable_token() {
  local token
  token="$(printf '%s' "$1" | tr '[:upper:]' '[:lower:]')"
  case "$token" in
    all|4)
      if [ "$token" = "4" ]; then
        RUN_PUBLIC_WEB=true
      else
        RUN_ERP_API=true
        RUN_ERP_WEB=true
        RUN_PUBLIC_API=true
        RUN_PUBLIC_WEB=true
      fi
      ;;
    erp)
      RUN_ERP_API=true
      RUN_ERP_WEB=true
      ;;
    public|pub)
      RUN_PUBLIC_API=true
      RUN_PUBLIC_WEB=true
      ;;
    erp-api|erpapi|1)
      RUN_ERP_API=true
      ;;
    erp-web|erpweb|2)
      RUN_ERP_WEB=true
      ;;
    public-api|pub-api|publicapi|3)
      RUN_PUBLIC_API=true
      ;;
    public-web|pub-web|publicweb)
      RUN_PUBLIC_WEB=true
      ;;
    *)
      return 1
      ;;
  esac
  return 0
}

parse_args() {
  while [ "$#" -gt 0 ]; do
    case "$1" in
      -h|--help|help)
        print_help
        exit 0
        ;;
      -p|--pick|--menu|pick|menu)
        PICK_MODE=true
        ;;
      -o|--open)
        OPEN_BROWSER=true
        ;;
      --no-build)
        AUTO_BUILD=false
        ;;
      --dry-run)
        DRY_RUN=true
        ;;
      --stop|stop)
        STOP_MODE=true
        ;;
      all|erp|public|pub|erp-api|erpapi|erp-web|erpweb|public-api|pub-api|publicapi|public-web|pub-web|publicweb|1|2|3|4)
        if [ "$EXPLICIT_SELECTION" = false ]; then
          reset_all_toggles
          EXPLICIT_SELECTION=true
        fi
        enable_token "$1"
        ;;
      *)
        printf "${C_RED}Tham số không hợp lệ: %s${C_RESET}\n\n" "$1"
        print_help
        exit 1
        ;;
    esac
    shift
  done
}

run_interactive_pick() {
  printf "${C_BOLD}${C_CYAN}=== CHỌN PROJECT MUỐN CHẠY (CoreBiz Suite) ===${C_RESET}\n"
  printf "  [a] Tất cả 4 project (mặc định - nhấn Enter)\n"
  printf "  [e] Chỉ cụm ERP    (1 + 2: CoreBiz.Erp.Api + CoreBiz.Erp.Web)\n"
  printf "  [u] Chỉ cụm Public (3 + 4: CoreBiz.Public.Api + CoreBiz.Public.Web)\n"
  printf "  Hoặc gõ các số cách nhau bởi dấu cách (vd: 1 2 hoặc 2 4):\n"
  printf "    1) CoreBiz.Erp.Api     (http://localhost:5101)\n"
  printf "    2) CoreBiz.Erp.Web     (http://localhost:5201)\n"
  printf "    3) CoreBiz.Public.Api  (http://localhost:5102)\n"
  printf "    4) CoreBiz.Public.Web  (http://localhost:5202)\n"
  printf "\nLựa chọn của bạn [Enter = tất cả]: "

  local choice
  IFS= read -r choice

  if [ -z "$choice" ]; then
    reset_all_toggles
    enable_token "all"
    return 0
  fi

  reset_all_toggles
  local item matched=false
  # Tách theo khoảng trắng hoặc dấu phẩy
  choice="${choice//,/ }"
  for item in $choice; do
    case "$(printf '%s' "$item" | tr '[:upper:]' '[:lower:]')" in
      a|all)
        enable_token "all"
        matched=true
        ;;
      e|erp)
        enable_token "erp"
        matched=true
        ;;
      u|p|public)
        enable_token "public"
        matched=true
        ;;
      1|2|3|4|erp-api|erp-web|public-api|public-web)
        enable_token "$item"
        matched=true
        ;;
      *)
        printf "${C_RED}Không hiểu lựa chọn: '%s'${C_RESET}\n" "$item"
        exit 1
        ;;
    esac
  done

  if [ "$matched" = false ]; then
    printf "${C_RED}Chưa có project nào được chọn.${C_RESET}\n"
    exit 1
  fi
}

get_port_pids() {
  local port="$1"
  if command -v lsof >/dev/null 2>&1; then
    lsof -nP -iTCP:"$port" -sTCP:LISTEN -t 2>/dev/null || true
  fi
}

_kill_if_corebiz() {
  local pid="$1" port="$2" cmd="$3"
  case "$cmd" in
    *CoreBiz*|*dotnet*)
      printf "Đang dừng PID %s trên port %s (%s)...\n" "$pid" "$port" "$cmd"
      if ! kill -TERM "$pid" 2>/dev/null; then
        printf "${C_YELLOW}Không đủ quyền dừng PID %s trên port %s.${C_RESET}\n" "$pid" "$port"
        return 1
      fi
      sleep 0.4
      if kill -0 "$pid" 2>/dev/null; then
        kill -KILL "$pid" 2>/dev/null || true
      fi
      return 0
      ;;
    *)
      printf "${C_YELLOW}Bỏ qua PID %s trên port %s (không phải CoreBiz/dotnet: %s)${C_RESET}\n" "$pid" "$port" "$cmd"
      return 1
      ;;
  esac
}

stop_port_processes() {
  local port="$1"
  local line pid="" cmd="" stopped=1
  if ! command -v lsof >/dev/null 2>&1; then
    return 1
  fi

  while IFS= read -r line; do
    case "$line" in
      p*)
        if [ -n "$pid" ] && _kill_if_corebiz "$pid" "$port" "$cmd"; then
          stopped=0
        fi
        pid="${line#p}"
        cmd=""
        ;;
      c*)
        cmd="${line#c}"
        ;;
    esac
  done < <(lsof -nP -iTCP:"$port" -sTCP:LISTEN -F pc 2>/dev/null || true)

  if [ -n "$pid" ] && _kill_if_corebiz "$pid" "$port" "$cmd"; then
    stopped=0
  fi

  return $stopped
}

stop_all_corebiz() {
  local any_stopped=false p
  for p in 5101 5201 5102 5202; do
    if stop_port_processes "$p"; then
      any_stopped=true
    fi
  done
  if [ "$any_stopped" = true ]; then
    sleep 0.5
    printf "${C_GREEN}Đã gửi tín hiệu dừng cho các process CoreBiz.${C_RESET}\n"
  else
    printf "Không thấy project CoreBiz nào đang chạy trên các port 5101, 5201, 5102, 5202.\n"
  fi
}

check_port_free() {
  local name="$1"
  local port="$2"
  local pids
  pids="$(get_port_pids "$port")"
  if [ -n "$pids" ]; then
    printf "${C_RED}Lỗi: Port %s (%s) đang được dùng bởi PID: %s.${C_RESET}\n" "$port" "$name" "$(printf '%s' "$pids" | tr '\n' ' ')"
    printf "Hãy tắt tiến trình cũ hoặc chạy: ${C_BOLD}./run.command --stop${C_RESET}\n"
    return 1
  fi
  return 0
}

cleanup() {
  if [ "$CLEANED_UP" = true ]; then
    return
  fi
  CLEANED_UP=true

  if [ "${#PIDS[@]}" -gt 0 ]; then
    printf "\n${C_YELLOW}Đang dừng các project đang chạy...${C_RESET}\n"
    local pid
    for pid in "${PIDS[@]}"; do
      if kill -0 "$pid" 2>/dev/null; then
        pkill -TERM -P "$pid" 2>/dev/null || true
        kill -TERM "$pid" 2>/dev/null || true
      fi
    done
    sleep 0.6
    for pid in "${PIDS[@]}"; do
      if kill -0 "$pid" 2>/dev/null; then
        pkill -KILL -P "$pid" 2>/dev/null || true
        kill -KILL "$pid" 2>/dev/null || true
      fi
    done
    printf "${C_GREEN}Đã dừng xong tất cả project.${C_RESET}\n"
  fi
}

start_project() {
  local label="$1"
  local proj_path="$2"
  local url="$3"
  local port="$4"

  printf "${C_CYAN}[START]${C_RESET} %-20s -> %s\n" "$label" "$url"
  # Đã build ở bước trước (hoặc chạy với --no-build) để tránh xung đột file khi bật nhiều project cùng lúc
  dotnet run --no-build --project "$proj_path" --launch-profile http &
  local pid=$!
  PIDS+=("$pid")
  LABELS+=("$label")
  PORTS+=("$port")
}

wait_for_port() {
  local pid="$1"
  local label="$2"
  local port="$3"
  local tries=40
  while [ "$tries" -gt 0 ]; do
    if [ -n "$(get_port_pids "$port")" ]; then
      return 0
    fi
    if ! kill -0 "$pid" 2>/dev/null; then
      printf "${C_RED}[LỖI] %s đã thoát trước khi mở port %s.${C_RESET}\n" "$label" "$port"
      return 1
    fi
    sleep 0.25
    tries=$((tries - 1))
  done
  printf "${C_YELLOW}[CẢNH BÁO] %s chưa mở port %s sau thời gian chờ.${C_RESET}\n" "$label" "$port"
  return 0
}

open_url_if_mac() {
  local url="$1"
  if command -v open >/dev/null 2>&1; then
    open "$url" >/dev/null 2>&1 || true
  fi
}

# ==============================================================================
# MAIN
# ==============================================================================
parse_args "$@"

if [ "$STOP_MODE" = true ]; then
  stop_all_corebiz
  exit 0
fi

if [ "$PICK_MODE" = true ]; then
  run_interactive_pick
fi

if [ "$RUN_ERP_API" = false ] && [ "$RUN_ERP_WEB" = false ] && [ "$RUN_PUBLIC_API" = false ] && [ "$RUN_PUBLIC_WEB" = false ]; then
  printf "${C_RED}Không có project nào được bật! Hãy đặt ít nhất 1 biến thành true hoặc dùng ./run.command --pick${C_RESET}\n"
  exit 1
fi

printf "${C_BOLD}${C_CYAN}==================================================${C_RESET}\n"
printf "${C_BOLD}${C_CYAN}  CoreBiz Suite - Danh sách project sẽ khởi chạy${C_RESET}\n"
printf "${C_BOLD}${C_CYAN}==================================================${C_RESET}\n"
[ "$RUN_ERP_API" = true ]    && printf "  ${C_GREEN}✔${C_RESET} CoreBiz.Erp.Api     (http://localhost:5101/swagger)\n" || printf "  - CoreBiz.Erp.Api     (tắt)\n"
[ "$RUN_ERP_WEB" = true ]    && printf "  ${C_GREEN}✔${C_RESET} CoreBiz.Erp.Web     (http://localhost:5201)\n"         || printf "  - CoreBiz.Erp.Web     (tắt)\n"
[ "$RUN_PUBLIC_API" = true ] && printf "  ${C_GREEN}✔${C_RESET} CoreBiz.Public.Api  (http://localhost:5102/swagger)\n" || printf "  - CoreBiz.Public.Api  (tắt)\n"
[ "$RUN_PUBLIC_WEB" = true ] && printf "  ${C_GREEN}✔${C_RESET} CoreBiz.Public.Web  (http://localhost:5202)\n"         || printf "  - CoreBiz.Public.Web  (tắt)\n"
printf "${C_CYAN}--------------------------------------------------${C_RESET}\n"

if [ "$RUN_ERP_WEB" = true ] && [ "$RUN_ERP_API" = false ]; then
  printf "${C_YELLOW}Lưu ý: CoreBiz.Erp.Web chạy không có CoreBiz.Erp.Api (giao diện sẽ báo mất kết nối API).${C_RESET}\n"
fi
if [ "$RUN_PUBLIC_WEB" = true ] && [ "$RUN_PUBLIC_API" = false ]; then
  printf "${C_YELLOW}Lưu ý: CoreBiz.Public.Web chạy không có CoreBiz.Public.Api (sẽ hiển thị dữ liệu fallback tĩnh).${C_RESET}\n"
fi

if [ "$DRY_RUN" = true ]; then
  printf "${C_YELLOW}[DRY-RUN] Dừng ở bước kiểm tra, chưa khởi động server.${C_RESET}\n"
  exit 0
fi

if ! command -v dotnet >/dev/null 2>&1; then
  printf "${C_RED}Không tìm thấy lệnh 'dotnet'. Hãy kiểm tra cài đặt .NET SDK.${C_RESET}\n"
  exit 1
fi

# Kiểm tra port trống trước khi build/chạy
port_ok=true
[ "$RUN_ERP_API" = true ]    && { check_port_free "CoreBiz.Erp.Api" 5101    || port_ok=false; }
[ "$RUN_ERP_WEB" = true ]    && { check_port_free "CoreBiz.Erp.Web" 5201    || port_ok=false; }
[ "$RUN_PUBLIC_API" = true ] && { check_port_free "CoreBiz.Public.Api" 5102 || port_ok=false; }
[ "$RUN_PUBLIC_WEB" = true ] && { check_port_free "CoreBiz.Public.Web" 5202 || port_ok=false; }
if [ "$port_ok" = false ]; then
  exit 1
fi

if [ "$AUTO_BUILD" = true ]; then
  printf "${C_CYAN}Đang build CoreBiz.sln...${C_RESET}\n"
  if ! dotnet build "$SCRIPT_DIR/CoreBiz.sln" --nologo -v minimal; then
    printf "${C_RED}Build thất bại. Vui lòng kiểm tra lỗi ở trên.${C_RESET}\n"
    exit 1
  fi
fi

trap 'cleanup; exit 130' INT
trap 'cleanup; exit 143' TERM
trap cleanup EXIT

# Khởi động các API trước để Web kết nối sẵn sàng ngay khi lên
if [ "$RUN_ERP_API" = true ]; then
  start_project "CoreBiz.Erp.Api" "$ERP_API_PROJ" "http://localhost:5101/swagger" 5101
fi
if [ "$RUN_PUBLIC_API" = true ]; then
  start_project "CoreBiz.Public.Api" "$PUBLIC_API_PROJ" "http://localhost:5102/swagger" 5102
fi

if { [ "$RUN_ERP_API" = true ] && [ "$RUN_ERP_WEB" = true ]; } || { [ "$RUN_PUBLIC_API" = true ] && [ "$RUN_PUBLIC_WEB" = true ]; }; then
  sleep 1
fi

if [ "$RUN_ERP_WEB" = true ]; then
  start_project "CoreBiz.Erp.Web" "$ERP_WEB_PROJ" "http://localhost:5201" 5201
fi
if [ "$RUN_PUBLIC_WEB" = true ]; then
  start_project "CoreBiz.Public.Web" "$PUBLIC_WEB_PROJ" "http://localhost:5202" 5202
fi

# Đợi từng port lên và kiểm tra tiến trình không bị lỗi thoát sớm
idx=0
while [ "$idx" -lt "${#PIDS[@]}" ]; do
  if ! wait_for_port "${PIDS[$idx]}" "${LABELS[$idx]}" "${PORTS[$idx]}"; then
    exit 1
  fi
  idx=$((idx + 1))
done

printf "\n${C_BOLD}${C_GREEN}=== HỆ THỐNG ĐÃ KHỞI ĐỘNG ===${C_RESET}\n"
[ "$RUN_ERP_WEB" = true ]    && printf "  • Web ERP     : ${C_BOLD}http://localhost:5201${C_RESET}\n"
[ "$RUN_ERP_API" = true ]    && printf "  • API ERP     : ${C_BOLD}http://localhost:5101/swagger${C_RESET}\n"
[ "$RUN_PUBLIC_WEB" = true ] && printf "  • Web Public  : ${C_BOLD}http://localhost:5202${C_RESET}\n"
[ "$RUN_PUBLIC_API" = true ] && printf "  • API Public  : ${C_BOLD}http://localhost:5102/swagger${C_RESET}\n"
printf "${C_YELLOW}Nhấn Ctrl + C (hoặc đóng cửa sổ này) để tắt toàn bộ.${C_RESET}\n\n"

if [ "$OPEN_BROWSER" = true ]; then
  [ "$RUN_ERP_WEB" = true ]    && open_url_if_mac "http://localhost:5201"
  [ "$RUN_PUBLIC_WEB" = true ] && open_url_if_mac "http://localhost:5202"
  [ "$RUN_ERP_WEB" = false ] && [ "$RUN_ERP_API" = true ]       && open_url_if_mac "http://localhost:5101/swagger"
  [ "$RUN_PUBLIC_WEB" = false ] && [ "$RUN_PUBLIC_API" = true ] && open_url_if_mac "http://localhost:5102/swagger"
fi

wait
