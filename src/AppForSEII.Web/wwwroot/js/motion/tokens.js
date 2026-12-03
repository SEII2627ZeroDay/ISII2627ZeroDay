export const MOTION_TOKENS = {
    easings: {
        outExpo: 'expo.out',
        inOut: 'power2.inOut'
    },
    durations: {
        fast: 0.18,
        base: 0.4,
        slow: 0.8
    },
    scrub: {
        tight: 0.6,
        smooth: 0.9
    },
    depth: {
        back: -180,
        mid: 0,
        front: 80
    },
    perspective: 1200,
    breakpoints: {
        desktop: '(min-width: 1024px)',
        tablet: '(min-width: 768px) and (max-width: 1023px)',
        mobile: '(max-width: 767px)',
        reducedMotion: '(prefers-reduced-motion: reduce)'
    }
};
