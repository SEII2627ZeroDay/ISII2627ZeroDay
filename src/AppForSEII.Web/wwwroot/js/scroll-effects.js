window.initScrollEffects = () => {
    const observer = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                entry.target.classList.add('is-visible');
            }
        });
    }, { threshold: 0.12 });

    document.querySelectorAll('[data-reveal]').forEach(el => observer.observe(el));

    const hero = document.querySelector('.hero-stage');
    if (hero) {
        window.addEventListener('scroll', () => {
            const y = window.scrollY;
            if (y < 900) {
                hero.style.backgroundPositionY = `calc(50% + ${y * 0.22}px)`;
            }
        }, { passive: true });
    }
};
