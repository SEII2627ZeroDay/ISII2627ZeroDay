import { initMotionCore, isReducedMotion } from './core.js';

let ctx = null;

export function init(rootEl) {
    if (!rootEl || !initMotionCore()) return;
    destroy();

    if (isReducedMotion()) return;

    const gsap = window.gsap;
    const ScrollTrigger = window.ScrollTrigger;

    ctx = gsap.context(() => {
        const track = rootEl.querySelector('.marquee-track');
        if (!track) return;

        const loop = gsap.to(track, {
            xPercent: -50,
            repeat: -1,
            duration: 18,
            ease: 'none'
        });

        ScrollTrigger.create({
            trigger: rootEl,
            start: 'top bottom',
            end: 'bottom top',
            onUpdate: (self) => {
                const vel = self.getVelocity();
                const speed = Math.min(4.5, 1 + Math.abs(vel) / 400);
                const skew = Math.max(-10, Math.min(10, vel / 220));
                gsap.to(loop, { timeScale: vel >= 0 ? speed : -speed, duration: 0.25, overwrite: 'auto' });
                gsap.to(track, { skewX: skew, duration: 0.25, overwrite: 'auto' });
            }
        });
    }, rootEl);
}

export function destroy() {
    if (ctx) {
        ctx.revert();
        ctx = null;
    }
}
