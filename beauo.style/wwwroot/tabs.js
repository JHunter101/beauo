export function attach(list, host, owner, dotnet) {
    function onKeyDown(event) {
        if (!["ArrowLeft", "ArrowRight", "Home", "End"].includes(event.key))
            return;

        const tabs = Array.from(list.querySelectorAll('[role="tab"]'));
        const current = event.target.closest('[role="tab"]');
        const index = tabs.indexOf(current);
        const enabled = tabs.filter(tab => !tab.disabled);
        if (index < 0 || enabled.length === 0)
            return;

        let next;
        if (event.key === "Home")
            next = enabled[0];
        else if (event.key === "End")
            next = enabled[enabled.length - 1];
        else {
            const step = event.key === "ArrowRight" ? 1 : -1;
            let nextIndex = index;
            do {
                nextIndex = (nextIndex + step + tabs.length) % tabs.length;
                next = tabs[nextIndex];
            } while (next.disabled);
        }

        event.preventDefault();
        next.focus();
        next.click();
    }

    function synchronizeOrder() {
        const panels = Array.from(host.querySelectorAll("[data-beauo-tab-panel]"))
            .filter(panel => panel.dataset.beauoTabOwner === owner)
            .map(panel => panel.id);
        dotnet.invokeMethodAsync("SynchronizeOrder", panels).catch(error => console.error("Failed to synchronize tab order.", error));
    }

    const observer = new MutationObserver(synchronizeOrder);
    observer.observe(host, { childList: true, subtree: true, attributes: true, attributeFilter: ["hidden", "data-order-version"] });
    observer.observe(list, { childList: true, subtree: true, attributes: true, attributeFilter: ["disabled"] });
    list.addEventListener("keydown", onKeyDown);
    synchronizeOrder();
    return {
        dispose() {
            observer.disconnect();
            list.removeEventListener("keydown", onKeyDown);
        }
    };
}