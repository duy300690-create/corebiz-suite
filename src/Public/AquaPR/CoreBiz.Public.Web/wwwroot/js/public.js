// =========================================================================
// CÁC HÀM JQUERY DÙNG CHUNG CHO TRANG PR QUẢNG BÁ THỨC ĂN THỦY SẢN
// (Hoàn toàn độc lập — không bị ảnh hưởng bởi Theme hay Ngôn ngữ của ERP)
// =========================================================================

function layTokenBaoMat() {
    return $('input[name="__RequestVerificationToken"]').first().val() || '';
}

function hienThongBaoToast(icon, thongBao) {
    Swal.fire({
        toast: true,
        position: 'top-end',
        icon: icon || 'success',
        title: thongBao,
        showConfirmButton: false,
        timer: 2500,
        timerProgressBar: true
    });
}

function hienPopupThongBao(icon, tieuDe, noiDung) {
    Swal.fire({
        icon: icon || 'info',
        title: tieuDe || '',
        text: noiDung || '',
        confirmButtonText: 'Đóng',
        confirmButtonColor: '#0284c7'
    });
}

function guiDuLieuJson(url, duLieu, khiThanhCong) {
    $.ajax({
        url: url,
        type: 'POST',
        contentType: 'application/json; charset=utf-8',
        headers: { 'RequestVerificationToken': layTokenBaoMat() },
        data: JSON.stringify(duLieu),
        success: function (ketQua) {
            if (khiThanhCong) khiThanhCong(ketQua);
        },
        error: function (xhr) {
            hienPopupThongBao('error', 'Có lỗi xảy ra', xhr.responseText || 'Không thể kết nối máy chủ.');
        }
    });
}

function chonSanPhamBaoGia(maSku, tenSanPham) {
    const $msg = $('#Inquiry_Message');
    if ($msg.length > 0) {
        $msg.val('Tôi cần nhận báo giá đại lý cho sản phẩm: [' + maSku + '] ' + tenSanPham + ' — ');
        const elLienHe = document.getElementById('contact');
        if (elLienHe) elLienHe.scrollIntoView({ behavior: 'smooth', block: 'start' });
        $('.contact-banner').addClass('highlight-pulse');
        setTimeout(function () {
            $('.contact-banner').removeClass('highlight-pulse');
            $msg.trigger('focus');
        }, 700);
        hienThongBaoToast('success', 'Đã chọn sản phẩm vào biểu mẫu báo giá');
    } else {
        window.location.href = '/Contact?quoteSku=' + encodeURIComponent(maSku) + '&quoteName=' + encodeURIComponent(tenSanPham);
    }
}

function escapeHtml(str) {
    return String(str || '')
        .replace(/&/g, '&amp;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;');
}

function xemChiTietSanPham(btn) {
    const $btn = $(btn);
    const code = $btn.data('code') || '';
    const name = $btn.data('name') || '';
    const category = $btn.data('category') || '';
    const badge = $btn.data('badge') || '';
    const highlight = $btn.data('highlight') || '';
    const summary = $btn.data('summary') || '';
    const img = $btn.data('image') || '';

    const html =
        '<div class="text-start small">' +
            (img ? '<img src="' + escapeHtml(img) + '" class="img-fluid rounded-3 mb-3 w-100" style="max-height:200px;object-fit:cover;" />' : '') +
            '<div class="d-flex justify-content-between align-items-center mb-3 pb-2 border-bottom">' +
                '<span class="sku-chip">Mã: ' + escapeHtml(code) + '</span>' +
                '<span class="cb-badge cb-badge-blue">' + escapeHtml(badge) + '</span>' +
            '</div>' +
            '<div class="mb-2"><strong>Dòng sản phẩm:</strong> ' + escapeHtml(category) + '</div>' +
            '<div class="mb-2"><strong>Thông số nổi bật:</strong> <span class="text-primary fw-semibold">' + escapeHtml(highlight) + '</span></div>' +
            '<div class="mt-3 p-3 bg-light rounded-3 border text-secondary">' + escapeHtml(summary) + '</div>' +
        '</div>';

    Swal.fire({
        title: name,
        html: html,
        showCancelButton: true,
        confirmButtonText: '<i class="bi bi-send me-1"></i> Nhận báo giá sản phẩm này',
        cancelButtonText: 'Đóng',
        confirmButtonColor: '#0284c7'
    }).then(function (result) {
        if (result.isConfirmed) {
            chonSanPhamBaoGia(code, name);
        }
    });
}

