export function measure(origin, anchorIds) {
    const bounds = origin.getBoundingClientRect();
    const anchors = {};
    for (const id of anchorIds) {
        const anchor = document.getElementById(id);
        if (anchor !== null)
            anchors[id] = centre(anchor, bounds);
    }
    return { width: bounds.width, anchors };
}

function centre(anchor, origin) {
    const bounds = anchor.getBoundingClientRect();
    return {
        x: bounds.left + bounds.width / 2 - origin.left,
        y: bounds.top + bounds.height / 2 - origin.top
    };
}
