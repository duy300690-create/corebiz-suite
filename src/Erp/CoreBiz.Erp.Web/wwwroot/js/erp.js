// =========================================================================
// ERP.JS — ĐIỀU KHIỂN KHUNG GIAO DIỆN CHUNG (LÀM MỚI DATA, SIDEBAR, CTRL+K, LỌC BẢNG)
// (Toàn bộ hàm jQuery dùng chung đã nằm gọn trong common-jq.js)
// =========================================================================

function escapeHtmlSafe(text) {
    return String(text ?? '')
        .replace(/&/g, '&amp;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;');
}

function chuanHoaTimKiem(text) {
    return String(text ?? '')
        .toLowerCase()
        .normalize('NFD')
        .replace(/[\u0300-\u036f]/g, '')
        .replace(/đ/g, 'd')
        .trim();
}

function renderKetQuaTraCuuNhanh(danhSach, tuKhoa) {
    const lang = window.NgonNgu || {};
    if (!danhSach || danhSach.length === 0) {
        $('#globalSearchResults').html(
            '<div class="alert alert-light border mb-0 text-center text-muted">' +
            '<i class="bi bi-search me-1"></i>' + (lang.zeroRecords || 'Không tìm thấy mã phù hợp') +
            '</div>'
        );
        return;
    }

    // Nhóm kết quả theo từng màn hình (ModuleName)
    const nhomMap = new Map();
    danhSach.forEach(function (muc) {
        const key = muc.moduleName || 'Khác';
        if (!nhomMap.has(key)) nhomMap.set(key, []);
        nhomMap.get(key).push(muc);
    });

    let html = '';
    if (!tuKhoa) {
        html += '<div class="small text-muted mb-2"><i class="bi bi-info-circle me-1"></i>Danh sách mã tiêu biểu theo từng màn hình — bấm vào mã bất kỳ để đi tới màn hình và tự lọc đúng mã đó:</div>';
    } else {
        html += '<div class="small text-muted mb-2">Tìm thấy <strong>' + danhSach.length + '</strong> kết quả phù hợp — bấm để đi tới màn hình và lọc đúng mã:</div>';
    }

    nhomMap.forEach(function (items, tenManHinh) {
        html += '<div class="mb-3">';
        html += '  <div class="d-flex justify-content-between align-items-center bg-light border rounded-top px-3 py-1">';
        html += '    <span class="fw-bold small text-primary"><i class="bi bi-window me-1"></i>' + escapeHtmlSafe(tenManHinh) + '</span>';
        html += '    <span class="badge bg-secondary-subtle text-secondary">' + items.length + ' mã</span>';
        html += '  </div>';
        html += '  <div class="list-group list-group-flush border border-top-0 rounded-bottom">';
        items.forEach(function (muc) {
            html += '<a href="' + escapeHtmlSafe(muc.route) + '" class="list-group-item list-group-item-action py-2 px-3 d-flex justify-content-between align-items-center gap-2">';
            html += '  <div class="min-w-0">';
            html += '    <div class="d-flex align-items-center flex-wrap gap-2">';
            html += '      <span class="badge bg-primary font-monospace">' + escapeHtmlSafe(muc.code) + '</span>';
            html += '      <strong class="text-dark">' + escapeHtmlSafe(muc.title) + '</strong>';
            html += '    </div>';
            html += '    <div class="small text-muted mt-1">' + escapeHtmlSafe(muc.subtitle) + '</div>';
            html += '  </div>';
            html += '  <span class="btn btn-sm btn-outline-primary rounded-pill text-nowrap flex-shrink-0"><i class="bi bi-box-arrow-up-right me-1"></i>Mở &amp; Lọc</span>';
            html += '</a>';
        });
        html += '  </div>';
        html += '</div>';
    });

    $('#globalSearchResults').html(html);
}

