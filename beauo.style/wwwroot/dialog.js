export function setOpen(element, open) {
    if (!element)
        return;
    if (open) {
        if (!element.matches(':modal')) {
            if (element.open)
                element.close();
            element.showModal();
        }
    }
    else if (element.open) {
        element.close();
    }
}

export function enableBackdropDismiss(element) {
    if (!element)
        return;
    element.addEventListener("click", event => {
        if (event.target !== element || !element.open)
            return;

        const bounds = element.getBoundingClientRect();
        if (event.clientX < bounds.left || event.clientX > bounds.right ||
            event.clientY < bounds.top || event.clientY > bounds.bottom)
            element.close();
    });
}
