export function observe(element, listener) {
    const observer = new ResizeObserver(() => listener.invokeMethodAsync("Notify"));
    observer.observe(element);
    return {
        disconnect() {
            observer.disconnect();
            listener.dispose();
        }
    };
}
