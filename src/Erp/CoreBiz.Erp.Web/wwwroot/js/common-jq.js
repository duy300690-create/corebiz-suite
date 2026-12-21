// =========================================================================
// COMMON-JQ.JS — THƯ VIỆN HÀM JQUERY DÙNG CHUNG (VIẾT ĐƠN GIẢN, TRỰC QUAN)
// Chỉ cần gọi 1 dòng trong bất kỳ trang .cshtml nào là dùng được ngay!
// =========================================================================


// -------------------------------------------------------------------------
// 1. GỌI SERVER (GET / POST JSON / POST ĐƠN GIẢN / SUBMIT FORM)
// -------------------------------------------------------------------------

// Lấy token chống giả mạo CSRF của Razor Pages
function layTokenBaoMat() {
    return $('input[name="__RequestVerificationToken"]').first().val() || '';
}

// Trích xuất nội dung lỗi chi tiết từ response của Server (hỗ trợ JSON { message/detail/title } hoặc text thuần)
function trichXuatThongBaoLoi(xhr, macDinh) {
    if (xhr && xhr.responseJSON) {
        const j = xhr.responseJSON;
        if (j.message) return j.message;
        if (j.detail) return j.detail;
        if (j.title) return j.title;
    }
    const raw = (xhr && xhr.responseText ? String(xhr.responseText).trim() : '');
    if (raw) {
        if (raw.startsWith('{')) {
            try {
                const parsed = JSON.parse(raw);
                if (parsed.message) return parsed.message;
                if (parsed.detail) return parsed.detail;
                if (parsed.title) return parsed.title;
            } catch {
                // Giữ nguyên raw nếu không parse được
            }
        }
        if (!raw.startsWith('<!DOCTYPE') && !raw.startsWith('<html')) {
            return raw.replace(/^"|"$/g, '');
        }
    }
    if (xhr && xhr.status === 0) return 'Không thể kết nối đến máy chủ. Vui lòng kiểm tra kết nối mạng hoặc trạng thái API.';
    return (macDinh || 'Lỗi xử lý yêu cầu') + (xhr && xhr.status ? ' (HTTP ' + xhr.status + ')' : '');
}

// Gọi GET lấy dữ liệu JSON từ Server
// VD: goiGet('/FeedMaster?handler=Check', { ma: 'SP01' }, function(kq) { anHien('#oNhap', kq.isHidden); });
function goiGet(url, thamSo, khiThanhCong, tuyChon) {
    if (typeof thamSo === 'function') {
        tuyChon = khiThanhCong;
        khiThanhCong = thamSo;
        thamSo = {};
    }
    const lang = window.NgonNgu || {};
    const dungLoading = Boolean(tuyChon && tuyChon.hienLoading === true);
    if (dungLoading) {
        hienLoading((tuyChon && tuyChon.tieuDeLoading) || 'Đang tải dữ liệu...', (tuyChon && tuyChon.noiDungLoading) || 'Vui lòng chờ trong giây lát');
    }
    $.ajax({
        url: url,
        type: 'GET',
        data: thamSo || {},
        success: function (ketQua) {
            try {
                if (khiThanhCong) khiThanhCong(ketQua);
            } finally {
                if (dungLoading) anLoading();
            }
        },
        error: function (xhr) {
            thongBaoPopup(lang.errorTitle || 'Có lỗi xảy ra', trichXuatThongBaoLoi(xhr, 'Không thể tải dữ liệu'), 'error');
        }
    });
}

