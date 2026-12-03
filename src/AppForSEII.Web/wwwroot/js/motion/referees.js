import { initMotionCore, isReducedMotion } from './core.js';
import { MOTION_TOKENS } from './tokens.js';

let ctx = null;

export function init(rootEl) {
    if (!rootEl || !initMotionCore()) return;
    destroy();

    if (isReducedMotion()) return;

    const gsap = window.gsap;

    ctx = gsap.context(() => {
        const mask = rootEl.querySelector('.officiated-mask');
        const overlay = rootEl.querySelector('.referees-overlay');

        const mm = gsap.matchMedia();

        mm.add('(min-width: 768px)', () => {
            const tl = gsap.timeline({
                scrollTrigger: {
                    trigger: rootEl,
                    start: 'top top',
                    end: '+=130%',
                    pin: true,
                    scrub: MOTION_TOKENS.scrub.smooth,
                    anticipatePin: 1
                }
            });

            if (mask) {
                tl.to(mask, {
                    scale: 12,
                    opacity: 0,
                    ease: 'power2.in'
                }, 0);
            }

            if (overlay) {
                tl.fromTo(overlay,
                    { y: 60, opacity: 0 },
                    { y: 0, opacity: 1, ease: 'power2.out' },
                    0.45
                );
            }
        });

        mm.add('(max-width: 767px)', () => {
            if (overlay) {
                gsap.from(overlay, {
                    y: 30,
                    opacity: 0,
                    duration: MOTION_TOKENS.durations.base,
                    ease: MOTION_TOKENS.easings.outExpo,
                    scrollTrigger: {
                        trigger: rootEl,
                        start: 'top 75%',
                        once: true
                    }
                });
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
