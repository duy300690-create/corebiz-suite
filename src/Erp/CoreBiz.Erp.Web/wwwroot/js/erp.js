// =========================================================================
// ERP.JS — ĐIỀU KHIỂN KHUNG GIAO DIỆN CHUNG (LÀM MỚI DATA, SIDEBAR, CTRL+K)
// (Toàn bộ hàm jQuery dùng chung đã nằm gọn trong common-jq.js)
// =========================================================================

$(document).ready(function () {
    localStorage.removeItem('corebiz_theme');
    localStorage.removeItem('corebiz_demo_role');
    anHien('.cost-sensitive', false);
    anHien('.cost-hidden-notice', true);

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
