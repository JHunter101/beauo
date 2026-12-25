export function attach(host, owner, dotnet) {
    function synchronizeOrder() {
        const ids = Array.from(host.querySelectorAll("[data-beauo-panel]"))
            .filter(item => item.dataset.beauoPanelOwner === owner)
            .map(item => item.dataset.beauoPanel);
        dotnet.invokeMethodAsync("SynchronizeOrder", ids)
            .catch(error => console.error("Failed to synchronize panel order.", error));
    }

    const observer = new MutationObserver(synchronizeOrder);
    observer.observe(host, { childList: true, subtree: true, attributes: true, attributeFilter: ["data-order-version"] });
    synchronizeOrder();
    return { dispose() { observer.disconnect(); } };
}