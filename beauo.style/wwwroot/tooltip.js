const gap = 8;
const margin = 8;

export function calculatePlacement(anchor, popup, viewport) {
    const space = {
        top: anchor.top - margin,
        bottom: viewport.height - anchor.bottom - margin,
        right: viewport.width - anchor.right - margin,
        left: anchor.left - margin
    };
    const sides = ["top", "bottom", "right", "left"];
    const side = sides.find(name => space[name] >= (name === "top" || name === "bottom" ? popup.height : popup.width) + gap)
        ?? sides.reduce((best, name) => space[name] > space[best] ? name : best);
    let left = anchor.left + (anchor.width - popup.width) / 2;
    let top = anchor.top + (anchor.height - popup.height) / 2;
    if (side === "top") top = anchor.top - popup.height - gap;
    if (side === "bottom") top = anchor.bottom + gap;
    if (side === "left") left = anchor.left - popup.width - gap;
    if (side === "right") left = anchor.right + gap;
    return {
        side,
        left: Math.max(margin, Math.min(left, viewport.width - popup.width - margin)),
        top: Math.max(margin, Math.min(top, viewport.height - popup.height - margin))
    };
}

export function attach(root, popup) {
    let hovered = false;
    let focused = false;
    let dismissed = false;

    function position() {
        if (popup.hidden) return;
        const result = calculatePlacement(root.getBoundingClientRect(), popup.getBoundingClientRect(), {
            width: window.innerWidth,
            height: window.innerHeight
        });
        popup.style.left = `${result.left}px`;
        popup.style.top = `${result.top}px`;
        popup.dataset.side = result.side;
    }

    function update() {
        if (!hovered && !focused) dismissed = false;
        popup.hidden = dismissed || (!hovered && !focused);
        position();
    }

    function enter(event) {
        if (event.pointerType === "touch") return;
        hovered = true;
        update();
    }
    function leave(event) {
        if (event.pointerType === "touch") return;
        hovered = false;
        update();
    }
    function focusIn() { focused = true; update(); }
    function focusOut(event) {
        if (root.contains(event.relatedTarget)) return;
        focused = false;
        update();
    }
    function keyDown(event) {
        if (event.key === "Escape" && !popup.hidden) {
            dismissed = true;
            update();
        }
    }

    root.addEventListener("pointerenter", enter);
    root.addEventListener("pointerleave", leave);
    root.addEventListener("focusin", focusIn);
    root.addEventListener("focusout", focusOut);
    document.addEventListener("keydown", keyDown);
    window.addEventListener("resize", position);
    window.addEventListener("scroll", position, true);
    const observer = typeof ResizeObserver === "undefined" ? null : new ResizeObserver(position);
    observer?.observe(root);
    observer?.observe(popup);

    return {
        dispose() {
            observer?.disconnect();
            root.removeEventListener("pointerenter", enter);
            root.removeEventListener("pointerleave", leave);
            root.removeEventListener("focusin", focusIn);
            root.removeEventListener("focusout", focusOut);
            document.removeEventListener("keydown", keyDown);
            window.removeEventListener("resize", position);
            window.removeEventListener("scroll", position, true);
        }
    };
}