export function observe(lane, listener) {
    const observer = new ResizeObserver(() => listener.invokeMethodAsync("OnResize"));
    observer.observe(lane);
    return {
        disconnect() {
            observer.disconnect();
            listener.dispose();
        }
    };
}

export function measure(lane, anchorIds) {
    const origin = lane.getBoundingClientRect();
    const anchors = {};
    for (const id of anchorIds) {
        const anchor = document.getElementById(id);
        if (anchor !== null)
            anchors[id] = centre(anchor, origin);
    }
    return { width: origin.width, anchors };
}

function centre(anchor, origin) {
    const bounds = anchor.getBoundingClientRect();
    return {
        x: bounds.left + bounds.width / 2 - origin.left,
        y: bounds.top + bounds.height / 2 - origin.top
    };
}
