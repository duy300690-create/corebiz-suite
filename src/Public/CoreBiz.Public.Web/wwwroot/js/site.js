document.addEventListener("DOMContentLoaded", () => {
    if (typeof AOS !== "undefined") {
        AOS.init({
            duration: 650,
            easing: "ease-out-cubic",
            once: true,
            offset: 60
        });
    }

    if (typeof Swiper !== "undefined") {
        new Swiper(".product-swiper", {
            slidesPerView: 1,
            spaceBetween: 20,
            grabCursor: true,
            autoplay: {
                delay: 4200,
                disableOnInteraction: false
            },
            pagination: {
                el: ".swiper-pagination",
                clickable: true
            },
            navigation: {
                nextEl: ".swiper-next-btn",
                prevEl: ".swiper-prev-btn"
            },
            breakpoints: {
                768: { slidesPerView: 2 },
                1024: { slidesPerView: 3 }
            }
        });
    }

    // Hiệu ứng đếm số nhẹ nhàng ở Hero
    document.querySelectorAll(".count-up").forEach((el) => {
        const target = parseInt(el.getAttribute("data-target") || "0", 10);
        if (!target) return;
        let current = 0;
        const step = Math.max(1, Math.ceil(target / 30));
        const timer = setInterval(() => {
            current += step;
            if (current >= target) {
                el.textContent = String(target);
                clearInterval(timer);
            } else {
                el.textContent = String(current);
            }
        }, 25);
    });
});