// Tự động gắn thanh lọc nhanh cho mọi bảng dữ liệu chính và tự lọc theo ?code=... khi đi từ Ctrl+K
function khoiTaoBoLocBangToanHeThong() {
    const params = new URLSearchParams(window.location.search);
    const maCanLoc = (params.get('code') || params.get('q') || '').trim();
    const tabId = (params.get('tab') || '').trim();

    // 1. Nếu URL có ?tab=... (VD: SmePartners), tự chuyển đúng tab đó
    if (tabId) {
        const tabBtn = document.querySelector('[data-bs-target="#' + CSS.escape(tabId) + '"]');
        if (tabBtn && typeof bootstrap !== 'undefined') {
            bootstrap.Tab.getOrCreateInstance(tabBtn).show();
        }
    }

    const danhSachBoLoc = [];

    // 2. Tự gắn thanh lọc nhanh cho từng bảng chính trong .erp-content (trừ bảng trong modal & bảng DataTables)
    $('.erp-content .table-responsive').each(function (idx) {
        const $wrap = $(this);
        if ($wrap.closest('.modal').length > 0) return;

        const $table = $wrap.find('table').first();
        if ($table.length === 0 || $table.hasClass('dataTable') || $table.data('no-filter') === true) return;

        const $tbody = $table.find('tbody');
        if ($tbody.length === 0) return;

        const tongDong = $tbody.find('tr').length;
        const inputId = 'erpTableFilter_' + idx;

        const $bar = $(
            '<div class="erp-table-filter-bar d-flex flex-wrap justify-content-between align-items-center gap-2 mb-2 no-print">' +
            '  <div class="input-group input-group-sm" style="max-width: 360px;">' +
            '    <span class="input-group-text bg-white text-muted"><i class="bi bi-funnel"></i></span>' +
            '    <input type="text" id="' + inputId + '" class="form-control erp-quick-filter-input" placeholder="Lọc nhanh theo mã, tên, trạng thái..." autocomplete="off" />' +
            '    <button type="button" class="btn btn-outline-secondary erp-quick-filter-clear d-none" title="Xóa bộ lọc"><i class="bi bi-x-lg"></i></button>' +
            '  </div>' +
            '  <div class="d-flex align-items-center gap-2 flex-wrap">' +
            '    <span class="small text-muted erp-quick-filter-count">Hiển thị <strong>' + tongDong + '</strong> / ' + tongDong + ' dòng</span>' +
            '    <button type="button" class="btn btn-outline-success btn-sm py-0 px-2 erp-btn-export-csv" title="Xuất các dòng đang hiển thị ra file Excel (CSV)"><i class="bi bi-file-earmark-excel me-1"></i>Excel</button>' +
            '    <button type="button" class="btn btn-outline-secondary btn-sm py-0 px-2 erp-btn-print-table" title="In bảng dữ liệu hiện tại chuẩn A4"><i class="bi bi-printer me-1"></i>In</button>' +
            '  </div>' +
            '</div>'
        );

        $wrap.before($bar);

        const $input = $bar.find('.erp-quick-filter-input');
        const $clearBtn = $bar.find('.erp-quick-filter-clear');
        const $countLabel = $bar.find('.erp-quick-filter-count');

        $bar.find('.erp-btn-export-csv').on('click', function () {
            const tieuDeBang = $wrap.closest('.card').find('h5, h4, h6').first().text().trim() || document.title;
            xuatBangRaCsv($table, tieuDeBang);
        });

        $bar.find('.erp-btn-print-table').on('click', function () {
            const tieuDeBang = $wrap.closest('.card').find('h5, h4, h6').first().text().trim() || document.title;
            inBangHienTai($table, tieuDeBang);
        });

        function apDungLoc(tuKhoaMoi, highlightMatch) {
            const raw = (tuKhoaMoi ?? $input.val() ?? '').toString().trim();
            const qNorm = chuanHoaTimKiem(raw);
            let soKhop = 0;
            let $dongDauTien = null;

            $tbody.find('tr').each(function () {
                const $tr = $(this);
                $tr.removeClass('table-warning');
                if (!qNorm) {
                    $tr.removeClass('d-none');
                    soKhop++;
                    return;
                }
                const textNorm = chuanHoaTimKiem($tr.text());
                const khop = textNorm.indexOf(qNorm) !== -1;
                $tr.toggleClass('d-none', !khop);
                if (khop) {
                    soKhop++;
                    if (highlightMatch) $tr.addClass('table-warning');
                    if (!$dongDauTien) $dongDauTien = $tr;
                }
            });

            $clearBtn.toggleClass('d-none', raw === '');
            $countLabel.html('Hiển thị <strong>' + soKhop + '</strong> / ' + tongDong + ' dòng');
            return { soKhop: soKhop, $dongDauTien: $dongDauTien };
        }

        $input.on('input', function () {
            apDungLoc($(this).val(), false);
        });

        $clearBtn.on('click', function () {
            $input.val('');
            apDungLoc('', false);
            $input.focus();
        });

        danhSachBoLoc.push({ $input: $input, $table: $table, apDungLoc: apDungLoc });
    });

    // 3. Nếu đi từ Tra cứu mã nhanh (?code=...), tự động điền vào ô lọc & cuộn tới đúng dòng đó
    if (maCanLoc) {
        let $dongKhopDauTien = null;
        let timThayTrongBang = false;

        // Thử lọc các bảng có chứa mã trước; nếu trang có nhiều bảng (như SmeUnitsCategories) chỉ lọc bảng chứa mã đó
        danhSachBoLoc.forEach(function (item) {
            const textBang = chuanHoaTimKiem(item.$table.find('tbody').text());
            if (textBang.indexOf(chuanHoaTimKiem(maCanLoc)) !== -1) {
                item.$input.val(maCanLoc);
                const kq = item.apDungLoc(maCanLoc, true);
                if (kq.soKhop > 0) {
                    timThayTrongBang = true;
                    if (!$dongKhopDauTien) $dongKhopDauTien = kq.$dongDauTien;
                }
            }
        });

        // Hỗ trợ cả các bảng dùng DataTables (nếu có)
        if (!timThayTrongBang && typeof DataTable !== 'undefined') {
            $('.erp-content table.dataTable').each(function () {
                const api = $(this).DataTable ? $(this).DataTable() : null;
                if (api) {
                    api.search(maCanLoc).draw();
                    timThayTrongBang = true;
                }
            });
        }

        // Hiện thanh thông báo đang lọc theo mã kèm nút "Xem tất cả"
        const $banner = $(
            '<div id="erpCodeFilterBanner" class="alert alert-primary py-2 px-3 mb-3 d-flex flex-wrap justify-content-between align-items-center gap-2 no-print">' +
            '  <div class="small"><i class="bi bi-funnel-fill me-1"></i>Đang lọc theo mã tra cứu nhanh: <span class="badge bg-primary font-monospace ms-1">' + escapeHtmlSafe(maCanLoc) + '</span>' +
            (timThayTrongBang ? '' : ' <span class="text-danger ms-2">(Không tìm thấy dòng khớp trên màn hình hiện tại)</span>') +
            '  </div>' +
            '  <button type="button" id="btnClearGlobalCodeFilter" class="btn btn-sm btn-outline-primary rounded-pill px-3 py-0"><i class="bi bi-x-circle me-1"></i>Xem tất cả</button>' +
            '</div>'
        );
        $('.erp-content').prepend($banner);

        $('#btnClearGlobalCodeFilter').on('click', function () {
            danhSachBoLoc.forEach(function (item) {
                item.$input.val('');
                item.apDungLoc('', false);
            });
            $banner.remove();
            if (window.history && window.history.replaceState) {
                const cleanUrl = window.location.pathname;
                window.history.replaceState({}, document.title, cleanUrl);
            }
        });

        if ($dongKhopDauTien && $dongKhopDauTien[0] && $dongKhopDauTien[0].scrollIntoView) {
            setTimeout(function () {
                $dongKhopDauTien[0].scrollIntoView({ behavior: 'smooth', block: 'center' });
            }, 150);
        }
    }
}

