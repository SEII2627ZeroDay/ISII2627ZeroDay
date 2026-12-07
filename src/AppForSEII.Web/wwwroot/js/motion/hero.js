import { initMotionCore, isReducedMotion } from './core.js';
import { MOTION_TOKENS } from './tokens.js';

let ctx = null;
let split = null;
let mm = null;

export function init(rootEl) {
    if (!rootEl || !initMotionCore()) return;
    destroy();

    if (isReducedMotion()) {
        // Ensure final static state
        rootEl.querySelectorAll('[data-countup]').forEach(el => {
            el.textContent = el.dataset.target || '00';
        });
        return;
    }

    const gsap = window.gsap;
    const ScrollTrigger = window.ScrollTrigger;

    ctx = gsap.context(() => {
        // Count-up stats from 0 to real API value
        rootEl.querySelectorAll('[data-countup]').forEach(el => {
            const target = parseInt(el.dataset.target || '0', 10);
            const obj = { val: 0 };
            gsap.to(obj, {
                val: target,
                duration: 1.2,
                ease: MOTION_TOKENS.easings.outExpo,
                scrollTrigger: {
                    trigger: el,
                    start: 'top 95%',
                    once: true
                },
                onUpdate: () => {
                    el.textContent = String(Math.round(obj.val)).padStart(2, '0');
                }
            });
        });

        // SVG pitch stroke preparation
        const paths = rootEl.querySelectorAll('.pitch-svg-shape');
        paths.forEach(p => {
            const len = p.getTotalLength ? p.getTotalLength() : 1200;
            gsap.set(p, { strokeDasharray: len, strokeDashoffset: len });
        });

        // SplitText for "THE PITCH."
        const line2 = rootEl.querySelector('.hero-line-2');
        if (window.SplitText && line2) {
            split = new window.SplitText(line2, { type: 'chars' });
        }

        mm = gsap.matchMedia();
        mm.add('(min-width: 768px)', () => {
            const tl = gsap.timeline({
                scrollTrigger: {
                    trigger: rootEl,
                    start: 'top top',
                    end: '+=140%',
                    pin: true,
                    scrub: MOTION_TOKENS.scrub.smooth,
                    anticipatePin: 1
                }
            });

            tl.to(rootEl.querySelector('.hero-bg'), {
                scale: 1.35,
                yPercent: -6,
                ease: 'none'
            }, 0)
            .to(rootEl.querySelector('.hero-visual'), {
                scale: 1.12,
                x: -35,
                y: -25,
                ease: 'none'
            }, 0)
            .to(rootEl.querySelector('.hero-line-1'), {
                y: -90,
                opacity: 0.15,
                ease: 'none'
            }, 0)
            .to(line2, {
                scale: 1.15,
                y: -25,
                ease: 'none'
            }, 0);

            if (split && split.chars) {
                tl.to(split.chars, {
                    x: (i) => (i - split.chars.length / 2) * 8,
                    ease: 'none'
                }, 0);
            }

            tl.to(paths, {
                strokeDashoffset: 0,
                duration: 0.5,
                ease: 'none'
            }, 0.05)
            .to(rootEl.querySelector('.hero-pitch-lines'), {
                rotateX: 60,
                scale: 1.15,
                yPercent: 18,
                ease: 'none'
            }, 0.35);
        });

        mm.add('(max-width: 767px)', () => {
            gsap.to(paths, {
                strokeDashoffset: 0,
                duration: 1.0,
                ease: MOTION_TOKENS.easings.outExpo
            });
        });
    }, rootEl);
}

export function destroy() {
    if (mm) {
        mm.revert();
        mm = null;
    }
    if (split && split.revert) {
        split.revert();
        split = null;
    }
    if (ctx) {
        ctx.revert();
        ctx = null;
    }
}
