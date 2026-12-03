const motionPreference = window.matchMedia('(prefers-reduced-motion: reduce)');
const motionEffects = new Set();
const nodeEffects = new WeakMap();
const effectOwners = new WeakMap();
const liveEffects = new Map();
const exitCopies = new Set();
const splitExits = new WeakMap();
const motionEase = 'cubic-bezier(.2,0,0,1)';
let listening = false;
let visibilityOwner;
let systemMotion;
let lastSurface;
let lastState;
let lastDisclosure;

function reducedMotion() {
    const native = document.documentElement.dataset.systemMotion;
    if (native === 'pending' || native === 'reduce') return true;
    if (native === 'full') return false;
    return motionPreference.matches;
}
export function setSystemMotion(value) {
    const next = typeof value === 'boolean' ? value : null;
    const attribute = next === null ? undefined : next ? 'reduce' : 'full';
    if (systemMotion === next && document.documentElement.dataset.systemMotion === attribute) return;
    systemMotion = next;
    if (attribute === undefined) delete document.documentElement.dataset.systemMotion;
    else document.documentElement.dataset.systemMotion = attribute;
    clearMotion();
}
function mediaMotionChanged() {
    if (systemMotion === undefined || systemMotion === null) clearMotion();
}
function clearMotion() {
    liveEffects.forEach(item => item.animation.cancel());
    liveEffects.clear();
    motionEffects.forEach(effect => effect.cancel());
    exitCopies.forEach(copy => copy.remove());
    exitCopies.clear();
}
function listenForMotion() {
    if (listening) return;
    motionPreference.addEventListener('change', mediaMotionChanged);
    document.addEventListener('visibilitychange', liveVisibilityChanged);
    document.addEventListener('toggle', toggleDisclosure, true);
    window.addEventListener('loop-activity-pause', cancelLiveDisclosure);
    window.addEventListener('pagehide', livePageHidden);
    listening = true;
}
export function bindVisibility(owner) {
    visibilityOwner = owner;
    listenForMotion();
    return !document.hidden;
}
function notifyVisibility(visible) {
    const owner = visibilityOwner;
    owner?.invokeMethodAsync('PageVisibilityChanged', visible).catch(() => {
        if (visibilityOwner === owner) visibilityOwner = undefined;
    });
}
function livePageHidden() {
    notifyVisibility(false);
    document.documentElement.dataset.systemMotion = 'pending';
    clearMotion();
}
function liveVisibilityChanged() {
    if (document.hidden) livePageHidden();
    else notifyVisibility(true);
    // Return waits for the native preference refresh and the next real rendered snapshot.
}
function syncLiveEffect(key, node, frames, duration, identity) {
    const existing = liveEffects.get(key);
    if (!node || !duration || document.hidden || node.closest('details:not([open])') || typeof systemMotion !== 'boolean' || reducedMotion()) {
        existing?.animation.cancel();
        liveEffects.delete(key);
        return;
    }
    if (existing?.node === node && existing.identity === identity) {
        if (existing.duration !== duration) {
            const progress = existing.animation.effect.getComputedTiming().progress ?? 0;
            existing.animation.effect.updateTiming({ duration });
            existing.animation.currentTime = progress * duration;
            existing.duration = duration;
        }
        return;
    }
    existing?.animation.cancel();
    const animation = node.animate(frames, { duration, iterations: Infinity, easing: 'ease-in-out' });
    liveEffects.set(key, { node, animation, duration, identity });
}
function syncLiveMetrics() {
    const heart = document.getElementById('live-heart');
    const bpm = Number(heart?.dataset.bpm);
    syncLiveEffect('heart', heart,
        [{ transform: 'scale(1)' }, { transform: 'scale(1.18)', offset: .35 }, { transform: 'scale(1)' }],
        Number.isFinite(bpm) && bpm > 0 ? 60000 / bpm : null, 'heart');
    const arrow = document.getElementById('live-trend-arrow');
    const direction = arrow?.dataset.direction;
    const pace = Number(arrow?.dataset.pace);
    const moving = ['Faster', 'Slower'].includes(direction) && Number.isFinite(pace) && pace > 0;
    syncLiveEffect('trend', arrow,
        [{ transform: 'translate(0,0)' }, { transform: `translate(2px,${direction === 'Faster' ? -3 : 3}px)`, offset: .5 }, { transform: 'translate(0,0)' }],
        moving ? Math.max(900, Math.min(1800, pace * 4)) : null, direction);
}
function effect(node, frames, duration, delay = 0) {
    if (!node || document.hidden || reducedMotion() || !node.getClientRects().length) return;
    listenForMotion();
    nodeEffects.get(node)?.cancel();
    const animation = node.animate(frames, { duration, delay, easing: motionEase });
    nodeEffects.set(node, animation);
    effectOwners.set(animation, node.closest('[data-motion-owner]')?.dataset.motionOwner);
    motionEffects.add(animation);
    const release = () => {
        motionEffects.delete(animation);
        effectOwners.delete(animation);
        if (nodeEffects.get(node) === animation) nodeEffects.delete(node);
    };
    animation.finished.then(release, release);
    return animation;
}
function toggleDisclosure(event) {
    const details = event.target;
    if (!details.matches?.('details:is([data-history-disclosure], [data-motion-disclosure])')) return;

    const panel = details.querySelector(':scope > :is([data-history-disclosure-content], [data-motion-disclosure-content])');
    if (!panel) return;

    nodeEffects.get(panel)?.cancel();
    if (!details.open || document.hidden || reducedMotion()) return;

    const height = panel.getBoundingClientRect().height;
    if (height <= 0) return;

    effect(panel, [
        { blockSize: '0px', opacity: 0, overflow: 'hidden' },
        { blockSize: `${height}px`, opacity: 1, overflow: 'hidden' }
    ], 220);
}

