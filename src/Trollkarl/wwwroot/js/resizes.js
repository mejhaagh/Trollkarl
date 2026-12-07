export function observe(element, listener) {
    const observer = new ResizeObserver(() => listener.invokeMethodAsync("OnResize"));
    observer.observe(element);
    return {
        disconnect() {
            observer.disconnect();
            listener.dispose();
        }
    };
}
