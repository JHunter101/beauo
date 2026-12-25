import { attachSwipe } from "./swipe.js";

export function attach(element, dotnet, duration) {
    const progress = element.querySelector("[data-toast-progress]");
    let remaining = duration;
    let started = 0;
    let timer = null;
    let frame = null;
    let hovered = element.matches(":hover");
    let focused = element.matches(":focus-within");
    let swiping = false;
    let dismissed = false;
    let disposed = false;
    const reducedMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;

    const dismiss = () => {
        if (dismissed || disposed) return;
        dismissed = true;
        dotnet.invokeMethodAsync("Dismiss");
    };
    const closeButton = element.querySelector(".alert-close");
    if (closeButton) closeButton.addEventListener("click", dismiss);

    const renderProgress = () => {
        if (disposed || timer === null) return;
        const left = Math.max(0, remaining - (performance.now() - started));
        progress.style.transform = `scaleX(${left / duration})`;
        if (!reducedMotion && duration > 500 && left < 200)
            element.style.opacity = String(left / 200);
        frame = requestAnimationFrame(renderProgress);
    };

    const pause = () => {
        if (timer === null) return;
        remaining = Math.max(0, remaining - (performance.now() - started));
        clearTimeout(timer);
        cancelAnimationFrame(frame);
        timer = null;
        progress.style.transform = `scaleX(${remaining / duration})`;
        element.style.opacity = "";
    };

    const resume = () => {
        if (disposed || dismissed || duration == null || hovered || focused || swiping || timer !== null) return;
        started = performance.now();
        timer = setTimeout(() => {
            timer = null;
            cancelAnimationFrame(frame);
            dismiss();
        }, remaining);
        frame = requestAnimationFrame(renderProgress);
    };

    const enter = () => { hovered = true; pause(); };
    const leave = () => { hovered = false; resume(); };
    const focusIn = () => { focused = true; pause(); };
    const focusOut = event => {
        if (element.contains(event.relatedTarget)) return;
        focused = false;
        resume();
    };
    const swipe = attachSwipe(element, dismiss, {
        onStart: () => {
            if (dismissed) return;
            swiping = true;
            pause();
            element.style.animation = "none";
            element.style.transition = "none";
        },
        onMove: ({ x }) => {
            if (dismissed) return;
            const rotation = Math.max(-12, Math.min(12, x / 20));
            element.style.transform = `translateX(${x}px)${reducedMotion ? "" : ` rotate(${rotation}deg)`}`;
        },
        onEnd: ({ completed }) => {
            if (dismissed) return;
            swiping = completed;
            element.style.transition = "";
            if (!completed) {
                element.style.transform = "";
                resume();
            }
        }
    });

    element.addEventListener("mouseenter", enter);
    element.addEventListener("mouseleave", leave);
    element.addEventListener("focusin", focusIn);
    element.addEventListener("focusout", focusOut);
    resume();

    return {
        dispose() {
            disposed = true;
            if (timer !== null) clearTimeout(timer);
            if (frame !== null) cancelAnimationFrame(frame);
            swipe.dispose();
            if (closeButton) closeButton.removeEventListener("click", dismiss);
            element.removeEventListener("mouseenter", enter);
            element.removeEventListener("mouseleave", leave);
            element.removeEventListener("focusin", focusIn);
            element.removeEventListener("focusout", focusOut);
        }
    };
}