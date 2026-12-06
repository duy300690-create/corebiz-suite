// =========================================================================
// CÁC HÀM JQUERY & HIỆU ỨNG TƯƠNG TÁC CHO CỔNG PUBLIC COREBIZ
// =========================================================================

// 1. Lấy mã token bảo mật chống CSRF của Razor Pages
function layTokenBaoMat() {
    return $('input[name="__RequestVerificationToken"]').first().val() || '';
}

// Lấy màu chủ đạo từ CSS Theme hiện hành để đồng bộ nút SweetAlert2
function layMauThemeHienTai() {
    const mau = getComputedStyle(document.body).getPropertyValue('--cb-primary').trim();
    return mau || '#2563eb';
}

// 2. Hiện thông báo dạng Toast nhỏ ở góc phải màn hình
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

// 3. Hiện popup thông báo rõ ràng
function hienPopupThongBao(icon, tieuDe, noiDung) {
    const lang = window.NgonNgu || {};
    Swal.fire({
        icon: icon || 'info',
        title: tieuDe || '',
        text: noiDung || '',
        confirmButtonText: lang.close || 'Đóng',
        confirmButtonColor: layMauThemeHienTai()
    });
}

// 4. Gửi dữ liệu dạng JSON lên Server bằng jQuery AJAX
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
            hienPopupThongBao('error', lang.errorTitle || 'Error', loi);
        }
    });
}

// 5. Áp dụng Theme màu và lưu vào trình duyệt (đồng bộ danh sách theme với ERP)
function apDungTheme(tenTheme) {
    const danhSachTheme = [
        'theme-default', 'theme-ocean',
        'theme-emerald', 'theme-indigo', 'theme-crimson', 'theme-slate'
    ];
    if (!danhSachTheme.includes(tenTheme)) {
        tenTheme = 'theme-default';
    }
    danhSachTheme.forEach(function (t) { $('body').removeClass(t); });
    $('body').addClass(tenTheme);
    localStorage.setItem('corebiz_public_theme', tenTheme);

    $('.btn-pick-theme').removeClass('active');
    $('.btn-pick-theme[data-theme="' + tenTheme + '"]').addClass('active');
}

// 6. Chọn nhanh một sản phẩm để điền vào form Yêu cầu báo giá (hỗ trợ cả Trang chủ & trang Danh mục)
function chonSanPhamBaoGia(maSku, tenSanPham) {
    const lang = window.NgonNgu || {};
    const $inputMsg = $('#Inquiry_Message');

    // Nếu đang ở trang khác (như /Products) không có form #Inquiry_Message -> điều hướng sang /Contact kèm tham số
    if ($inputMsg.length === 0) {
        const targetUrl = '/Contact?quoteSku=' + encodeURIComponent(maSku || '') + '&quoteName=' + encodeURIComponent(tenSanPham || '');
        window.location.href = targetUrl;
        return;
    }

    const prefix = lang.quotePromptPrefix || 'Tôi cần báo giá sản phẩm';
    $inputMsg.val(prefix + ': [' + maSku + '] ' + tenSanPham + ' — ');

    const elLienHe = document.getElementById('contact');
    if (elLienHe) {
        elLienHe.scrollIntoView({ behavior: 'smooth', block: 'start' });
    }
    $('.contact-banner').addClass('highlight-pulse');
    setTimeout(function () {
        $('.contact-banner').removeClass('highlight-pulse');
        $inputMsg.trigger('focus');
    }, 800);

    hienThongBaoToast('success', lang.quoteSelectedToast || 'OK');
}

