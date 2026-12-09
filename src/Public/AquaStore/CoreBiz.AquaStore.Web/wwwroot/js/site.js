// =========================================================================
// AQUAFEED PRO — VANILLA JAVASCRIPT THUẦN (KHÔNG JQUERY / KHÔNG FRAMEWORK)
// =========================================================================

function formatVnd(amount) {
    return Math.round(Number(amount) || 0).toLocaleString('vi-VN') + 'đ';
}

function showStoreToast(message) {
    const toastEl = document.getElementById('storeToast');
    const bodyEl = document.getElementById('storeToastBody');
    if (!toastEl || !bodyEl) return;
    bodyEl.textContent = message;
    bootstrap.Toast.getOrCreateInstance(toastEl, { delay: 2400 }).show();
}

function updateCartBadge(count) {
    const badge = document.getElementById('navCartCount');
    if (badge) {
        badge.textContent = String(count);
        badge.classList.toggle('d-none', Number(count) <= 0);
    }
}

async function addToCartAjax(productId, quantity) {
    try {
        const res = await fetch('/Cart/AddAjax', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ productId: Number(productId), quantity: Number(quantity) || 1 })
        });
        if (!res.ok) throw new Error('Request failed');
        const data = await res.json();
        if (data && data.ok) {
            updateCartBadge(data.totalPacks);
            showStoreToast(data.message || 'Đã thêm sản phẩm vào giỏ hàng!');
        }
    } catch {
        showStoreToast('Không thể thêm vào giỏ hàng, vui lòng thử lại.');
    }
}