// Gửi dữ liệu dạng JSON (POST) lên Server — dùng cho Thêm / Sửa
// VD: goiPostJson('/FeedMaster?handler=SaveSku', { Name: 'Cám tôm' }, function() { thongBaoVaTaiLai('Đã lưu!'); });
function goiPostJson(url, duLieu, khiThanhCong, tuyChon) {
    const lang = window.NgonNgu || {};
    const dungLoading = !(tuyChon && tuyChon.anLoading === true);
    if (dungLoading) {
        hienLoading((tuyChon && tuyChon.tieuDeLoading) || 'Đang xử lý...', (tuyChon && tuyChon.noiDungLoading) || 'Vui lòng chờ trong giây lát');
    }
    $.ajax({
        url: url,
        type: 'POST',
        contentType: 'application/json; charset=utf-8',
        headers: { 'RequestVerificationToken': layTokenBaoMat() },
        data: JSON.stringify(duLieu),
        success: function (ketQua) {
            try {
                if (khiThanhCong) khiThanhCong(ketQua);
            } finally {
                if (dungLoading) anLoading();
            }
        },
        error: function (xhr) {
            thongBaoPopup(lang.errorTitle || 'Có lỗi xảy ra', trichXuatThongBaoLoi(xhr, 'Lỗi xử lý dữ liệu'), 'error');
        }
    });
}

// Gọi POST đơn giản không cần body — dùng cho Xóa, Duyệt, Khóa/Mở khóa
// VD: goiPost('/FeedMaster?handler=ToggleLock', function() { thongBaoVaTaiLai('Đã khóa sổ!'); });
function goiPost(url, khiThanhCong, tuyChon) {
    const lang = window.NgonNgu || {};
    const dungLoading = !(tuyChon && tuyChon.anLoading === true);
    if (dungLoading) {
        hienLoading((tuyChon && tuyChon.tieuDeLoading) || 'Đang xử lý...', (tuyChon && tuyChon.noiDungLoading) || 'Vui lòng chờ trong giây lát');
    }
    $.ajax({
        url: url,
        type: 'POST',
        headers: { 'RequestVerificationToken': layTokenBaoMat() },
        success: function (ketQua) {
            try {
                if (khiThanhCong) khiThanhCong(ketQua);
            } finally {
                if (dungLoading) anLoading();
            }
        },
        error: function (xhr) {
            thongBaoPopup(lang.errorTitle || 'Có lỗi xảy ra', trichXuatThongBaoLoi(xhr, 'Lỗi xử lý yêu cầu'), 'error');
        }
    });
}

// Tự gom tất cả input có thuộc tính name trong 1 form rồi gửi POST JSON lên Server
// VD: guiFormAjax('#formSanPham', '/FeedMaster?handler=SaveSku', function() { thongBaoVaTaiLai('Xong!'); });
function guiFormAjax(formSelector, url, khiThanhCong) {
    const duLieu = {};
    $(formSelector).find('input, select, textarea').each(function () {
        const $el = $(this);
        const name = $el.attr('name');
        if (!name || name === '__RequestVerificationToken') return;

        if ($el.is(':checkbox')) {
            duLieu[name] = $el.is(':checked');
        } else if ($el.hasClass('money-input')) {
            duLieu[name] = docSoTien($el.val());
        } else if ($el.attr('type') === 'number') {
            duLieu[name] = parseFloat($el.val()) || 0;
        } else {
            duLieu[name] = $el.val();
        }
    });
    goiPostJson(url, duLieu, khiThanhCong);
}


// -------------------------------------------------------------------------
// 2. THÔNG BÁO, LOADING & HỘP THOẠI XÁC NHẬN (SweetAlert2)
// -------------------------------------------------------------------------

let _soTacVuDangChay = 0;
let _dangHienLoading = false;