// 7. Mở modal xem nhanh thông số kỹ thuật sản phẩm (kèm ảnh sản phẩm)
function xemChiTietSanPham(btn) {
    const $btn = $(btn);
    const lang = window.NgonNgu || {};
    const code = $btn.data('code') || '';
    const name = $btn.data('name') || '';
    const category = $btn.data('category') || '';
    const badge = $btn.data('badge') || '';
    const highlight = $btn.data('highlight') || '';
    const summary = $btn.data('summary') || '';
    const image = $btn.data('image') || '';

    const imgBlock = image
        ? '<div class="mb-3 rounded-3 overflow-hidden border" style="aspect-ratio: 16/9; background:#f8fafc;">' +
              '<img src="' + escapeHtml(image) + '" alt="' + escapeHtml(name) + '" style="width:100%;height:100%;object-fit:cover;" />' +
          '</div>'
        : '';

    const htmlNoiDung =
        '<div class="text-start small">' +
            imgBlock +
            '<div class="d-flex justify-content-between align-items-center mb-3 pb-2 border-bottom">' +
                '<span class="sku-chip">' + (lang.codeLabel || 'SKU') + ': ' + escapeHtml(code) + '</span>' +
                '<span class="cb-badge cb-badge-blue">' + escapeHtml(badge) + '</span>' +
            '</div>' +
            '<div class="mb-2"><strong>' + (lang.category || 'Danh mục') + ':</strong> ' + escapeHtml(category) + '</div>' +
            '<div class="mb-2"><strong>' + (lang.highlight || 'Điểm nổi bật') + ':</strong> <span class="text-primary fw-semibold">' + escapeHtml(highlight) + '</span></div>' +
            '<div class="mt-3 p-3 bg-light rounded-3 border">' +
                '<div class="fw-bold mb-1">' + (lang.summary || 'Mô tả kỹ thuật') + '</div>' +
                '<div class="text-secondary">' + escapeHtml(summary) + '</div>' +
            '</div>' +
        '</div>';

    Swal.fire({
        title: name,
        html: htmlNoiDung,
        showCancelButton: true,
        confirmButtonText: '<i class="bi bi-send me-1"></i> ' + (lang.requestQuoteThis || 'Báo giá sản phẩm này'),
        cancelButtonText: lang.close || 'Đóng',
        confirmButtonColor: layMauThemeHienTai()
    }).then(function (result) {
        if (result.isConfirmed) {
            chonSanPhamBaoGia(code, name);
        }
    });
}

// 8. Mở modal đọc tin tức doanh nghiệp (kèm ảnh bìa)
function xemChiTietTinTuc(btn) {
    const $btn = $(btn);
    const lang = window.NgonNgu || {};
    const title = $btn.data('title') || '';
    const category = $btn.data('category') || '';
    const date = $btn.data('date') || '';
    const excerpt = $btn.data('excerpt') || '';
    const image = $btn.data('image') || '';

    const imgBlock = image
        ? '<div class="mb-3 rounded-3 overflow-hidden border" style="aspect-ratio: 16/9;">' +
              '<img src="' + escapeHtml(image) + '" alt="' + escapeHtml(title) + '" style="width:100%;height:100%;object-fit:cover;" />' +
          '</div>'
        : '';

    const htmlTin =
        '<div class="text-start">' +
            imgBlock +
            '<div class="d-flex justify-content-between align-items-center small text-secondary mb-3 pb-2 border-bottom">' +
                '<span class="cb-badge cb-badge-blue">' + escapeHtml(category) + '</span>' +
                '<span>' + (lang.publishedOn || 'Ngày đăng') + ': <strong>' + escapeHtml(date) + '</strong></span>' +
            '</div>' +
            '<p class="text-dark mb-0" style="line-height:1.75;">' + escapeHtml(excerpt) + '</p>' +
        '</div>';

    Swal.fire({
        title: title,
        html: htmlTin,
        width: 640,
        confirmButtonText: lang.close || 'Đóng',
        confirmButtonColor: layMauThemeHienTai()
    });
}

// 9. Lọc sản phẩm tức thì ở phía trình duyệt (kết hợp ô tìm kiếm + nút danh mục)
function locSanPhamTucThi() {
    const tuKhoa = ($('#publicSearchInput').val() || '').trim().toLowerCase();
    const danhMuc = ($('#publicCategorySelect').val() || '').trim();
    let soLuongHienThi = 0;

    $('.product-item-col').each(function () {
        const $item = $(this);
        const textTim = ($item.data('search') || '').toString().toLowerCase();
        const catGoc = ($item.data('category-raw') || '').toString();

        const khopTuKhoa = !tuKhoa || textTim.indexOf(tuKhoa) !== -1;
        const khopDanhMuc = !danhMuc || danhMuc === 'Tất cả' || catGoc === danhMuc;

        if (khopTuKhoa && khopDanhMuc) {
            $item.removeClass('d-none').addClass('is-visible');
            soLuongHienThi++;
        } else {
            $item.addClass('d-none');
        }
    });

    if ($('#visibleProductCount').length) {
        $('#visibleProductCount').text(soLuongHienThi);
    }

    if (soLuongHienThi === 0) {
        $('#publicEmptyProducts').removeClass('d-none');
    } else {
        $('#publicEmptyProducts').addClass('d-none');
    }
}