function cancelLiveDisclosure() {
    const panel = document.querySelector('details[data-motion-disclosure][open] > [data-motion-disclosure-content]');
    if (panel) nodeEffects.get(panel)?.cancel();
}

function enter(node, duration = 220, delay = 0) {
    return effect(node, [{ opacity: .5, transform: 'translateY(4px)' }, { opacity: 1, transform: 'none' }], duration, delay);
}
function leaveVisual(node) {
    if (!node || reducedMotion()) return;
    const rect = node.getBoundingClientRect();
    if (!rect.width || !rect.height) return;
    const copy = node.cloneNode(true);
    [copy, ...copy.querySelectorAll('*')].forEach(item => {
        item.removeAttribute('id');
        item.removeAttribute('autofocus');
        item.removeAttribute('for');
        item.removeAttribute('aria-labelledby');
        item.removeAttribute('aria-describedby');
    });
    copy.setAttribute('aria-hidden', 'true');
    copy.setAttribute('inert', '');
    copy.querySelectorAll('button, input, select, a, [tabindex]').forEach(item => item.setAttribute('tabindex', '-1'));
    Object.assign(copy.style, { position: 'fixed', top: `${rect.top}px`, left: `${rect.left}px`,
        width: `${rect.width}px`, height: `${rect.height}px`, maxWidth: 'none', maxHeight: 'none',
        margin: '0', pointerEvents: 'none', zIndex: '9999', overflow: 'hidden' });
    // Inert visual copies never retain focus, callbacks or a second accessible dialog.
    const host = node.closest('dialog') && node.tagName !== 'DIALOG' ? node.closest('dialog') : document.body;
    host.append(copy);
    copy.scrollTop = node.scrollTop;
    copy.scrollLeft = node.scrollLeft;
    exitCopies.add(copy);
    const animation = effect(copy, [{ opacity: 1, transform: 'none' }, { opacity: 0, transform: 'translateY(-4px)' }], 120);
    const remove = () => { copy.remove(); exitCopies.delete(copy); };
    if (animation) animation.finished.then(remove, remove); else remove();
    return animation;
}
export function leaveSurface(root = document.querySelector('main')) {
    clearMotion();
    leaveVisual(root?.querySelector('h2'));
}
export function disposeSurface(owner) {
    // Exit copies belong to the shared navigation owner and expire after 120 ms.
    // Only effects on this detached child are cancelled; the new destination stays active.
    motionEffects.forEach(animation => {
        if (owner && effectOwners.get(animation) === owner) animation.cancel();
    });
}
export function leaveSplitsSurface(surface, visit, animate) {
    if (!surface?.isConnected || surface.dataset.splitsVisit !== visit) return;
    disposeSplitsSurface(surface, surface.dataset.motionOwner);
    if (!animate || document.hidden) return;
    const exit = leaveVisual(surface.querySelector('h2'));
    if (exit) splitExits.set(surface, exit);
}
export function enterSplitsSurface(surface, visit) {
    if (!surface?.isConnected || surface.dataset.splitsVisit !== visit) return;
    if (surface.dataset.splitsEntrance !== visit) return;
    surface.removeAttribute('data-splits-entrance');
    enterGroups(surface, '[data-splits-group]');
}
export function disposeSplitsSurface(surface, owner) {
    if (surface) {
        splitExits.get(surface)?.cancel();
        splitExits.delete(surface);
    }
    disposeSurface(owner);
}
function enterGroups(surface, selector) {
    // One effect per real group, at most three. No per-row or per-tick replay.
    [...(surface?.querySelectorAll(selector) ?? [])].slice(0, 3).forEach((node, index) => enter(node, 220, index * 24));
}
export function leaveDisclosure() {
    leaveVisual(document.getElementById('target-fields'));
}
export function syncMotion(saved) {
    listenForMotion();
    syncLiveMetrics();
    const main = document.querySelector('main[data-motion-surface]');
    const destination = main?.querySelector('[data-motion-destination]');
    const scope = destination ?? main;
    const surface = destination ? `${main.dataset.motionSurface}:${destination.dataset.motionDestination}` : main?.dataset.motionSurface;
    if (destination?.dataset.motionReady !== 'false' && surface !== lastSurface) {
        motionEffects.forEach(animation => {
            if (!exitCopies.has(animation.effect?.target)) animation.cancel();
        });
        const firstViewAlreadyHandled = lastSurface === undefined
            && (main?.hasAttribute('data-launch-entrance') || motionPreference.matches);
        if (!firstViewAlreadyHandled) {
            enterGroups(scope, '[data-motion-group]');
        }
        lastSurface = surface;
    }
    const phase = document.getElementById('phase-heading');
    const state = phase?.dataset.motionState;
    if (state && state !== lastState) enter(phase, 160);
    lastState = state;
    const fields = document.getElementById('target-fields');
    const disclosure = fields?.dataset.targetMode;
    if (disclosure && disclosure !== lastDisclosure && fields.children.length) enter(fields);
    lastDisclosure = disclosure;
    if (saved) {
        resultOutline(document.getElementById('shortcut-list') ?? main);
    }
}
function resultOutline(node) {
    effect(node, [{ boxShadow: '0 0 0 2px var(--cx-accent)' }, { boxShadow: '0 0 0 0 transparent' }], 160);
}
export function confirmRecordedPart(surface, owner, destination, confirmation) {
    if (!surface?.isConnected || surface.dataset.motionOwner !== owner || surface.dataset.motionDestination !== destination) return;
    const result = surface.querySelector('[data-motion-recorded-part]');
    if (result?.dataset.motionRecordedPart !== confirmation) return;
    result.removeAttribute('data-motion-recorded-part');
    resultOutline(result);
}
export function dispose() {
    visibilityOwner = undefined;
    clearMotion();
    motionPreference.removeEventListener('change', mediaMotionChanged);
    document.removeEventListener('visibilitychange', liveVisibilityChanged);
    document.removeEventListener('toggle', toggleDisclosure, true);
    window.removeEventListener('loop-activity-pause', cancelLiveDisclosure);
    window.removeEventListener('pagehide', livePageHidden);
    listening = false;
    systemMotion = undefined;
    lastSurface = lastState = lastDisclosure = undefined;
}

