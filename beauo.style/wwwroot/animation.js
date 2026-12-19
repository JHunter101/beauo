const observations = new Map();

function matchesName(actual, expected) {
    return actual === expected || actual.startsWith(`${expected}-b-`);
}

export function waitForAnimation(element, name, id) {
    if (observations.has(id))
        throw new Error("An animation is already being observed for this wrapper.");

    return new Promise((resolve, reject) => {
        const cleanup = () => {
            element.removeEventListener("animationend", ended);
            element.removeEventListener("animationcancel", cancelled);
            observations.delete(id);
        };
        const finish = result => { cleanup(); resolve(result); };
        const isOwnAnimation = event => event.target === element && !event.pseudoElement && matchesName(event.animationName, name);
        const ended = event => { if (isOwnAnimation(event)) finish("completed"); };
        const cancelled = event => { if (isOwnAnimation(event)) finish("cancelled"); };

        observations.set(id, finish);
        element.addEventListener("animationend", ended);
        element.addEventListener("animationcancel", cancelled);

        try {
            const animation = element.getAnimations().find(item =>
                typeof item.animationName === "string" && matchesName(item.animationName, name) &&
                item.effect?.target === element && !item.effect.pseudoElement);
            if (!animation || animation.playState === "finished")
                finish("completed");
        } catch (error) {
            cleanup();
            reject(error);
        }
    });
}

export function cancelAnimation(id) {
    observations.get(id)?.("disposed");
}