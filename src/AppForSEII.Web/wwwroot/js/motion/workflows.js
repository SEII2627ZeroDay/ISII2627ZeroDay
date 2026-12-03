import { initMotionCore, isReducedMotion } from './core.js';
import { MOTION_TOKENS } from './tokens.js';

let ctx = null;

export function init(rootEl) {
    if (!rootEl || !initMotionCore()) return;
    destroy();

    if (isReducedMotion()) return;

    const gsap = window.gsap;

    ctx = gsap.context(() => {
        const track = rootEl.querySelector('.workflows-track');
        const panels = gsap.utils.toArray('.wf-panel', rootEl);
        const progress = rootEl.querySelector('.wf-progress-fill');

        if (!track || panels.length === 0) return;

        const mm = gsap.matchMedia();

        mm.add('(min-width: 768px)', () => {
            const scrollTween = gsap.to(track, {
                xPercent: -((panels.length - 1) / panels.length) * 100,
                ease: 'none',
                scrollTrigger: {
                    trigger: rootEl,
                    start: 'top top',
                    end: () => `+=${track.scrollWidth - window.innerWidth}`,
                    pin: true,
                    scrub: MOTION_TOKENS.scrub.smooth,
                    anticipatePin: 1,
                    onUpdate: (self) => {
                        if (progress) {
                            gsap.set(progress, { scaleX: 0.333 + self.progress * 0.667 });
                        }
                    }
                }
            });

            panels.forEach((panel) => {
                const num = panel.querySelector('.wf-panel-num');
                const photo = panel.querySelector('.wf-panel-photo');
                const body = panel.querySelector('.wf-panel-body');

                if (photo) {
                    gsap.fromTo(photo,
                        { clipPath: 'polygon(18% 0%, 28% 0%, 10% 100%, 0% 100%)' },
                        {
                            clipPath: 'polygon(0% 0%, 100% 0%, 100% 100%, 0% 100%)',
                            ease: 'none',
                            scrollTrigger: {
                                trigger: panel,
                                containerAnimation: scrollTween,
                                start: 'left 85%',
                                end: 'left 25%',
                                scrub: true
                            }
                        }
                    );
                }

                if (num) {
                    gsap.to(num, {
                        x: -80,
                        ease: 'none',
                        scrollTrigger: {
                            trigger: panel,
                            containerAnimation: scrollTween,
                            start: 'left right',
                            end: 'right left',
                            scrub: true
                        }
                    });
                }

                if (body) {
                    gsap.from(body, {
                        x: 60,
                        opacity: 0.3,
                        ease: 'none',
                        scrollTrigger: {
                            trigger: panel,
                            containerAnimation: scrollTween,
                            start: 'left 80%',
                            end: 'left 35%',
                            scrub: true
                        }
                    });
                }
            });
        });

        mm.add('(max-width: 767px)', () => {
            panels.forEach((panel) => {
                const photo = panel.querySelector('.wf-panel-photo');
                if (photo) {
                    gsap.fromTo(photo,
                        { clipPath: 'inset(0 0 85% 0)' },
                        {
                            clipPath: 'inset(0 0 0% 0)',
                            duration: MOTION_TOKENS.durations.slow,
                            ease: MOTION_TOKENS.easings.outExpo,
                            scrollTrigger: {
                                trigger: panel,
                                start: 'top 80%',
                                once: true
                            }
                        }
                    );
                }
            });
        });
    }, rootEl);
}

export function destroy() {
    if (ctx) {
        ctx.revert();
        ctx = null;
    }
}
