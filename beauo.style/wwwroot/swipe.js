export function attachSwipe(element, onSwipe, options = {}) {
    const { axis = "horizontal", threshold = 80, dominance = 1.5,
        ignoreSelector = "button, a, input, select, textarea, [contenteditable]:not([contenteditable='false'])",
        onStart, onMove, onEnd } = options;
    if (axis !== "horizontal" && axis !== "vertical")
        throw new RangeError("Swipe axis must be horizontal or vertical.");
    if (!Number.isFinite(threshold) || threshold <= 0 || !Number.isFinite(dominance) || dominance <= 0)
        throw new RangeError("Swipe threshold and dominance must be positive finite numbers.");
    if (typeof onSwipe !== "function")
        throw new TypeError("A swipe callback is required.");

    let pointer = null;
    const position = event => ({ x: event.clientX - pointer.x, y: event.clientY - pointer.y });
    const down = event => {
        if (pointer || event.pointerType === "mouse" || event.isPrimary === false ||
            (ignoreSelector && event.target.closest(ignoreSelector))) return;
        pointer = { id: event.pointerId, x: event.clientX, y: event.clientY };
        element.setPointerCapture(event.pointerId);
        onStart?.();
    };
    const move = event => {
        if (pointer?.id !== event.pointerId) return;
        onMove?.(position(event));
    };
    const up = event => {
        if (pointer?.id !== event.pointerId) return;
        const offset = position(event);
        pointer = null;
        const primary = axis === "horizontal" ? offset.x : offset.y;
        const secondary = axis === "horizontal" ? offset.y : offset.x;
        const completed = Math.abs(primary) >= threshold && Math.abs(primary) > Math.abs(secondary) * dominance;
        const direction = completed ? (axis === "horizontal" ? (primary < 0 ? "left" : "right") : (primary < 0 ? "up" : "down")) : null;
        onEnd?.({ ...offset, direction, completed });
        if (completed) onSwipe(direction);
    };
    const cancel = event => {
        if (pointer?.id !== event.pointerId) return;
        pointer = null;
        onEnd?.({ x: 0, y: 0, direction: null, completed: false });
    };

    element.addEventListener("pointerdown", down);
    element.addEventListener("pointermove", move);
    element.addEventListener("pointerup", up);
    element.addEventListener("pointercancel", cancel);
    element.addEventListener("lostpointercapture", cancel);
    return {
        dispose() {
            pointer = null;
            element.removeEventListener("pointerdown", down);
            element.removeEventListener("pointermove", move);
            element.removeEventListener("pointerup", up);
            element.removeEventListener("pointercancel", cancel);
            element.removeEventListener("lostpointercapture", cancel);
        }
    };
}