document.addEventListener('DOMContentLoaded', function () {
    // 1. Nút "Thêm vào giỏ" nhanh trên các Card sản phẩm
    document.querySelectorAll('.btn-add-cart').forEach(function (btn) {
        btn.addEventListener('click', function () {
            const id = btn.getAttribute('data-id');
            addToCartAjax(id, 1);
        });
    });

    // 2. Trang Chi tiết sản phẩm: Tự quy đổi Bao -> Kg & tính chiết khấu theo số lượng
    const detailQtyInput = document.getElementById('detailQtyInput');
    if (detailQtyInput) {
        const kgPerPack = Number(detailQtyInput.getAttribute('data-kg')) || 25;
        const retailPrice = Number(detailQtyInput.getAttribute('data-retail')) || 0;
        const wholesalePrice = Number(detailQtyInput.getAttribute('data-wholesale')) || 0;
        const dealerPrice = Number(detailQtyInput.getAttribute('data-dealer')) || 0;

        const recalcDetail = function () {
            const qty = Math.max(1, parseInt(detailQtyInput.value, 10) || 1);
            detailQtyInput.value = String(qty);

            const unitPrice = qty >= 50 ? dealerPrice : qty >= 10 ? wholesalePrice : retailPrice;
            const tierName = qty >= 50
                ? 'Áp dụng Giá Đại lý (≥50 bao)'
                : qty >= 10
                    ? 'Áp dụng Giá Sỉ (10–49 bao)'
                    : 'Áp dụng Giá Lẻ (1–9 bao)';

            const totalKg = qty * kgPerPack;
            const totalMoney = qty * unitPrice;

            const elKg = document.getElementById('detailTotalKg');
            const elTier = document.getElementById('detailPriceTier');
            const elUnit = document.getElementById('detailUnitPrice');
            const elTotal = document.getElementById('detailTotalMoney');

            if (elKg) elKg.textContent = totalKg.toLocaleString('vi-VN') + ' kg (' + (totalKg / 1000).toFixed(2) + ' tấn)';
            if (elTier) elTier.textContent = tierName;
            if (elUnit) elUnit.textContent = formatVnd(unitPrice);
            if (elTotal) elTotal.textContent = formatVnd(totalMoney);
        };

        detailQtyInput.addEventListener('input', recalcDetail);
        document.getElementById('btnQtyMinus')?.addEventListener('click', function () {
            detailQtyInput.value = String(Math.max(1, (parseInt(detailQtyInput.value, 10) || 1) - 1));
            recalcDetail();
        });
        document.getElementById('btnQtyPlus')?.addEventListener('click', function () {
            detailQtyInput.value = String((parseInt(detailQtyInput.value, 10) || 1) + 1);
            recalcDetail();
        });
        document.getElementById('btnDetailAddToCart')?.addEventListener('click', function () {
            const id = this.getAttribute('data-id');
            addToCartAjax(id, parseInt(detailQtyInput.value, 10) || 1);
        });

        recalcDetail();
    }

    // 3. Modal đọc bài viết Kỹ thuật nuôi trên Trang chủ
    document.querySelectorAll('.btn-read-article').forEach(function (btn) {
        btn.addEventListener('click', function () {
            const title = btn.getAttribute('data-title') || '';
            const category = btn.getAttribute('data-category') || '';
            const content = btn.getAttribute('data-content') || '';
            const img = btn.getAttribute('data-image') || '';

            document.getElementById('articleModalTitle').textContent = title;
            document.getElementById('articleModalCategory').textContent = category;
            document.getElementById('articleModalContent').textContent = content;
            const imgEl = document.getElementById('articleModalImg');
            if (imgEl) imgEl.src = img;

            bootstrap.Modal.getOrCreateInstance(document.getElementById('articleModal')).show();
        });
    });

    // 4. Form Yêu cầu Báo giá sỉ nhanh trên Modal Navbar
    const quickQuoteForm = document.getElementById('quickQuoteModalForm');
    if (quickQuoteForm) {
        quickQuoteForm.addEventListener('submit', async function (e) {
            e.preventDefault();
            const payload = {
                ContactName: document.getElementById('qqName').value.trim(),
                Phone: document.getElementById('qqPhone').value.trim(),
                Province: document.getElementById('qqProvince').value.trim(),
                PondArea: document.getElementById('qqArea').value.trim(),
                TargetSpecies: document.getElementById('qqSpecies').value,
                ExpectedTonsPerMonth: Number(document.getElementById('qqTons').value) || 5,
                Note: document.getElementById('qqNote').value.trim()
            };

            const res = await fetch('/Orders/SubmitQuoteAjax', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(payload)
            });
            const data = await res.json();
            if (data && data.ok) {
                bootstrap.Modal.getOrCreateInstance(document.getElementById('quickQuoteModal')).hide();
                quickQuoteForm.reset();
                showStoreToast('Đã gửi yêu cầu báo giá mã ' + data.quoteCode + '! Kỹ thuật sẽ liên hệ ngay.');
            }
        });
    }

    // 5. Lọc nhanh sản phẩm theo Tab trên Trang chủ
    const homeTabs = document.querySelectorAll('.aq-home-tab');
    if (homeTabs.length > 0) {
        homeTabs.forEach(function (tab) {
            tab.addEventListener('click', function () {
                homeTabs.forEach(function (t) {
                    t.classList.remove('btn-navy', 'active');
                    t.classList.add('btn-outline-secondary');
                });
                tab.classList.remove('btn-outline-secondary');
                tab.classList.add('btn-navy', 'active');

                const selectedCat = tab.getAttribute('data-cat');
                document.querySelectorAll('.aq-home-prod-col').forEach(function (card) {
                    const cat = card.getAttribute('data-category');
                    card.classList.toggle('d-none', selectedCat !== 'ALL' && cat !== selectedCat);
                });
            });
        });
    }

    // 6. Công cụ ước tính lượng cám/ngày trên Trang chủ
    const calcSpecies = document.getElementById('calcSpecies');
    const calcCount = document.getElementById('calcCount');
    const calcWeightG = document.getElementById('calcWeightG');
    if (calcSpecies && calcCount && calcWeightG) {
        const recalcFeed = function () {
            const parts = (calcSpecies.value || '0.045|24000').split('|');
            const rate = parseFloat(parts[0]) || 0.04;
            const pricePerKg = parseFloat(parts[1]) || 24000;
            const count = Math.max(0, parseFloat(calcCount.value) || 0);
            const weightG = Math.max(0, parseFloat(calcWeightG.value) || 0);

            const biomassKg = (count * weightG) / 1000;
            const feedKg = biomassKg * rate;
            const bags = feedKg / 25;
            const cost = feedKg * pricePerKg;

            document.getElementById('calcKgDay').textContent = feedKg.toLocaleString('vi-VN', { maximumFractionDigits: 1 }) + ' kg';
            document.getElementById('calcBagsDay').textContent = bags.toLocaleString('vi-VN', { maximumFractionDigits: 1 }) + ' bao';
            document.getElementById('calcCostDay').textContent = Math.round(cost).toLocaleString('vi-VN') + 'đ';
        };
        calcSpecies.addEventListener('change', recalcFeed);
        calcCount.addEventListener('input', recalcFeed);
        calcWeightG.addEventListener('input', recalcFeed);
        recalcFeed();
    }
});

