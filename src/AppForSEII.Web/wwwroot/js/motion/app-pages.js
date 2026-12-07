import { initMotionCore, isReducedMotion } from './core.js';
import { MOTION_TOKENS } from './tokens.js';

let pageCtx = null;
let lastFlipState = null;

export function initPageMotion(rootEl) {
    if (!rootEl || !initMotionCore()) return;
    destroyPageMotion();

    if (isReducedMotion()) return;

    const gsap = window.gsap;
    pageCtx = gsap.context(() => {
        const headerBg = rootEl.querySelector('.page-hero-bg');
        const headerTitle = rootEl.querySelector('.page-hero-title');
        if (headerBg && headerTitle) {
            gsap.to(headerBg, {
                yPercent: 25,
                scale: 1.12,
                ease: 'none',
                scrollTrigger: {
                    trigger: rootEl.querySelector('.page-hero'),
                    start: 'top top',
                    end: 'bottom top',
                    scrub: MOTION_TOKENS.scrub.tight
                }
            });
            gsap.to(headerTitle, {
                scale: 0.88,
                y: 20,
                ease: 'none',
                scrollTrigger: {
                    trigger: rootEl.querySelector('.page-hero'),
                    start: 'top top',
                    end: 'bottom top',
                    scrub: MOTION_TOKENS.scrub.tight
                }
            });
        }
    }, rootEl);
}

export function captureFlip(containerEl, itemSelector = '.flip-item') {
    if (isReducedMotion() || !window.Flip || !containerEl) {
        lastFlipState = null;
        return;
    }
    const items = containerEl.querySelectorAll(itemSelector);
    if (items.length > 0) {
        lastFlipState = window.Flip.getState(items);
    }
}

export function playFlip() {
    if (isReducedMotion() || !window.Flip || !lastFlipState) return;
    const state = lastFlipState;
    lastFlipState = null;
    window.Flip.from(state, {
        duration: MOTION_TOKENS.durations.base,
        ease: MOTION_TOKENS.easings.outExpo,
        stagger: 0.03,
        absolute: false,
        onEnter: elements => window.gsap.fromTo(elements, { opacity: 0, scale: 0.85 }, { opacity: 1, scale: 1, duration: 0.3 }),
        onLeave: elements => window.gsap.to(elements, { opacity: 0, scale: 0.85, duration: 0.25 })
    });
}

export function pulseSelect(el) {
    if (isReducedMotion() || !window.gsap || !el) return;
    window.gsap.fromTo(el,
        { scale: 0.96, z: 40 },
        { scale: 1, z: 0, duration: MOTION_TOKENS.durations.fast, ease: MOTION_TOKENS.easings.outExpo }
    );
}

export function destroyPageMotion() {
    lastFlipState = null;
    if (pageCtx) {
        pageCtx.revert();
        pageCtx = null;
    }
}