// Hiện popup Loading khóa thao tác tức thì (dùng DOM overlay không bị trễ khi chuyển trang GET/reload)
// VD: hienLoading('Đang lưu dữ liệu...', 'Vui lòng chờ trong giây lát');
function hienLoading(tieuDe, noiDung) {
    _soTacVuDangChay++;
    _dangHienLoading = true;

    const overlay = document.getElementById('erpLoadingOverlay');
    if (overlay) {
        const titleEl = document.getElementById('erpLoadingTitle');
        const textEl = document.getElementById('erpLoadingText');
        if (titleEl) titleEl.textContent = tieuDe || 'Đang xử lý...';
        if (textEl) textEl.textContent = noiDung || 'Vui lòng chờ trong giây lát';
        overlay.classList.add('show');
        return;
    }

    if (typeof Swal !== 'undefined') {
        Swal.fire({
            title: tieuDe || 'Đang xử lý...',
            text: noiDung || 'Vui lòng chờ trong giây lát',
            allowOutsideClick: false,
            allowEscapeKey: false,
            showConfirmButton: false,
            didOpen: function () {
                Swal.showLoading();
            }
        });
    }
}

// Ẩn popup Loading khi hoàn tất thao tác
function anLoading(batBuoc) {
    _soTacVuDangChay = batBuoc ? 0 : Math.max(0, _soTacVuDangChay - 1);
    if (_soTacVuDangChay === 0 && _dangHienLoading) {
        _dangHienLoading = false;
        const overlay = document.getElementById('erpLoadingOverlay');
        if (overlay) {
            overlay.classList.remove('show');
        } else if (typeof Swal !== 'undefined') {
            Swal.close();
        }
    }
}

// Hiện thông báo nhỏ ở góc trên bên phải (loai: 'success' | 'error' | 'warning' | 'info')
// VD: thongBaoNhanh('Đã sao chép!', 'success');
function thongBaoNhanh(noiDung, loai) {
    anLoading(true);
    Swal.fire({
        toast: true,
        position: 'top-end',
        icon: loai || 'success',
        title: noiDung,
        showConfirmButton: false,
        timer: 2200,
        timerProgressBar: true
    });
}

// Hiện popup thông báo giữa màn hình
// VD: thongBaoPopup('Thiếu dữ liệu', 'Vui lòng nhập tên sản phẩm', 'warning');
function thongBaoPopup(tieuDe, noiDung, loai) {
    anLoading(true);
    Swal.fire({
        icon: loai || 'info',
        title: tieuDe || '',
        text: noiDung || ''
    });
}

// Hiện tích xanh thành công rồi giữ popup Loading cho tới khi tải xong trang mới
// VD: thongBaoVaTaiLai('Đã lưu thành công!');
function thongBaoVaTaiLai(noiDung) {
    anLoading(true);
    Swal.fire({
        icon: 'success',
        title: noiDung || (window.NgonNgu && window.NgonNgu.savedSuccess) || 'Thành công!',
        timer: 900,
        showConfirmButton: false,
        allowOutsideClick: false,
        allowEscapeKey: false
    }).then(function () {
        hienLoading('Đang tải lại dữ liệu...', 'Vui lòng chờ trong giây lát');
        window.location.reload();
    });
}

// Hỏi xác nhận Có / Không trước khi làm 1 hành động quan trọng
// VD: hoiXacNhan('Duyệt đơn?', 'Cho phép xuất xe đơn này?', function() { ... });
function hoiXacNhan(tieuDe, noiDung, khiDongY) {
    const lang = window.NgonNgu || {};
    Swal.fire({
        title: tieuDe,
        text: noiDung || '',
        icon: 'question',
        showCancelButton: true,
        confirmButtonColor: '#2563eb',
        cancelButtonColor: '#64748b',
        confirmButtonText: 'Đồng ý',
        cancelButtonText: lang.cancel || 'Hủy'
    }).then(function (kq) {
        if (kq.isConfirmed && khiDongY) khiDongY();
    });
}

