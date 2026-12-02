const landingDuration = 850;
const revealDuration = 300;
const revealOverlap = 90;

function center(element) {
    const { x, y, width, height } = element.getBoundingClientRect();
    return { x: x + width / 2, y: y + height / 2, width };
}

function startLaunch(app, overlay) {
    const root = document.documentElement;
    const motionPreference = window.matchMedia('(prefers-reduced-motion: reduce)');
    const word = overlay.querySelector('.launch-name');
    const actor = overlay.querySelector('.launch-actor');
    const stroke = actor.querySelector('path');
    const controller = new AbortController();
    const animations = [];
    let training;
    let traceFrame;
    let consumed = false;

    const observer = new MutationObserver(update);
    const allowed = () => !document.hidden && !motionPreference.matches && root.dataset.systemMotion === 'full';

    function finish() {
        if (consumed) return;

        consumed = true;
        window.cancelAnimationFrame(traceFrame);
        observer.disconnect();
        controller.abort();
        delete overlay.dataset.phase;
        if (training) {
            delete training.dataset.launchDocking;
            overlay.hidden = true;
        }
        animations.forEach(animation => animation.cancel());
    }

    function animate(element, frames, options) {
        const animation = element.animate(frames, { fill: 'both', ...options });
        animations.push(animation);
        return animation;
    }

    function sourceGeometry() {
        const stage = overlay.getBoundingClientRect();
        const origin = { x: stage.x + stage.width / 2, y: stage.y + stage.height / 2, width: word.offsetWidth };
        const size = actor.clientWidth;
        const scale = (origin.width + 44) / (size * 48 / 108);
        const variables = {
            '--icon-from-x': `${origin.x - stage.x - size / 2}px`,
            '--icon-from-y': `${origin.y - stage.y - size / 2}px`,
            '--icon-from-scale': scale,
            '--stroke-from': `${5.5 * 108 / (size * scale)}px`
        };

        for (const [name, value] of Object.entries(variables)) overlay.style.setProperty(name, value);
        return { origin, size };
    }

    function drawOutline() {
        animate(stroke, [
            { strokeDashoffset: 1, opacity: 0, offset: 0 },
            { strokeDashoffset: .97, opacity: 1, offset: .045 },
            { strokeDashoffset: 0, opacity: 1, offset: 1 }
        ], { duration: 630, easing: 'cubic-bezier(.28, .12, .23, 1)' });
    }

    function traceIfLoading() {
        if (consumed || training) return;

        try {
            sourceGeometry();
            overlay.dataset.phase = 'tracing';
            drawOutline();
        } catch {
            finish();
        }
    }

    function fitLanding() {
        const { origin, size } = sourceGeometry();
        const targetWord = center(training.querySelector('.app-wordmark-name'));
        const targetIcon = center(training.querySelector('.app-wordmark-icon'));
        if (!size || !origin.width || !targetWord.width || !targetIcon.width) return false;

        const variables = {
            '--word-x': `${targetWord.x - origin.x}px`,
            '--word-y': `${targetWord.y - origin.y}px`,
            '--word-scale': targetWord.width / origin.width,
            '--icon-x': `${targetIcon.x - origin.x}px`,
            '--icon-y': `${targetIcon.y - origin.y}px`,
            '--icon-scale': targetIcon.width / size
        };

        for (const [name, value] of Object.entries(variables)) overlay.style.setProperty(name, value);
        return true;
    }

    function dock() {
        const tracing = overlay.dataset.phase === 'tracing';
        overlay.dataset.phase = 'docking';
        if (!fitLanding()) {
            finish();
            return;
        }

        training.dataset.launchEntrance = '';
        training.dataset.launchDocking = '';
        if (!tracing) drawOutline();

        const landing = animate(overlay, [{ '--loop-flight': 0 }, { '--loop-flight': 1 }], {
            duration: landingDuration,
            easing: 'cubic-bezier(.36, 0, .22, 1)'
        });
        const sections = training.querySelectorAll(':scope > :not(.app-header, dialog), :scope > .app-header > button');
        const reveals = [...sections].map(section => animate(section, [
            { opacity: 0, transform: 'translateY(8px)' },
            { opacity: 1, transform: 'translateY(0)' }
        ], { duration: revealDuration, delay: landingDuration - revealOverlap, easing: 'cubic-bezier(.2, .65, .25, 1)' }));

        landing.finished.then(() => {
            delete training.dataset.launchDocking;
            overlay.hidden = true;
        }, finish);
        Promise.all([landing, ...reveals].map(animation => animation.finished)).then(finish, finish);
    }

    function update() {
        if (consumed) return;

        const main = app.querySelector('main[data-motion-surface]');
        if (!allowed() || (main && main.dataset.motionSurface !== 'training') || (training && main !== training)) {
            finish();
            return;
        }
        if (!main || training) return;

        try {
            training = main;
            dock();
        } catch {
            finish();
        }
    }

    function finishIfArriving() {
        if (training) finish();
    }

    const listener = { signal: controller.signal };
    motionPreference.addEventListener('change', update, listener);
    document.fonts?.addEventListener('loadingdone', () => {
        if (overlay.dataset.phase === 'docking' && !overlay.hidden) fitLanding();
        if (overlay.dataset.phase === 'tracing') sourceGeometry();
    }, listener);
    document.addEventListener('visibilitychange', update, listener);
    document.addEventListener('pointerdown', finishIfArriving, { ...listener, capture: true });
    document.addEventListener('focusin', finishIfArriving, listener);
    document.addEventListener('keydown', finishIfArriving, listener);
    window.addEventListener('resize', finish, listener);
    window.addEventListener('pagehide', finish, listener);
    window.addEventListener('loop-activity-pause', finish, listener);
    window.addEventListener('loop-launch-motion', event => {
        root.dataset.systemMotion = event.detail;
        update();
    }, listener);
    observer.observe(app, { subtree: true, childList: true, attributes: true, attributeFilter: ['data-motion-surface'] });
    observer.observe(root, { attributes: true, attributeFilter: ['data-system-motion'] });

    try {
        if (app.querySelector('main[data-motion-surface]')) {
            update();
        } else if (allowed()) {
            traceFrame = window.requestAnimationFrame(() => {
                traceFrame = window.requestAnimationFrame(traceIfLoading);
            });
        } else {
            finish();
        }
    } catch {
        finish();
    }
}

function startEligibleLaunch() {
    const url = new URL(location.href);
    if (url.searchParams.get('launch-wordmark') !== '1') return;

    // A restart of this WebView document must not reuse the native eligibility.
    url.searchParams.delete('launch-wordmark');
    history.replaceState(history.state, '', url);

    const app = document.getElementById('app');
    const overlay = document.getElementById('launch-wordmark');
    if (!app || !overlay || typeof overlay.animate !== 'function' || typeof window.CSS?.registerProperty !== 'function') return;

    // A native launch flag is granted only for an affirmative system motion preference.
    if (document.documentElement.dataset.systemMotion === 'pending') {
        document.documentElement.dataset.systemMotion = 'full';
    }
    startLaunch(app, overlay);
}

try {
    startEligibleLaunch();
} catch {
    // The static loading brand yields to #app via CSS even without a startup script.
}
