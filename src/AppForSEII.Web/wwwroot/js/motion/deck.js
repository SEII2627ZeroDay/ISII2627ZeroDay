import { initMotionCore, isReducedMotion } from './core.js';
import { MOTION_TOKENS } from './tokens.js';

let ctx = null;
let mm = null;
let cleanupTilt = [];

export function init(rootEl) {
    if (!rootEl || !initMotionCore()) return;
    destroy();

    if (isReducedMotion()) return;

    const gsap = window.gsap;
    const cards = gsap.utils.toArray('.deck-card', rootEl);
    if (cards.length === 0) return;

    ctx = gsap.context(() => {
        mm = gsap.matchMedia();

        mm.add('(min-width: 768px)', () => {
            gsap.fromTo(cards,
                {
                    y: 80,
                    rotateX: 16,
                    scale: 0.92,
                    opacity: 0
                },
                {
                    y: 0,
                    rotateX: 0,
                    scale: 1,
                    opacity: 1,
                    stagger: 0.09,
                    duration: 0.7,
                    ease: MOTION_TOKENS.easings.outExpo,
                    scrollTrigger: {
                        trigger: rootEl.querySelector('.deck-stage'),
                        start: 'top 82%',
                        end: 'top 30%',
                        scrub: 0.7
                    }
                }
            );
        });

        mm.add('(max-width: 767px)', () => {
            cards.forEach((card) => {
                gsap.from(card, {
                    y: 36,
                    opacity: 0,
                    duration: MOTION_TOKENS.durations.base,
                    ease: MOTION_TOKENS.easings.outExpo,
                    scrollTrigger: {
                        trigger: card,
                        start: 'top 88%',
                        once: true
                    }
                });
            });
        });
    }, rootEl);

    // Smooth CSS-var / inner 3D tilt on desktop hover without fighting ScrollTrigger
    const isTouch = 'ontouchstart' in window || navigator.maxTouchPoints > 0;
    if (!isTouch) {
        cards.forEach(card => {
            const inner = card.querySelector('.deck-card-inner') || card;
            const onMove = (e) => {
                const rect = card.getBoundingClientRect();
                const nx = (e.clientX - rect.left) / rect.width - 0.5;
                const ny = (e.clientY - rect.top) / rect.height - 0.5;
                gsap.to(inner, {
                    rotateY: nx * 14,
                    rotateX: -ny * 14,
                    duration: 0.25,
                    ease: 'power2.out',
                    overwrite: 'auto'
                });
            };
            const onLeave = () => {
                gsap.to(inner, {
                    rotateY: 0,
                    rotateX: 0,
                    duration: 0.45,
                    ease: MOTION_TOKENS.easings.outExpo,
                    overwrite: 'auto'
                });
            };
            card.addEventListener('mousemove', onMove);
            card.addEventListener('mouseleave', onLeave);
            cleanupTilt.push(() => {
                card.removeEventListener('mousemove', onMove);
                card.removeEventListener('mouseleave', onLeave);
            });
        });
    }
}

export function destroy() {
    cleanupTilt.forEach(fn => fn());
    cleanupTilt = [];
    if (mm) {
        mm.revert();
        mm = null;
    }
    if (ctx) {
        ctx.revert();
        ctx = null;
    }
}