// 10. Sao chép nhanh text vào clipboard (email/hotline)
function saoChepNhanh(giaTri, thongBao) {
    if (navigator.clipboard && navigator.clipboard.writeText) {
        navigator.clipboard.writeText(giaTri).then(function () {
            hienThongBaoToast('success', thongBao || giaTri);
        });
    }
}

// Hàm phụ tránh lỗi HTML khi chèn chuỗi động vào SweetAlert
function escapeHtml(str) {
    return String(str)
        .replace(/&/g, '&amp;')
        .replace(/</g, '&lt;')
        .replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;');
}

// 11. Hiệu ứng cuộn trang: thanh tiến trình, Scroll Reveal & đếm số KPI động
function khoiTaoHieuUngCuon() {
    // Thanh tiến trình cuộn & trạng thái navbar (tối ưu bằng requestAnimationFrame)
    let ticking = false;
    function capNhatKhiCuon() {
        const scrollTop = window.scrollY || document.documentElement.scrollTop || 0;
        const docHeight = document.documentElement.scrollHeight - document.documentElement.clientHeight;
        const percent = docHeight > 0 ? Math.min(100, (scrollTop / docHeight) * 100) : 0;

        const bar = document.getElementById('scrollProgressBar');
        if (bar) {
            bar.style.width = percent.toFixed(1) + '%';
        }

        const nav = document.getElementById('mainNavbar');
        if (nav) {
            nav.classList.toggle('scrolled', scrollTop > 20);
        }

        if (scrollTop > 360) {
            $('#btnBackToTop').css('display', 'inline-flex');
        } else {
            $('#btnBackToTop').hide();
        }
        ticking = false;
    }

    window.addEventListener('scroll', function () {
        if (!ticking) {
            window.requestAnimationFrame(capNhatKhiCuon);
            ticking = true;
        }
    }, { passive: true });
    capNhatKhiCuon();

    // IntersectionObserver cho hiệu ứng Reveal & đếm số KPI
    const revealEls = document.querySelectorAll('.reveal-up');
    const counterEls = document.querySelectorAll('.kpi-counter');

    if ('IntersectionObserver' in window) {
        const revealObserver = new IntersectionObserver(function (entries, obs) {
            entries.forEach(function (entry) {
                if (entry.isIntersecting) {
                    entry.target.classList.add('is-visible');
                    obs.unobserve(entry.target);
                }
            });
        }, { threshold: 0.08, rootMargin: '0px 0px -24px 0px' });

        revealEls.forEach(function (el) { revealObserver.observe(el); });

        const counterObserver = new IntersectionObserver(function (entries, obs) {
            entries.forEach(function (entry) {
                if (!entry.isIntersecting) return;
                chayDemSo(entry.target);
                obs.unobserve(entry.target);
            });
        }, { threshold: 0.25 });

        counterEls.forEach(function (el) { counterObserver.observe(el); });
    } else {
        revealEls.forEach(function (el) { el.classList.add('is-visible'); });
        counterEls.forEach(function (el) { el.textContent = el.getAttribute('data-target') || '0'; });
    }
}

function chayDemSo(el) {
    const rawTarget = (el.getAttribute('data-target') || '0').replace(',', '.');
    const target = parseFloat(rawTarget);
    const decimals = parseInt(el.getAttribute('data-decimals') || '0', 10);
    if (isNaN(target)) return;

    const duration = 900;
    const startTime = performance.now();

    function frame(now) {
        const progress = Math.min(1, (now - startTime) / duration);
        const eased = 1 - Math.pow(1 - progress, 3);
        const current = target * eased;
        el.textContent = decimals > 0 ? current.toFixed(decimals) : Math.round(current).toString();
        if (progress < 1) {
            requestAnimationFrame(frame);
        } else {
            el.textContent = decimals > 0 ? target.toFixed(decimals) : Math.round(target).toString();
        }
    }

    requestAnimationFrame(frame);
}

