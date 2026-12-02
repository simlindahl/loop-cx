const owners = new Map();

// Android WebView TextZoom affects computed text size but not CSS container-query em units.
// Compare the same 21-em threshold using the actual rendered font and available width.
export function observe(element, token) {
    if (!element?.isConnected || !token) return;
    const existing = owners.get(token);
    if (existing) {
        existing.refresh();
        return;
    }

    let active = true;
    const refresh = () => {
        if (!active || !element.isConnected || document.hidden) return;
        const width = element.getBoundingClientRect().width;
        const font = Number.parseFloat(getComputedStyle(element).fontSize);
        if (!(width > 0 && font > 0 && Number.isFinite(font))) return;
        element.dataset.splitLayout = width <= 21 * font ? 'cards' : 'table';
        element.dataset.measurementLayout = width <= 12 * font ? 'stack' : 'grid';
    };
    const observer = new ResizeObserver(refresh);
    observer.observe(element);
    document.addEventListener('visibilitychange', refresh);
    element.addEventListener('keydown', selectZoneTab);
    owners.set(token, { element, refresh, observer, stop: () => { active = false; } });
    refresh();
}

export function dispose(token) {
    const owner = owners.get(token);
    if (!owner) return;
    owner.stop();
    owner.observer.disconnect();
    document.removeEventListener('visibilitychange', owner.refresh);
    owner.element.removeEventListener('keydown', selectZoneTab);
    owners.delete(token);
    delete owner.element.dataset.splitLayout;
    delete owner.element.dataset.measurementLayout;
}

function selectZoneTab(event) {
    const tab = event.target.closest?.('[role="tab"]');
    const tabs = tab?.closest('[data-zone-tabs]');
    if (!tabs || event.altKey || event.ctrlKey || event.metaKey || event.shiftKey) return;

    const choices = Array.from(tabs.querySelectorAll('[role="tab"]'));
    const index = choices.indexOf(tab);
    const next = {
        ArrowLeft: (index + choices.length - 1) % choices.length,
        ArrowRight: (index + 1) % choices.length,
        Home: 0,
        End: choices.length - 1,
    }[event.key];
    if (!Number.isInteger(next)) return;

    event.preventDefault();
    choices[next].focus({ preventScroll: true });
    choices[next].click();
}