// Xuất các dòng đang hiển thị trên bảng ra file Excel (.csv chuẩn UTF-8 BOM, bỏ cột Thao tác)
function xuatBangRaCsv($table, tieuDe) {
    const cotBoQua = new Set();
    const hangCsv = [];

    const tieuDeCot = [];
    $table.find('thead tr').first().find('th').each(function (i) {
        const text = $(this).text().replace(/\s+/g, ' ').trim();
        if (/thao t[áa]c|h[àa]nh [đd][ộo]ng|action/i.test(text)) {
            cotBoQua.add(i);
            return;
        }
        tieuDeCot.push('"' + text.replace(/"/g, '""') + '"');
    });
    if (tieuDeCot.length > 0) hangCsv.push(tieuDeCot.join(','));

    $table.find('tbody tr:not(.d-none)').each(function () {
        const oDuLieu = [];
        $(this).find('td').each(function (i) {
            if (cotBoQua.has(i)) return;
            const text = $(this).text().replace(/\s+/g, ' ').trim();
            oDuLieu.push('"' + text.replace(/"/g, '""') + '"');
        });
        if (oDuLieu.length > 0) hangCsv.push(oDuLieu.join(','));
    });

    const tenFile = (tieuDe || 'CoreBiz_Export')
        .normalize('NFD').replace(/[\u0300-\u036f]/g, '').replace(/đ/gi, 'd')
        .replace(/[^a-zA-Z0-9]+/g, '_').replace(/^_|_$/g, '') + '_' + new Date().toISOString().slice(0, 10) + '.csv';

    const blob = new Blob(['\uFEFF' + hangCsv.join('\r\n')], { type: 'text/csv;charset=utf-8;' });
    const url = URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = tenFile;
    document.body.appendChild(a);
    a.click();
    document.body.removeChild(a);
    URL.revokeObjectURL(url);
    thongBaoNhanh('Đã xuất file Excel: ' + tenFile, 'success');
}

// Mở bản in A4 chuẩn cho bảng đang hiển thị (bỏ cột Thao tác)
function inBangHienTai($table, tieuDe) {
    const cotBoQua = new Set();
    let headHtml = '<tr>';
    $table.find('thead tr').first().find('th').each(function (i) {
        const text = $(this).text().replace(/\s+/g, ' ').trim();
        if (/thao t[áa]c|h[àa]nh [đd][ộo]ng|action/i.test(text)) {
            cotBoQua.add(i);
            return;
        }
        headHtml += '<th>' + escapeHtmlSafe(text) + '</th>';
    });
    headHtml += '</tr>';

    let bodyHtml = '';
    $table.find('tbody tr:not(.d-none)').each(function () {
        bodyHtml += '<tr>';
        $(this).find('td').each(function (i) {
            if (cotBoQua.has(i)) return;
            bodyHtml += '<td>' + escapeHtmlSafe($(this).text().replace(/\s+/g, ' ').trim()) + '</td>';
        });
        bodyHtml += '</tr>';
    });

    const cuaSoIn = window.open('', '_blank', 'width=1024,height=720');
    if (!cuaSoIn) {
        thongBaoPopup('Trình duyệt chặn popup', 'Vui lòng cho phép mở cửa sổ in cho trang này.', 'warning');
        return;
    }

    const ngayIn = new Date().toLocaleString('vi-VN');
    cuaSoIn.document.write(
        '<!DOCTYPE html><html lang="vi"><head><meta charset="utf-8"><title>' + escapeHtmlSafe(tieuDe) + '</title>' +
        '<style>body{font-family:Segoe UI,Arial,sans-serif;padding:20px;color:#0f172a}h2{margin:0 0 4px}p{margin:0 0 14px;color:#475569;font-size:12px}table{width:100%;border-collapse:collapse;font-size:12px}th,td{border:1px solid #cbd5e1;padding:6px 8px;text-align:left}th{background:#f1f5f9;font-weight:700}@media print{button{display:none}}</style>' +
        '</head><body>' +
        '<h2>COREBIZ SUITE — ' + escapeHtmlSafe(tieuDe) + '</h2>' +
        '<p>Thời gian in: ' + escapeHtmlSafe(ngayIn) + '</p>' +
        '<table><thead>' + headHtml + '</thead><tbody>' + bodyHtml + '</tbody></table>' +
        '<script>window.onload=function(){window.print();};</' + 'script>' +
        '</body></html>'
    );
    cuaSoIn.document.close();
}

// Tải và hiển thị chuông cảnh báo vận hành trên Topbar
let _dsCanhBaoCache = null;

function renderDanhSachCanhBao(danhSach) {
    const $badge = $('#soLuongCanhBao');
    if (!danhSach || danhSach.length === 0) {
        $badge.addClass('d-none').text('0');
        $('#noiDungCanhBao').html('<div class="alert alert-success mb-0"><i class="bi bi-check-circle-fill me-2"></i>Tuyệt vời! Hiện không có cảnh báo tồn kho, hạn sử dụng hay công nợ nào.</div>');
        return;
    }

    $badge.removeClass('d-none').text(danhSach.length);
    let html = '<div class="list-group">';
    danhSach.forEach(function (cb) {
        const mau = cb.mucDo === 'danger' ? 'danger' : cb.mucDo === 'warning' ? 'warning' : 'info';
        html += '<a href="' + escapeHtmlSafe(cb.duongDan) + '" class="list-group-item list-group-item-action d-flex justify-content-between align-items-center gap-2 py-2">';
        html += '  <div>';
        html += '    <span class="badge bg-' + mau + ' me-2">' + escapeHtmlSafe(cb.loaiCanhBao) + '</span>';
        html += '    <strong>' + escapeHtmlSafe(cb.tieuDe) + '</strong>';
        html += '    <div class="small text-muted mt-1">' + escapeHtmlSafe(cb.chiTiet) + '</div>';
        html += '  </div>';
        html += '  <span class="btn btn-sm btn-outline-' + mau + ' rounded-pill text-nowrap">Xem &amp; Xử lý</span>';
        html += '</a>';
    });
    html += '</div>';
    $('#noiDungCanhBao').html(html);
}

function taiCanhBaoTopbar(moPopupSauKhiTai) {
    $.get('/?handler=DanhSachCanhBao', function (ds) {
        _dsCanhBaoCache = ds || [];
        renderDanhSachCanhBao(_dsCanhBaoCache);
        if (moPopupSauKhiTai) moModal('#hopThoaiCanhBao');
    });
}

// Xem toàn bộ các phiên bản lịch sử (giá vốn/giá bán sản phẩm hoặc hệ số quy đổi ĐVT)
function xemLichSuPhienBan(loaiBang, maBanGhi, tieuDe) {
    $('#tieuDeLichSuPhienBan').html('<i class="bi bi-clock-history text-primary me-2"></i>Lịch sử thay đổi: ' + escapeHtmlSafe(tieuDe || maBanGhi));
    $('#noiDungLichSuPhienBan').html('<div class="text-center py-4 text-muted small"><div class="spinner-border spinner-border-sm text-primary me-2"></div>Đang tải lịch sử phiên bản...</div>');
    moModal('#hopThoaiLichSuPhienBan');

    goiGet('/?handler=LichSuPhienBan', { loaiBang: loaiBang, maBanGhi: maBanGhi }, function (danhSach) {
        if (!danhSach || danhSach.length === 0) {
            $('#noiDungLichSuPhienBan').html('<div class="alert alert-light border mb-0 text-center text-muted">Chưa có dữ liệu lịch sử phiên bản.</div>');
            return;
        }
        let html = '<div class="table-responsive"><table class="table table-bordered table-sm align-middle small mb-0" data-no-filter="true">';
        html += '<thead class="table-light"><tr><th style="width:155px;">Ngày hiệu lực</th><th style="width:125px;">Trạng thái</th><th>Thông số (Giá / Quy đổi)</th><th>Ghi chú</th></tr></thead><tbody>';
        danhSach.forEach(function (pb) {
            const ngay = pb.ngayHieuLuc ? new Date(pb.ngayHieuLuc).toLocaleString('vi-VN') : '';
            const badge = pb.dangHieuLuc ? 'bg-success' : 'bg-secondary';
            html += '<tr class="' + (pb.dangHieuLuc ? 'table-success' : '') + '">';
            html += '  <td class="font-monospace">' + escapeHtmlSafe(ngay) + '</td>';
            html += '  <td><span class="badge ' + badge + '">' + escapeHtmlSafe(pb.trangThai) + '</span></td>';
            html += '  <td class="fw-semibold">' + escapeHtmlSafe(pb.thongSoChinh) + '</td>';
            html += '  <td class="text-muted">' + escapeHtmlSafe(pb.ghiChu) + '</td>';
            html += '</tr>';
        });
        html += '</tbody></table></div>';
        $('#noiDungLichSuPhienBan').html(html);
    });
}

$(document).ready(function () {
    localStorage.removeItem('corebiz_theme');
    localStorage.removeItem('corebiz_demo_role');
    anHien('.cost-sensitive', false);
    anHien('.cost-hidden-notice', true);

    // Khởi tạo thanh lọc nhanh + Excel + In A4 cho mọi màn hình + xử lý ?code=... từ Ctrl+K
    khoiTaoBoLocBangToanHeThong();

    // Bắt sự kiện nút Xem lịch sử phiên bản (giá sản phẩm / hệ số ĐVT) dùng chung
    $(document).on('click', '.nut-xem-lich-su', function () {
        const $btn = $(this);
        xemLichSuPhienBan($btn.data('loai'), $btn.data('ma'), $btn.data('ten'));
    });

    // Tải ngầm số lượng cảnh báo cho chuông Topbar
    if ($('#btnMoCanhBao').length > 0) {
        taiCanhBaoTopbar(false);
        $('#btnMoCanhBao').on('click', function () {
            if (_dsCanhBaoCache !== null) {
                renderDanhSachCanhBao(_dsCanhBaoCache);
                moModal('#hopThoaiCanhBao');
            } else {
                taiCanhBaoTopbar(true);
            }
        });
    }

    $('#btnResetDemoData').on('click', function () {
        const $btn = $(this);
        const executeReset = function () {
            $btn.prop('disabled', true);
            goiPost('/?handler=ResetData', function () {
                thongBaoVaTaiLai('Đã khôi phục toàn bộ dữ liệu mẫu ban đầu!');
            });
            setTimeout(function () { $btn.prop('disabled', false); }, 3000);
        };

        if (typeof Swal !== 'undefined') {
            Swal.fire({
                title: 'Làm mới dữ liệu?',
                text: 'Toàn bộ thay đổi vừa thao tác sẽ được reset về dữ liệu mẫu ban đầu.',
                icon: 'question',
                showCancelButton: true,
                confirmButtonText: 'Làm mới ngay',
                cancelButtonText: (window.NgonNgu && window.NgonNgu.cancel) || 'Hủy'
            }).then(function (result) {
                if (result.isConfirmed) {
                    executeReset();
                }
            });
        } else if (confirm('Bạn có chắc muốn reset toàn bộ dữ liệu về mặc định?')) {
            executeReset();
        }
    });

    $('#btnToggleSidebar').on('click', function () {
        if (window.innerWidth < 992) {
            $('#erpSidebar').toggleClass('mobile-open');
        } else {
            $('#erpSidebar').toggleClass('collapsed');
        }
    });

    // Tra cứu mã nhanh toàn công ty (Ctrl + K) — lọc trực tiếp tại DB + hủy request cũ khi gõ nhanh
    let boDemChoGo = null;
    let requestTraCuuHienTai = null;

    function taiKetQuaTraCuu(tuKhoa) {
        const nhom = ($('#globalSearchModule').val() || '').trim();
        if (requestTraCuuHienTai && requestTraCuuHienTai.readyState !== 4) {
            requestTraCuuHienTai.abort();
        }
        $('#globalSearchResults').html(
            '<div class="text-center py-4 text-muted small">' +
            '  <div class="spinner-border spinner-border-sm text-primary me-2" role="status"></div>' +
            '  Đang tra cứu trên DB...' +
            '</div>'
        );
        requestTraCuuHienTai = $.ajax({
            url: '/?handler=GlobalSearch',
            type: 'GET',
            data: { code: tuKhoa || '', nhom: nhom },
            success: function (danhSach) {
                renderKetQuaTraCuuNhanh(danhSach, tuKhoa);
            },
            error: function (xhr, status) {
                if (status === 'abort') return;
                $('#globalSearchResults').html('<div class="alert alert-danger small mb-0">' + escapeHtmlSafe(trichXuatThongBaoLoi(xhr, 'Không thể tra cứu dữ liệu')) + '</div>');
            }
        });
    }

    $('#btnOpenGlobalSearch').on('click', function () {
        $('#globalSearchInput').val('');
        $('#globalSearchModule').val('');
        moModal('#globalSearchModal');
        taiKetQuaTraCuu('');
        setTimeout(function () { $('#globalSearchInput').focus(); }, 250);
    });

    $('#globalSearchModule').on('change', function () {
        taiKetQuaTraCuu($('#globalSearchInput').val().trim());
        $('#globalSearchInput').focus();
    });

    $('#globalSearchInput').on('input', function () {
        const tuKhoa = $(this).val().trim();
        clearTimeout(boDemChoGo);
        boDemChoGo = setTimeout(function () {
            taiKetQuaTraCuu(tuKhoa);
        }, 300);
    });

    $(document).on('keydown', function (e) {
        if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === 'k') {
            e.preventDefault();
            $('#btnOpenGlobalSearch').click();
        }
    });
});