let trigger;
let cancel;
let keys;
export function open(opener, owner) {
    const dialog = document.getElementById('core-dialog');
    trigger = opener;
    lastDisclosure = document.getElementById('target-fields')?.dataset.targetMode;
    cancel = event => { event.preventDefault(); owner.invokeMethodAsync('DismissDialog'); };
    keys = event => {
        if (event.key !== 'Tab') return;
        const controls = [...dialog.querySelectorAll('button, input, select')]
            .filter(node => !node.disabled && !node.closest('[inert]') && node.getClientRects().length
                && !node.matches('input[name="c2-variant"]:not(:checked)'));
        if (!controls.length) return;
        const first = controls[0], last = controls.at(-1), title = document.getElementById('core-dialog-title');
        if (event.shiftKey && (document.activeElement === first || document.activeElement === title)) { event.preventDefault(); last.focus(); }
        else if (!event.shiftKey && document.activeElement === last) { event.preventDefault(); first.focus(); }
    };
    dialog.addEventListener('cancel', cancel);
    dialog.addEventListener('keydown', keys);
    dialog.showModal();
    (dialog.querySelector('[autofocus]') ?? document.getElementById('core-dialog-title')).focus();
    enter(dialog);
}
export function close() {
    const dialog = document.getElementById('core-dialog');
    if (dialog) {
        [...exitCopies].filter(copy => dialog.contains(copy)).forEach(copy => { copy.remove(); exitCopies.delete(copy); });
        leaveVisual(dialog);
        dialog.removeEventListener('cancel', cancel); dialog.removeEventListener('keydown', keys); dialog.close(); }
    document.getElementById(trigger)?.focus();
}
export function focus(id) { document.getElementById(id)?.focus(); }