function xemChiTietTinTuc(btn) {
    const $btn = $(btn);
    const title = $btn.data('title') || '';
    const category = $btn.data('category') || '';
    const date = $btn.data('date') || '';
    const excerpt = $btn.data('excerpt') || '';
    const img = $btn.data('image') || '';

    const html =
        '<div class="text-start">' +
            (img ? '<img src="' + escapeHtml(img) + '" class="img-fluid rounded-3 mb-3 w-100" style="max-height:200px;object-fit:cover;" />' : '') +
            '<div class="d-flex justify-content-between align-items-center small text-secondary mb-3 pb-2 border-bottom">' +
                '<span class="cb-badge cb-badge-blue">' + escapeHtml(category) + '</span>' +
                '<span>Ngày đăng: <strong>' + escapeHtml(date) + '</strong></span>' +
            '</div>' +
            '<p class="text-dark mb-0" style="line-height:1.7;">' + escapeHtml(excerpt) + '</p>' +
        '</div>';

    Swal.fire({
        title: title,
        html: html,
        confirmButtonText: 'Đóng',
        confirmButtonColor: '#0284c7'
    });
}

function locSanPhamTucThi() {
    const tuKhoa = ($('#publicSearchInput').val() || '').trim().toLowerCase();
    const danhMuc = ($('#publicCategorySelect').val() || '').trim();
    let dem = 0;

    $('.product-item-col').each(function () {
        const $item = $(this);
        const textTim = ($item.data('search') || '').toString().toLowerCase();
        const catGoc = ($item.data('category-raw') || '').toString();
        const khopTuKhoa = !tuKhoa || textTim.indexOf(tuKhoa) !== -1;
        const khopDanhMuc = !danhMuc || danhMuc === 'Tất cả' || catGoc === danhMuc;

        if (khopTuKhoa && khopDanhMuc) {
            $item.removeClass('d-none');
            dem++;
        } else {
            $item.addClass('d-none');
        }
    });

    $('#publicEmptyProducts').toggleClass('d-none', dem > 0);
}

$(document).ready(function () {
    $('.category-pill-btn').on('click', function () {
        $('.category-pill-btn').removeClass('active');
        $(this).addClass('active');
        $('#publicCategorySelect').val($(this).data('category'));
        locSanPhamTucThi();
    });

    $('#publicSearchInput').on('input', locSanPhamTucThi);
    $('#publicCategorySelect').on('change', function () {
        const val = $(this).val();
        $('.category-pill-btn').removeClass('active');
        $('.category-pill-btn[data-category="' + val + '"]').addClass('active');
        locSanPhamTucThi();
    });

    $('#btnPublicClearFilter').on('click', function (e) {
        e.preventDefault();
        $('#publicSearchInput').val('');
        $('#publicCategorySelect').val('Tất cả');
        $('.category-pill-btn').removeClass('active');
        $('.category-pill-btn[data-category="Tất cả"]').addClass('active');
        locSanPhamTucThi();
    });

    $(document).on('click', '.btn-product-detail', function () { xemChiTietSanPham(this); });
    $(document).on('click', '.btn-product-quote', function () { chonSanPhamBaoGia($(this).data('code'), $(this).data('name')); });
    $(document).on('click', '.btn-news-detail', function () { xemChiTietTinTuc(this); });

    $('#btnCopyEmail').on('click', function () {
        const val = $(this).data('email');
        if (navigator.clipboard && navigator.clipboard.writeText) {
            navigator.clipboard.writeText(val).then(function () {
                hienThongBaoToast('success', 'Đã sao chép email: ' + val);
            });
        }
    });

    $('#publicContactForm').on('submit', function (e) {
        e.preventDefault();
        const duLieu = {
            FullName: ($('#Inquiry_FullName').val() || '').trim(),
            Phone: ($('#Inquiry_Phone').val() || '').trim(),
            Company: ($('#Inquiry_Company').val() || '').trim(),
            Email: ($('#Inquiry_Email').val() || '').trim(),
            ServiceInterest: $('#Inquiry_ServiceInterest').val() || '',
            Message: ($('#Inquiry_Message').val() || '').trim()
        };

        if (!duLieu.FullName || !duLieu.Phone) {
            hienPopupThongBao('warning', 'Thiếu thông tin', 'Vui lòng nhập Họ tên và Số điện thoại để nhận báo giá.');
            return;
        }

        const $btn = $('#btnSubmitContact');
        const oldHtml = $btn.html();
        $btn.prop('disabled', true).html('<span class="spinner-border spinner-border-sm me-2"></span>Đang gửi...');

        guiDuLieuJson('/?handler=ContactAjax', duLieu, function (res) {
            $btn.prop('disabled', false).html(oldHtml);
            if (res && res.ok) {
                hienPopupThongBao('success', 'Đã tiếp nhận yêu cầu!', res.message);
                $('#publicContactForm')[0].reset();
            } else {
                hienPopupThongBao('warning', 'Thông báo', (res && res.message) || 'Vui lòng kiểm tra lại thông tin.');
            }
        });
    });

    $(window).on('scroll', function () {
        $('#btnBackToTop').css('display', $(this).scrollTop() > 360 ? 'inline-flex' : 'none');
    });

    $('#btnBackToTop').on('click', function () {
        window.scrollTo({ top: 0, behavior: 'smooth' });
    });
});