// Hỏi xác nhận Xóa (nút màu đỏ), bấm đồng ý tự gọi POST xóa & tải lại trang
// VD: xacNhanXoa('Cám Tôm Số 1', '/FeedMaster?handler=DeleteSku&sku=SP01');
function xacNhanXoa(tenMuc, urlXoa) {
    const lang = window.NgonNgu || {};
    Swal.fire({
        title: lang.confirmDeleteTitle || 'Xác nhận xóa?',
        html: (lang.confirmDeleteText || 'Bạn có chắc chắn muốn xóa') + ' <b>' + tenMuc + '</b>?<br><small class="text-muted">' + (lang.confirmDeleteNote || '') + '</small>',
        icon: 'warning',
        showCancelButton: true,
        confirmButtonColor: '#dc2626',
        cancelButtonColor: '#64748b',
        confirmButtonText: lang.deleteNow || 'Xóa',
        cancelButtonText: lang.cancel || 'Hủy'
    }).then(function (kq) {
        if (kq.isConfirmed) {
            goiPost(urlXoa, function () {
                thongBaoVaTaiLai(lang.deletedSuccess || 'Đã xóa!');
            });
        }
    });
}


// -------------------------------------------------------------------------
// 3. TIỀN TỆ VND & SỐ HỌC (TỰ ĐỘNG CHÈN DẤU CHẤM PHÂN TÁCH HÀNG NGHÌN)
// -------------------------------------------------------------------------

// Định dạng số sang chuỗi tiền VND (VD: 615000 -> "615.000 VND")
function dinhDangVnd(so) {
    return Math.round(Number(so) || 0).toLocaleString('vi-VN') + ' VND';
}

// Đọc chuỗi tiền tệ có dấu chấm/phẩy về số chuẩn để tính toán (hỗ trợ số âm)
// VD: docSoTien('615.000 VND') -> 615000 | docSoTien('-600.000') -> -600000
function docSoTien(giaTri) {
    if (giaTri === null || giaTri === undefined) return 0;
    const raw = String(giaTri).trim();
    const isNeg = raw.startsWith('-');
    const digits = raw.replace(/[^\d]/g, '');
    if (!digits) return 0;
    const num = parseInt(digits, 10);
    return isNeg ? -num : num;
}

// Định dạng chuỗi khi người dùng đang gõ vào ô .money-input
function dinhDangChuoiTien(giaTri, choPhepAm) {
    const raw = String(giaTri ?? '').trim();
    if (raw === '' || (choPhepAm && raw === '-')) return raw;
    const isNeg = choPhepAm && raw.startsWith('-');
    const digits = raw.replace(/[^\d]/g, '');
    if (!digits) return isNeg ? '-' : '';
    const formatted = parseInt(digits, 10).toLocaleString('vi-VN');
    return isNeg ? '-' + formatted : formatted;
}

// Điền số tiền đã định dạng vào ô .money-input
// VD: datGiaTriTien('#skuSale', 615000); -> ô hiện "615.000"
function datGiaTriTien(selector, so) {
    const $el = $(selector);
    const allowNeg = $el.data('allow-negative') === true || $el.data('allow-negative') === 'true';
    $el.val(dinhDangChuoiTien(Math.round(Number(so) || 0), allowNeg));
}


// -------------------------------------------------------------------------
// 4. ĐIỀU KHIỂN GIAO DIỆN (ẨN/HIỆN, KHÓA Ô, MODAL, ĐỔ DỮ LIỆU FORM)
// -------------------------------------------------------------------------

// Ẩn hoặc hiện 1 phần tử dựa theo biến true/false (thay cho viết if/else lặp lại)
// VD: anHien('#oNhaMay', res.isHidden); // isHidden = true -> ẩn, false -> hiện
function anHien(selector, dangAn) {
    $(selector).toggleClass('d-none', Boolean(dangAn));
}

// Khóa hoặc mở khóa ô nhập liệu / nút bấm
// VD: batTatO('#skuCode', true); // true -> khóa (disabled), false -> mở
function batTatO(selector, dangKhoa) {
    $(selector).prop('disabled', Boolean(dangKhoa));
}

// Mở / Đóng Modal Bootstrap 5 trong 1 dòng
// VD: moModal('#skuModal'); | dongModal('#skuModal');
function moModal(modalSelector) {
    bootstrap.Modal.getOrCreateInstance(modalSelector).show();
}

