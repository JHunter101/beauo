export function attach(group, dotnet) {
    let activePointerId = null;
    let previousCoordinate = 0;
    let activeHandleIndex = -1;
    let dimension = 0;

    function coordinateFor(event) {
        return group.classList.contains("horizontal") ? event.clientX : event.clientY;
    }

    function onPointerDown(event) {
        const handle = event.target.closest("[data-resizable-handle]");
        if (!handle || handle.closest("[data-resizable-group]") !== group ||
            (event.button !== 0 && event.pointerType !== "touch"))
            return;

        const bounds = group.getBoundingClientRect();
        const horizontal = group.classList.contains("horizontal");
        const handleSpace = Array.from(group.querySelectorAll("[data-resizable-handle]"))
            .filter(item => item.closest("[data-resizable-group]") === group)
            .reduce((total, item) => total + (horizontal ? item.offsetWidth : item.offsetHeight), 0);
        dimension = (horizontal ? bounds.width : bounds.height) - handleSpace;
        if (dimension <= 0)
            return;

        event.preventDefault();
        activePointerId = event.pointerId;
        activeHandleIndex = Number(handle.dataset.resizableHandleIndex);
        previousCoordinate = coordinateFor(event);
        handle.setPointerCapture(event.pointerId);
    }

    function onPointerMove(event) {
        if (event.pointerId !== activePointerId)
            return;

        const coordinate = coordinateFor(event);
        const deltaPercent = ((coordinate - previousCoordinate) / dimension) * 100;
        previousCoordinate = coordinate;
        dotnet.invokeMethodAsync("ResizeFromPointer", activeHandleIndex, deltaPercent)
            .catch(error => console.error("Failed to resize the panel group.", error));
    }

    function stopPointer(event) {
        if (event.pointerId !== activePointerId)
            return;

        activePointerId = null;
        activeHandleIndex = -1;
    }

    group.addEventListener("pointerdown", onPointerDown);
    group.addEventListener("pointermove", onPointerMove);
    group.addEventListener("pointerup", stopPointer);
    group.addEventListener("pointercancel", stopPointer);

    return {
        dispose() {
            group.removeEventListener("pointerdown", onPointerDown);
            group.removeEventListener("pointermove", onPointerMove);
            group.removeEventListener("pointerup", stopPointer);
            group.removeEventListener("pointercancel", stopPointer);
        }
    };
}