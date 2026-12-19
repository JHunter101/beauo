export function attach(element, dotnet, duration) {
    const progress = element.querySelector("[data-toast-progress]");
    let remaining = duration;
    let started = 0;
    let timer = null;
    let frame = null;
    let hovered = false;
    let focused = false;
    let pointer = null;
    let disposed = false;
    const reducedMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;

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
    };

    const resume = () => {
        if (disposed || duration == null || hovered || focused || timer !== null) return;
        started = performance.now();
        timer = setTimeout(() => {
            timer = null;
            cancelAnimationFrame(frame);
            dotnet.invokeMethodAsync("Dismiss");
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
    const down = event => {
        if (event.pointerType === "mouse" || event.target.closest("button")) return;
        pointer = { id: event.pointerId, x: event.clientX, y: event.clientY };
        element.setPointerCapture(event.pointerId);
    };
    const up = event => {
        if (!pointer || pointer.id !== event.pointerId) return;
        const dx = event.clientX - pointer.x;
        const dy = event.clientY - pointer.y;
        pointer = null;
        if (Math.abs(dx) >= 80 && Math.abs(dx) > Math.abs(dy) * 1.5)
            dotnet.invokeMethodAsync("Dismiss");
    };
    const cancel = () => { pointer = null; };

    element.addEventListener("mouseenter", enter);
    element.addEventListener("mouseleave", leave);
    element.addEventListener("focusin", focusIn);
    element.addEventListener("focusout", focusOut);
    element.addEventListener("pointerdown", down);
    element.addEventListener("pointerup", up);
    element.addEventListener("pointercancel", cancel);
    element.addEventListener("lostpointercapture", cancel);
    resume();

    return {
        dispose() {
            disposed = true;
            if (timer !== null) clearTimeout(timer);
            if (frame !== null) cancelAnimationFrame(frame);
            element.removeEventListener("mouseenter", enter);
            element.removeEventListener("mouseleave", leave);
            element.removeEventListener("focusin", focusIn);
            element.removeEventListener("focusout", focusOut);
            element.removeEventListener("pointerdown", down);
            element.removeEventListener("pointerup", up);
            element.removeEventListener("pointercancel", cancel);
            element.removeEventListener("lostpointercapture", cancel);
        }
    };
}