function dongModal(modalSelector) {
    bootstrap.Modal.getOrCreateInstance(modalSelector).hide();
}

// Tự động điền nhiều ô input cùng lúc từ 1 object { '#id': giá_trị }
// (Tự nhận biết checkbox và ô .money-input để định dạng dấu chấm!)
// VD: dienDuLieuForm({ '#skuCode': 'SP01', '#skuSale': 615000, '#skuNonFeed': false });
function dienDuLieuForm(duLieuTheoSelector) {
    Object.keys(duLieuTheoSelector).forEach(function (selector) {
        const $el = $(selector);
        const val = duLieuTheoSelector[selector];
        if ($el.is(':checkbox')) {
            $el.prop('checked', val === true || val === 'true');
        } else if ($el.hasClass('money-input')) {
            datGiaTriTien($el, val);
        } else {
            $el.val(val ?? '');
        }
    });
}

// Tự đọc giá trị nhiều ô input theo danh sách { TenTruong: '#selector' } thành 1 object để gửi API
// VD: const data = layDuLieuForm({ Sku: '#skuCode', SalePrice: '#skuSale', IsNonFeed: '#skuNonFeed' });
function layDuLieuForm(banDoSelector) {
    const ketQua = {};
    Object.keys(banDoSelector).forEach(function (tenTruong) {
        const $el = $(banDoSelector[tenTruong]);
        if ($el.is(':checkbox')) {
            ketQua[tenTruong] = $el.is(':checked');
        } else if ($el.hasClass('money-input')) {
            ketQua[tenTruong] = docSoTien($el.val());
        } else if ($el.attr('type') === 'number') {
            ketQua[tenTruong] = parseFloat($el.val()) || 0;
        } else {
            ketQua[tenTruong] = ($el.val() ?? '').toString().trim();
        }
    });
    return ketQua;
}

// Xóa trắng form trước khi mở modal Thêm mới
// VD: xoaTrangForm('#skuModal');
function xoaTrangForm(containerSelector) {
    $(containerSelector).find('input[type="text"], input[type="number"], input[type="email"], textarea').val('');
    $(containerSelector).find('input[type="checkbox"]').prop('checked', false);
}


// -------------------------------------------------------------------------
// 5. TIỆN ÍCH BẢNG DỮ LIỆU, LỌC NHANH, SAO CHÉP & TẢI FILE
// -------------------------------------------------------------------------

// Biến <table> thường thành bảng DataTable có Tìm kiếm + Sắp xếp + Phân trang
function khoiTaoBangDuLieu(selector) {
    const bang = document.querySelector(selector);
    if (!bang || typeof DataTable === 'undefined') return null;

    const lang = window.NgonNgu || {};
    return new DataTable(bang, {
        pageLength: 10,
        lengthMenu: [5, 10, 20, 50],
        order: [],
        language: {
            search: lang.search || 'Tìm nhanh:',
            lengthMenu: lang.lengthMenu || 'Hiển thị _MENU_ dòng',
            info: lang.info || 'Đang xem _START_ đến _END_ / _TOTAL_ dòng',
            infoEmpty: lang.infoEmpty || 'Không có dữ liệu',
            infoFiltered: '',
            zeroRecords: lang.zeroRecords || 'Không tìm thấy kết quả phù hợp',
            emptyTable: lang.emptyTable || 'Chưa có dữ liệu',
            paginate: {
                first: lang.first || 'Đầu',
                previous: lang.previous || 'Trước',
                next: lang.next || 'Sau',
                last: lang.last || 'Cuối'
            }
        }
    });
}

