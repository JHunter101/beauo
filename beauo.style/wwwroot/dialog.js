export function setOpen(element, open, restartTransition = false) {
    if (!element)
        return;
    if (open) {
        if (!element.matches(':modal')) {
            if (element.open)
                element.close();
            if (restartTransition) {
                const transitions = element.getAnimations().filter(animation => animation instanceof CSSTransition);
                if (transitions.length) {
                    transitions.forEach(transition => transition.cancel());
                    // Commit the closed state before applying the opening starting style.
                    element.getBoundingClientRect();
                }
            }
            element.showModal();
        }
    }
    else if (element.open) {
        element.close();
    }
}

export async function waitForClose(element) {
    const transitions = element.getAnimations().filter(animation => animation instanceof CSSTransition);
    await Promise.allSettled(transitions.map(transition => transition.finished));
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