export function manage(owner) {
    const list = document.getElementById('shortcut-list');
    if (!list || list.dataset.bound === 'true') return;
    list.dataset.bound = 'true';
    let drag;
    function clear() {
        list.querySelectorAll('[data-drop], [data-dragging]').forEach(row => { delete row.dataset.drop; delete row.dataset.dragging; });
        drag = null;
    }
    list.addEventListener('pointerdown', event => {
        const handle = event.target.closest('[data-shortcut-handle]');
        if (!handle || (event.pointerType === 'mouse' && event.button !== 0)) return;
        drag = { id: handle.dataset.shortcutHandle, pointer: event.pointerId, handle, target: null };
        handle.setPointerCapture(event.pointerId);
        handle.closest('[data-shortcut-id]').dataset.dragging = 'true';
    });
    list.addEventListener('pointermove', event => {
        if (!drag || drag.pointer !== event.pointerId) return;
        const row = document.elementFromPoint(event.clientX, event.clientY)?.closest('[data-shortcut-id]');
        list.querySelectorAll('[data-drop]').forEach(item => delete item.dataset.drop);
        drag.target = row && list.contains(row) ? row.dataset.shortcutId : null;
        if (row && drag.target !== drag.id) {
            drag.after = event.clientY > row.getBoundingClientRect().top + row.getBoundingClientRect().height / 2;
            row.dataset.drop = drag.after ? 'after' : 'before';
        }
    });
    list.addEventListener('pointerup', event => {
        if (!drag || drag.pointer !== event.pointerId) return;
        const value = drag;
        const row = document.elementFromPoint(event.clientX, event.clientY)?.closest('[data-shortcut-id]');
        const valid = row && list.contains(row) && row.dataset.shortcutId !== value.id;
        const after = valid && event.clientY > row.getBoundingClientRect().top + row.getBoundingClientRect().height / 2;
        clear();
        if (valid) owner.invokeMethodAsync('DropShortcut', value.id, row.dataset.shortcutId, after);
    });
    list.addEventListener('pointercancel', clear);
    list.addEventListener('lostpointercapture', clear);
    list.addEventListener('keydown', event => {
        const handle = event.target.closest('[data-shortcut-handle]');
        if (event.key === 'Escape') { clear(); return; }
        if (handle && ['ArrowUp', 'ArrowDown'].includes(event.key)) {
            event.preventDefault();
            owner.invokeMethodAsync('MoveShortcut', handle.dataset.shortcutHandle, event.key === 'ArrowUp' ? -1 : 1);
        }
    });
}
