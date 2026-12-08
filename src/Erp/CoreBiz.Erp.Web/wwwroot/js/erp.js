// =========================================================================
// ERP.JS — ĐIỀU KHIỂN KHUNG GIAO DIỆN CHUNG (THEME, CHỨC VỤ ẨN GIÁ, SIDEBAR, CTRL+K)
// (Toàn bộ hàm jQuery dùng chung đã nằm gọn trong common-jq.js)
// =========================================================================

// Áp dụng Theme màu và lưu vào trình duyệt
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

// Chuyển chức vụ xem thử (ẩn/hiện giá nhập & bảng lời lỗ)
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

    anHien('.cost-sensitive', !duocXemGiaVon);
    anHien('.cost-hidden-notice', duocXemGiaVon);
}

$(document).ready(function () {
    apDungTheme(localStorage.getItem('corebiz_theme') || 'theme-default');
    apDungVaiTroDemo(localStorage.getItem('corebiz_demo_role') || 'director');

    $('.btn-pick-role').on('click', function (e) {
        e.preventDefault();
        apDungVaiTroDemo($(this).data('role'));
        const lang = window.NgonNgu || {};
        thongBaoNhanh((lang.roleSwitched || 'Đã đổi chức vụ:') + ' ' + $('#demoRoleText').text(), 'success');
    });

    $('.btn-pick-theme').on('click', function (e) {
        e.preventDefault();
        apDungTheme($(this).data('theme'));
    });

    $('#btnToggleSidebar').on('click', function () {
        if (window.innerWidth < 992) {
            $('#erpSidebar').toggleClass('mobile-open');
        } else {
            $('#erpSidebar').toggleClass('collapsed');
        }
    });

    // Tra cứu mã nhanh toàn công ty (Ctrl + K)
    let boDemChoGo = null;
    const lang = window.NgonNgu || {};

    $('#btnOpenGlobalSearch').on('click', function () {
        $('#globalSearchInput').val('');
        $('#globalSearchResults').html('<div class="text-muted small">' + (lang.quickSearchHint || '') + '</div>');
        moModal('#globalSearchModal');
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
            goiGet('/?handler=GlobalSearch', { code: tuKhoa }, function (danhSach) {
                if (!danhSach || danhSach.length === 0) {
                    $('#globalSearchResults').html('<div class="alert alert-light border mb-0">' + (lang.zeroRecords || 'No data') + '</div>');
                    return;
                }

                let html = '<div class="list-group">';
                danhSach.forEach(function (muc) {
                    html += '<a href="' + muc.route + '" class="list-group-item list-group-item-action d-flex justify-content-between align-items-center">';
                    html += '  <div><span class="badge bg-primary me-2">' + muc.code + '</span><strong>' + muc.title + '</strong><div class="small text-muted">' + muc.subtitle + '</div></div>';
                    html += '  <span class="badge bg-secondary-subtle text-secondary">' + muc.moduleName + '</span>';
                    html += '</a>';
                });
                html += '</div>';
                $('#globalSearchResults').html(html);
            });
        }, 180);
    });

    $(document).on('keydown', function (e) {
        if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === 'k') {
            e.preventDefault();
            $('#btnOpenGlobalSearch').click();
        }
    });
});