// Lọc nhanh các dòng <tr> trong bảng khi gõ vào 1 ô tìm kiếm (không cần gọi server)
// VD: locBangNhanh('#oTimKiem', '#bangSanPham');
function locBangNhanh(inputSelector, tableSelector) {
    $(inputSelector).on('input', function () {
        const tuKhoa = ($(this).val() || '').toLowerCase().trim();
        $(tableSelector + ' tbody tr').each(function () {
            const noiDung = $(this).text().toLowerCase();
            $(this).toggleClass('d-none', tuKhoa !== '' && noiDung.indexOf(tuKhoa) === -1);
        });
    });
}

// Sao chép chuỗi vào Clipboard và báo thành công
// VD: saoChepChu('0900 111 001', 'Đã sao chép số Zalo!');
function saoChepChu(vanBan, thongBao) {
    if (navigator.clipboard && navigator.clipboard.writeText) {
        navigator.clipboard.writeText(String(vanBan || '')).then(function () {
            thongBaoNhanh(thongBao || 'Đã sao chép!', 'success');
        });
    }
}

// Tải file (CSV / Excel / PDF) trong 1 dòng
// VD: taiFile('/Products?handler=ExportCsv');
function taiFile(url) {
    window.location.href = url;
}


// -------------------------------------------------------------------------
// 6. TƯƠNG THÍCH NGƯỢC (GIỮ TÊN HÀM CŨ ĐỂ CÁC TRANG ĐANG CHẠY KHÔNG BỊ LỖI)
// -------------------------------------------------------------------------
const guiDuLieuJson = goiPostJson;
const guiYeuCauPost = goiPost;
const baoThanhCongVaTaiLai = thongBaoVaTaiLai;
const baoThanhCong = function (msg) { thongBaoNhanh(msg, 'success'); };


// -------------------------------------------------------------------------
// 7. TỰ ĐỘNG KÍCH HOẠT KHI TẢI TRANG (FORMAT TIỀN TỆ & LOADING CHUYỂN TRANG)
// -------------------------------------------------------------------------
$(document).ready(function () {
    $('.money-input').each(function () {
        const allowNeg = $(this).data('allow-negative') === true || $(this).data('allow-negative') === 'true';
        $(this).val(dinhDangChuoiTien($(this).val(), allowNeg));
    });

    $(document).on('input', '.money-input', function () {
        const allowNeg = $(this).data('allow-negative') === true || $(this).data('allow-negative') === 'true';
        $(this).val(dinhDangChuoiTien($(this).val(), allowNeg));
    });

    // Tự hiện popup Loading khi bấm link điều hướng nội bộ (Sidebar, Global Search, chuyển trang GET)
    $(document).on('click', 'a[href]', function (e) {
        if (e.isDefaultPrevented() || e.ctrlKey || e.metaKey || e.shiftKey || e.altKey || e.which === 2) return;

        const $a = $(this);
        const href = ($a.attr('href') || '').trim();
        if (!href || href.startsWith('#') || href.startsWith('javascript:') || href.startsWith('mailto:') || href.startsWith('tel:')) return;
        if ($a.attr('target') === '_blank' || $a.is('[download]') || $a.is('[data-bs-toggle]') || $a.is('[data-no-loading]')) return;
        if (/handler=export/i.test(href)) return; // Không bật loading cho link tải file CSV/Excel

        try {
            const targetUrl = new URL(href, window.location.origin);
            if (targetUrl.origin !== window.location.origin) return;
        } catch {
            return;
        }

        hienLoading('Đang tải dữ liệu...', 'Vui lòng chờ trong giây lát');
    });

    // Tự hiện popup Loading khi submit form GET/POST thông thường (VD: form lọc ngày)
    $(document).on('submit', 'form', function (e) {
        if (e.isDefaultPrevented()) return;
        const $form = $(this);
        if ($form.attr('target') === '_blank' || $form.is('[data-no-loading]')) return;

        hienLoading('Đang tải dữ liệu...', 'Vui lòng chờ trong giây lát');
    });
});

// Tự tắt popup Loading nếu người dùng bấm nút Back / Forward trên trình duyệt (bfcache)
window.addEventListener('pageshow', function () {
    anLoading(true);
});

