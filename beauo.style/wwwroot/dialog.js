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