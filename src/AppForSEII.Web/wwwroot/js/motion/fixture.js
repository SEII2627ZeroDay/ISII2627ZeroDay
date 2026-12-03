import { initMotionCore, isReducedMotion } from './core.js';
import { MOTION_TOKENS } from './tokens.js';

let ctx = null;

export function init(rootEl) {
    if (!rootEl || !initMotionCore()) return;
    destroy();

    if (isReducedMotion()) return;

    const gsap = window.gsap;

    ctx = gsap.context(() => {
        const flaps = gsap.utils.toArray('[data-flap]', rootEl);
        const teamA = rootEl.querySelector('.fixture-team-a');
        const teamB = rootEl.querySelector('.fixture-team-b');
        const vs = rootEl.querySelector('.fixture-vs');

        const tl = gsap.timeline({
            scrollTrigger: {
                trigger: rootEl,
                start: 'top 75%',
                end: 'center center',
                scrub: MOTION_TOKENS.scrub.tight
            }
        });

        if (flaps.length > 0) {
            tl.from(flaps, {
                rotateX: -90,
                opacity: 0,
                stagger: 0.08,
                transformOrigin: 'center center',
                ease: 'none'
            }, 0);
        }

        if (teamA) {
            tl.from(teamA, { x: -120, opacity: 0, ease: 'none' }, 0);
        }
        if (teamB) {
            tl.from(teamB, { x: 120, opacity: 0, ease: 'none' }, 0);
        }
        if (vs) {
            tl.from(vs, { scale: 0.6, z: -150, opacity: 0, ease: 'none' }, 0.1);
        }
    }, rootEl);
}

export function destroy() {
    if (ctx) {
        ctx.revert();
        ctx = null;
    }
}
