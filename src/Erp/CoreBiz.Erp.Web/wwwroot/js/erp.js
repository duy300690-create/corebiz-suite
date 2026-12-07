// =========================================================================
// CÁC HÀM JQUERY DÙNG CHUNG (ĐƠN GIẢN, HỖ TRỢ ĐA NGÔN NGỮ & CHỌN THEME)
// =========================================================================

// 1. Lấy mã token bảo mật chống CSRF của Razor Pages
function layTokenBaoMat() {
    return $('input[name="__RequestVerificationToken"]').first().val() || '';
}

// 1b. Định dạng tiền tệ VND có dấu chấm phân tách hàng nghìn (VD: 1.250.000 VND)
function dinhDangVnd(so) {
    return Math.round(Number(so) || 0).toLocaleString('vi-VN') + ' VND';
}

// 1c. Đọc giá trị số nguyên từ ô input tiền tệ có dấu chấm/phẩy (hỗ trợ số âm)
function docSoTien(giaTri) {
    if (giaTri === null || giaTri === undefined) return 0;
    const raw = String(giaTri).trim();
    const isNeg = raw.startsWith('-');
    const digits = raw.replace(/[^\d]/g, '');
    if (!digits) return 0;
    const num = parseInt(digits, 10);
    return isNeg ? -num : num;
}

// 1d. Định dạng chuỗi số cho ô input tiền tệ (VD: 615000 -> "615.000")
function dinhDangChuoiTien(giaTri, choPhepAm) {
    const raw = String(giaTri ?? '').trim();
    if (raw === '' || (choPhepAm && raw === '-')) return raw;
    const isNeg = choPhepAm && raw.startsWith('-');
    const digits = raw.replace(/[^\d]/g, '');
    if (!digits) return isNeg ? '-' : '';
    const formatted = parseInt(digits, 10).toLocaleString('vi-VN');
    return isNeg ? '-' + formatted : formatted;
}

// 1e. Gán số tiền đã định dạng vào ô input .money-input
function datGiaTriTien(selector, so) {
    const $el = $(selector);
    const allowNeg = $el.data('allow-negative') === true || $el.data('allow-negative') === 'true';
    $el.val(dinhDangChuoiTien(Math.round(Number(so) || 0), allowNeg));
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

// 9. Chuyển Vai trò Demo (RBAC F-04: Ẩn 100% Giá vốn & Lãi gộp với Kế toán bán hàng, Thủ kho, Sales)
function apDungVaiTroDemo(role) {
    const lang = window.NgonNgu || {};
    const labels = {
        director: lang.roleDirector || 'Giám đốc',
        chief: lang.roleChief || 'Kế toán trưởng',
        sales_acc: lang.roleSalesAcc || 'Kế toán bán hàng (Ẩn giá nhập)',
        warehouse: lang.roleWarehouse || 'Thủ kho (Ẩn giá nhập)',
        sales: lang.roleSales || 'Nhân viên bán hàng (Ẩn giá nhập)'
    };
    if (!labels[role]) role = 'director';
    localStorage.setItem('corebiz_demo_role', role);

    const duocXemGiaVon = (role === 'director' || role === 'chief');
    $('#demoRoleText').text(labels[role]);
    $('.btn-pick-role').removeClass('active');
    $('.btn-pick-role[data-role="' + role + '"]').addClass('active');

    if (duocXemGiaVon) {
        $('.cost-sensitive').removeClass('d-none');
        $('.cost-hidden-notice').addClass('d-none');
    } else {
        $('.cost-sensitive').addClass('d-none');
        $('.cost-hidden-notice').removeClass('d-none');
    }
}

// =========================================================================
// KHỞI CHẠY KHI TRANG WEB TẢI XONG
// =========================================================================
$(document).ready(function () {
    // Khôi phục Theme màu đã chọn (mặc định: theme-default)
    const themeDaLuu = localStorage.getItem('corebiz_theme') || 'theme-default';
    apDungTheme(themeDaLuu);

    // Khôi phục Vai trò Demo RBAC
    const roleDaLuu = localStorage.getItem('corebiz_demo_role') || 'director';
    apDungVaiTroDemo(roleDaLuu);

    $('.btn-pick-role').on('click', function (e) {
        e.preventDefault();
        const roleMoi = $(this).data('role');
        apDungVaiTroDemo(roleMoi);
        const lang = window.NgonNgu || {};
        baoThanhCong((lang.roleSwitched || 'Đã đổi chức vụ:') + ' ' + $('#demoRoleText').text());
    });

    $('.btn-pick-theme').on('click', function (e) {
        e.preventDefault();
        apDungTheme($(this).data('theme'));
    });

    // Tự động định dạng các ô nhập tiền tệ (.money-input) khi tải trang & khi người dùng gõ
    $('.money-input').each(function () {
        const allowNeg = $(this).data('allow-negative') === true || $(this).data('allow-negative') === 'true';
        $(this).val(dinhDangChuoiTien($(this).val(), allowNeg));
    });

    $(document).on('input', '.money-input', function () {
        const allowNeg = $(this).data('allow-negative') === true || $(this).data('allow-negative') === 'true';
        const formatted = dinhDangChuoiTien($(this).val(), allowNeg);
        $(this).val(formatted);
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
