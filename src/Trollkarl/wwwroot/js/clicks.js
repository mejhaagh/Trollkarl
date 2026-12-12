export function observeOutside(selector, listener) {
    const onClick = event => {
        if (event.target.closest(selector) === null)
            listener.invokeMethodAsync("Notify");
    };
    document.addEventListener("click", onClick);
    return {
        disconnect() {
            document.removeEventListener("click", onClick);
            listener.dispose();
        }
    };
}
