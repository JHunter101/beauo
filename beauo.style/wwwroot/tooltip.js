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

const openTooltips = [];

export function attach(root, popup, pin = null, handle = null) {
    let hovered = false;
    let focused = false;
    let dismissed = false;
    let pinned = false;
    let moved = false;
    let drag = null;
    let trigger = null;
    let restoringFocus = false;
    const entry = { root, popup, pinned: false, update, position };

    function position() {
        if (popup.hidden) return;
        const rect = popup.getBoundingClientRect();
        const result = moved
            ? { left: Math.max(margin, Math.min(parseFloat(popup.style.left), window.innerWidth - rect.width - margin)), top: Math.max(margin, Math.min(parseFloat(popup.style.top), window.innerHeight - rect.height - margin)) }
            : calculatePlacement(root.getBoundingClientRect(), rect, { width: window.innerWidth, height: window.innerHeight });
        popup.style.left = `${result.left}px`;
        popup.style.top = `${result.top}px`;
        if (result.side) popup.dataset.side = result.side;
        for (const child of openTooltips) {
            if (child !== entry && popup.contains?.(child.root)) child.position();
        }
    }

    function update() {
        const nestedPinned = openTooltips.some(item => item !== entry && item.pinned && root.contains(item.popup));
        if (!hovered && !focused && !pinned && !nestedPinned) dismissed = false;
        const wasHidden = popup.hidden;
        popup.hidden = dismissed || (!hovered && !focused && !pinned && !nestedPinned);
        const index = openTooltips.indexOf(entry);
        if (popup.hidden && index !== -1) openTooltips.splice(index, 1);
        if (!popup.hidden && wasHidden) openTooltips.push(entry);
        position();
    }

    function setPinned(value) {
        if (value && !pinned) {
            const wasHidden = popup.hidden;
            popup.hidden = false;
            popup.style.width = `${popup.getBoundingClientRect().width}px`;
            popup.hidden = wasHidden;
        }
        if (!value && pinned) {
            popup.style.width = "";
            popup.style.height = "";
        }
        pinned = value;
        entry.pinned = value;
        popup.dataset.pinned = String(value);
        pin?.setAttribute("aria-label", value ? "Close tooltip" : "Pin tooltip");
        pin?.setAttribute("title", value ? "Close tooltip" : "Pin tooltip");
        if (!value) moved = false;
        const ancestors = openTooltips.filter(item => item !== entry && item.popup.contains?.(root));
        update();
        ancestors.forEach(item => item.update());
    }
    function enter(event) {
        if (event.pointerType === "touch") return;
        dismissed = false;
        hovered = true;
        update();
    }
    function leave(event) {
        if (event.pointerType === "touch") return;
        hovered = false;
        update();
    }
    function focusIn(event) {
        if (event.target && !popup.contains?.(event.target)) trigger = event.target;
        else if (!trigger && root.querySelectorAll) {
            trigger = [...root.querySelectorAll('button, a[href], input, select, textarea, [tabindex]:not([tabindex="-1"])')]
                .find(element => !popup.contains(element) && !element.disabled) ?? null;
        }
        focused = true;
        if (!restoringFocus) update();
    }
    function focusOut(event) {
        if (root.contains(event.relatedTarget)) return;
        focused = false;
        if (!restoringFocus) update();
    }
    function close() {
        const restoreFocus = popup.contains?.(document.activeElement);
        dismissed = true;
        restoringFocus = true;
        try {
            setPinned(false);
            if (restoreFocus && trigger?.isConnected) trigger.focus();
        }
        finally { restoringFocus = false; }
    }
    function keyDown(event) {
        if (event.key === "Escape" && !popup.hidden && openTooltips.at(-1) === entry) {
            close();
            event.stopImmediatePropagation?.();
        }
    }
    function togglePin() {
        if (pinned) close();
        else { dismissed = false; setPinned(true); }
    }
    function touchOpen(event) {
        if (pin && event.pointerType === "touch" && !popup.contains(event.target)) {
            dismissed = false;
            setPinned(true);
        }
    }
    function moveBy(dx, dy) {
        if (!pinned) return;
        moved = true;
        popup.style.left = `${parseFloat(popup.style.left) + dx}px`;
        popup.style.top = `${parseFloat(popup.style.top) + dy}px`;
        position();
    }
    function moveKey(event) {
        const directions = { ArrowLeft: [-10, 0], ArrowRight: [10, 0], ArrowUp: [0, -10], ArrowDown: [0, 10] };
        if (!pinned || !directions[event.key] || pin?.contains?.(event.target)) return;
        event.preventDefault();
        moveBy(...directions[event.key]);
    }
    function dragStart(event) {
        if (!pinned || event.button !== 0 || pin?.contains?.(event.target)) return;
        drag = { x: event.clientX, y: event.clientY, id: event.pointerId };
        handle.setPointerCapture(event.pointerId);
        event.preventDefault();
    }
    function dragMove(event) {
        if (!drag || event.pointerId !== drag.id) return;
        moveBy(event.clientX - drag.x, event.clientY - drag.y);
        drag.x = event.clientX;
        drag.y = event.clientY;
    }
    function dragEnd(event) {
        if (drag && event.pointerId === drag.id) drag = null;
    }

    root.addEventListener("pointerenter", enter);
    root.addEventListener("pointerleave", leave);
    root.addEventListener("pointerdown", touchOpen);
    root.addEventListener("focusin", focusIn);
    root.addEventListener("focusout", focusOut);

    function bindControls(add) {
        const method = add ? "addEventListener" : "removeEventListener";
        pin?.[method]("click", togglePin);
        handle?.[method]("keydown", moveKey);
        handle?.[method]("pointerdown", dragStart);
        handle?.[method]("pointermove", dragMove);
        handle?.[method]("pointerup", dragEnd);
        handle?.[method]("pointercancel", dragEnd);
    }
    bindControls(true);
    document.addEventListener("keydown", keyDown);
    window.addEventListener("resize", position);
    window.addEventListener("scroll", position, true);
    const observer = typeof ResizeObserver === "undefined" ? null : new ResizeObserver(position);
    observer?.observe(root);
    observer?.observe(popup);

    return {
        setControls(nextPin, nextHandle) {
            if (pin === nextPin && handle === nextHandle) return;
            bindControls(false);
            if (pinned) setPinned(false);
            pin = nextPin;
            handle = nextHandle;
            drag = null;
            bindControls(true);
        },
        dispose() {
            observer?.disconnect();
            const ancestors = openTooltips.filter(item => item !== entry && item.popup.contains?.(root));
            const index = openTooltips.indexOf(entry);
            if (index !== -1) openTooltips.splice(index, 1);
            ancestors.forEach(item => item.update());
            root.removeEventListener("pointerenter", enter);
            root.removeEventListener("pointerleave", leave);
            root.removeEventListener("pointerdown", touchOpen);
            root.removeEventListener("focusin", focusIn);
            root.removeEventListener("focusout", focusOut);
            bindControls(false);
            document.removeEventListener("keydown", keyDown);
            window.removeEventListener("resize", position);
            window.removeEventListener("scroll", position, true);
        }
    };
}