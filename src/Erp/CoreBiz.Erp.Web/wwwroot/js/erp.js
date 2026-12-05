// =========================================================================
// CÁC HÀM JQUERY DÙNG CHUNG (ĐƠN GIẢN, HỖ TRỢ ĐA NGÔN NGỮ & CHỌN THEME)
// =========================================================================

// 1. Lấy mã token bảo mật chống CSRF của Razor Pages
function layTokenBaoMat() {
    return $('input[name="__RequestVerificationToken"]').first().val() || '';
}

// 2. Gửi dữ liệu dạng JSON lên Server (dùng cho nút Lưu Thêm/Sửa)
function guiDuLieuJson(url, duLieu, khiThanhCong) {
    const lang = window.NgonNgu || {};
    $.ajax({
        url: url,
        type: 'POST',
        contentType: 'application/json; charset=utf-8',
        headers: { 'RequestVerificationToken': layTokenBaoMat() },
        data: JSON.stringify(duLieu),
        success: function (ketQua) {
            if (khiThanhCong) {
                khiThanhCong(ketQua);
            }
        },
        error: function (xhr) {
            const loi = xhr.responseText || 'API error';
            Swal.fire({ icon: 'error', title: lang.errorTitle || 'Error', text: loi });
        }
    });
}

// 3. Gửi yêu cầu POST đơn giản (dùng cho Xóa, Khóa/Mở khóa)
function guiYeuCauPost(url, khiThanhCong) {
    const lang = window.NgonNgu || {};
    $.ajax({
        url: url,
        type: 'POST',
        headers: { 'RequestVerificationToken': layTokenBaoMat() },
        success: function (ketQua) {
            if (khiThanhCong) {
                khiThanhCong(ketQua);
            }
        },
        error: function (xhr) {
            const loi = xhr.responseText || 'API error';
            Swal.fire({ icon: 'error', title: lang.errorTitle || 'Error', text: loi });
        }
    });
}

// 4. Hiện popup hỏi xác nhận trước khi Xóa (tự động theo ngôn ngữ đang chọn)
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
    }).then(function (ketQua) {
        if (ketQua.isConfirmed) {
            guiYeuCauPost(urlXoa, function () {
                baoThanhCongVaTaiLai(lang.deletedSuccess || 'OK');
            });
        }
    });
}

// 5. Hiện thông báo thành công rồi tải lại trang
function baoThanhCongVaTaiLai(thongBao) {
    Swal.fire({
        icon: 'success',
        title: thongBao,
        timer: 1000,
        showConfirmButton: false
    }).then(function () {
        window.location.reload();
    });
}

// 6. Hiện thông báo nhỏ ở góc phải (không tải lại trang)
function baoThanhCong(thongBao) {
    Swal.fire({
        toast: true,
        position: 'top-end',
        icon: 'success',
        title: thongBao,
        showConfirmButton: false,
        timer: 2200
    });
}

// 7. Biến thẻ <table> bình thường thành bảng có Tìm kiếm + Sắp xếp + Phân trang
function khoiTaoBangDuLieu(selector) {
    const bang = document.querySelector(selector);
    if (!bang) return null;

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

// 8. Áp dụng Theme màu và lưu vào trình duyệt
function apDungTheme(tenTheme) {
    const danhSachTheme = [
        'theme-default', 'theme-ocean',
        'theme-emerald', 'theme-indigo', 'theme-crimson', 'theme-slate'
    ];
    danhSachTheme.forEach(function (t) { $('body').removeClass(t); });
    $('body').addClass(tenTheme);
    localStorage.setItem('corebiz_theme', tenTheme);

    $('.btn-pick-theme').removeClass('active');
    $('.btn-pick-theme[data-theme="' + tenTheme + '"]').addClass('active');
}

// =========================================================================
// KHỞI CHẠY KHI TRANG WEB TẢI XONG
// =========================================================================
$(document).ready(function () {
    // Khôi phục Theme màu đã chọn (mặc định: theme-default)
    const themeDaLuu = localStorage.getItem('corebiz_theme') || 'theme-default';
    apDungTheme(themeDaLuu);

    $('.btn-pick-theme').on('click', function (e) {
        e.preventDefault();
        apDungTheme($(this).data('theme'));
    });

    // Bật / tắt thanh menu bên trái
    $('#btnToggleSidebar').on('click', function () {
        if (window.innerWidth < 992) {
            $('#erpSidebar').toggleClass('mobile-open');
        } else {
            $('#erpSidebar').toggleClass('collapsed');
        }
    });

    // Mở popup Tra cứu mã nhanh toàn công ty
    let boDemChoGo = null;
    const lang = window.NgonNgu || {};

    $('#btnOpenGlobalSearch').on('click', function () {
        $('#globalSearchInput').val('');
        $('#globalSearchResults').html('<div class="text-muted small">' + (lang.quickSearchHint || '') + '</div>');
        bootstrap.Modal.getOrCreateInstance('#globalSearchModal').show();
        setTimeout(function () { $('#globalSearchInput').focus(); }, 250);
    });

    $('#globalSearchInput').on('input', function () {
        const tuKhoa = $(this).val().trim();
        clearTimeout(boDemChoGo);

        if (!tuKhoa) {
            $('#globalSearchResults').html('<div class="text-muted small">' + (lang.quickSearchHint || '') + '</div>');
            return;
        }

        boDemChoGo = setTimeout(function () {
            $.get('/?handler=GlobalSearch', { code: tuKhoa }, function (danhSach) {
                if (!danhSach || danhSach.length === 0) {
                    $('#globalSearchResults').html('<div class="alert alert-light border mb-0">' + (lang.zeroRecords || 'No data') + '</div>');
                    return;
                }

                let html = '<div class="list-group">';
                danhSach.forEach(function (muc) {
                    html += '<a href="' + muc.route + '" class="list-group-item list-group-item-action d-flex justify-content-between align-items-center">';
                    html += '  <div>';
                    html += '    <span class="badge bg-primary me-2">' + muc.code + '</span>';
                    html += '    <strong>' + muc.title + '</strong>';
                    html += '    <div class="small text-muted">' + muc.subtitle + '</div>';
                    html += '  </div>';
                    html += '  <span class="badge bg-secondary-subtle text-secondary">' + muc.moduleName + '</span>';
                    html += '</a>';
                });
                html += '</div>';
                $('#globalSearchResults').html(html);
            });
        }, 180);
    });

    // Nhấn Ctrl + K để mở nhanh ô tìm mã
    $(document).on('keydown', function (e) {
        if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === 'k') {
            e.preventDefault();
            $('#btnOpenGlobalSearch').click();
        }
    });
});
