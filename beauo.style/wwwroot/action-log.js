export function attach(element) {
    let following = true;
    let anchors = [];
    let content = null;
    const observer = new ResizeObserver(() => update());

    function observeContent() {
        const current = element.firstElementChild;
        if (content === current)
            return;
        if (content)
            observer.unobserve(content);
        content = current;
        if (content)
            observer.observe(content);
    }

    function rememberPosition() {
        following = element.scrollHeight - element.clientHeight - element.scrollTop <= 2;
        if (following) {
            anchors = [];
            return;
        }
        const rows = element.querySelectorAll("[data-action-entry]");
        let low = 0;
        let high = rows.length;
        while (low < high) {
            const middle = (low + high) >>> 1;
            if (rows[middle].offsetTop + rows[middle].offsetHeight <= element.scrollTop)
                low = middle + 1;
            else
                high = middle;
        }
        anchors = [];
        for (let i = low; i < rows.length; i++) {
            const row = rows[i];
            const top = row.offsetTop;
            if (top >= element.scrollTop + element.clientHeight)
                break;
            anchors.push({ row, offset: top - element.scrollTop });
        }
    }

    function update() {
        observeContent();
        if (following)
            element.scrollTop = Math.max(0, element.scrollHeight - element.clientHeight);
        else {
            const anchor = anchors.find(item => item.row.isConnected);
            if (anchor)
                element.scrollTop = anchor.row.offsetTop - anchor.offset;
        }
        rememberPosition();
    }

    element.addEventListener("scroll", rememberPosition);
    observer.observe(element);
    observeContent();
    element.scrollTop = Math.max(0, element.scrollHeight - element.clientHeight);

    return {
        update,
        dispose() {
            element.removeEventListener("scroll", rememberPosition);
            observer.disconnect();
        }
    };
}