// =========================================================================
// KHỞI CHẠY KHI TRANG WEB TẢI XONG
// =========================================================================
$(document).ready(function () {
    // Khôi phục theme đã lưu
    const themeDaLuu = localStorage.getItem('corebiz_public_theme') || 'theme-default';
    apDungTheme(themeDaLuu);

    $('.btn-pick-theme').on('click', function (e) {
        e.preventDefault();
        apDungTheme($(this).data('theme'));
    });

    // Khởi tạo hiệu ứng cuộn & đếm KPI
    khoiTaoHieuUngCuon();

    // Bấm chọn pill danh mục sản phẩm
    $('.category-pill-btn').on('click', function () {
        if ($(this).is('a')) return;
        $('.category-pill-btn').removeClass('active');
        $(this).addClass('active');
        $('#publicCategorySelect').val($(this).data('category'));
        locSanPhamTucThi();
    });

    // Lọc tức thì khi gõ ô tìm kiếm hoặc đổi dropdown danh mục
    $('#publicSearchInput').on('input', locSanPhamTucThi);
    $('#publicCategorySelect').on('change', function () {
        const val = $(this).val();
        $('.category-pill-btn').removeClass('active');
        $('.category-pill-btn[data-category="' + val + '"]').addClass('active');
        locSanPhamTucThi();
    });

    // Nút xóa bộ lọc nhanh
    $('#btnPublicClearFilter').on('click', function (e) {
        e.preventDefault();
        $('#publicSearchInput').val('');
        $('#publicCategorySelect').val('Tất cả');
        $('.category-pill-btn').removeClass('active');
        $('.category-pill-btn[data-category="Tất cả"]').addClass('active');
        locSanPhamTucThi();
    });

    // Nút xem chi tiết & nút báo giá sản phẩm
    $(document).on('click', '.btn-product-detail', function () {
        xemChiTietSanPham(this);
    });
    $(document).on('click', '.btn-product-quote', function () {
        chonSanPhamBaoGia($(this).data('code'), $(this).data('name'));
    });

    // Nút đọc tin tức
    $(document).on('click', '.btn-news-detail', function () {
        xemChiTietTinTuc(this);
    });

    // Nút sao chép email liên hệ
    $('#btnCopyEmail').on('click', function () {
        const lang = window.NgonNgu || {};
        saoChepNhanh($(this).data('email'), lang.copiedEmail || 'Copied');
    });

    // Gửi form liên hệ bằng jQuery AJAX (không giật/tải lại cả trang)
    $('#publicContactForm').on('submit', function (e) {
        e.preventDefault();
        const lang = window.NgonNgu || {};
        const duLieu = {
            FullName: ($('#Inquiry_FullName').val() || '').trim(),
            Phone: ($('#Inquiry_Phone').val() || '').trim(),
            Company: ($('#Inquiry_Company').val() || '').trim(),
            Email: ($('#Inquiry_Email').val() || '').trim(),
            ServiceInterest: $('#Inquiry_ServiceInterest').val() || '',
            Message: ($('#Inquiry_Message').val() || '').trim()
        };

        if (!duLieu.FullName || !duLieu.Phone) {
            hienPopupThongBao('warning', lang.errorTitle || 'Warning', lang.requiredError || 'Please fill required fields.');
            return;
        }

        const $btn = $('#btnSubmitContact');
        const btnHtmlCu = $btn.html();
        $btn.prop('disabled', true).html('<span class="spinner-border spinner-border-sm me-2"></span>' + (lang.sending || '...'));

        guiDuLieuJson('/?handler=ContactAjax', duLieu, function (res) {
            $btn.prop('disabled', false).html(btnHtmlCu);
            if (res && res.ok) {
                hienPopupThongBao('success', lang.successTitle || 'OK', res.message);
                $('#publicContactForm')[0].reset();
            } else {
                hienPopupThongBao('warning', lang.errorTitle || 'Warning', (res && res.message) || lang.requiredError);
            }
        });

        $(document).one('ajaxError', function () {
            $btn.prop('disabled', false).html(btnHtmlCu);
        });
    });

    // Cuộn lên đầu trang
    $('#btnBackToTop').on('click', function () {
        window.scrollTo({ top: 0, behavior: 'smooth' });
    });
});
