let lenisInstance = null;
let tickerFn = null;
let initialized = false;

export function isReducedMotion() {
    return window.matchMedia('(prefers-reduced-motion: reduce)').matches;
}

export function initMotionCore() {
    if (!window.gsap || !window.ScrollTrigger) {
        console.warn('GSAP or ScrollTrigger not loaded.');
        return false;
    }

    const plugins = [window.ScrollTrigger];
    if (window.SplitText) plugins.push(window.SplitText);
    if (window.Flip) plugins.push(window.Flip);
    window.gsap.registerPlugin(...plugins);

    if (initialized) return true;
    initialized = true;

    const isTouch = 'ontouchstart' in window || navigator.maxTouchPoints > 0;

    if (!isReducedMotion() && !isTouch && window.Lenis && !lenisInstance) {
        lenisInstance = new window.Lenis({
            lerp: 0.1,
            smoothWheel: true
        });
        lenisInstance.on('scroll', window.ScrollTrigger.update);
        tickerFn = (time) => lenisInstance.raf(time * 1000);
        window.gsap.ticker.add(tickerFn);
        window.gsap.ticker.lagSmoothing(0);
    }

    if (window.Blazor && !window.__appForSeiiEnhancedBound) {
        window.__appForSeiiEnhancedBound = true;
        window.Blazor.addEventListener('enhancedload', () => {
            if (window.ScrollTrigger) {
                window.ScrollTrigger.refresh();
            }
        });
    }

    return true;
}

export function refreshScrollTriggers() {
    if (window.ScrollTrigger) {
        window.ScrollTrigger.refresh();
    }
}

export function getLenis() {
    return lenisInstance;
}

export function getScrollTriggerCount() {
    return window.ScrollTrigger ? window.ScrollTrigger.getAll().length : 0;
}

// Expose debug helper for verification
window.__motionDebug = {
    getScrollTriggerCount
};
