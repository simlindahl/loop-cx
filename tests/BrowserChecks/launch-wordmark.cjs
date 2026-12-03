const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const { chromium } = require(process.env.PLAYWRIGHT_MODULE || 'playwright');

const assets = path.join(__dirname, '../../src/LoopCx/wwwroot');
const earlyView = `<main data-motion-surface="training"><header class="app-header"><div class="app-wordmark">
    <img class="app-wordmark-icon" src="loop-mark.svg" alt=""><span class="app-wordmark-name">LOOP</span></div></header>
    <section data-motion-group><button>Start Easy</button></section></main>`;
const mime = { '.js': 'text/javascript', '.html': 'text/html', '.css': 'text/css', '.svg': 'image/svg+xml' };

async function open(browser, { url = '/?launch-wordmark=1', early = false, reducedMotion = 'no-preference',
    supported = true, moduleGate, moduleFailure = false } = {}) {
    const page = await browser.newPage({ viewport: { width: 390, height: 844 }, reducedMotion });
    if (!supported) await page.addInitScript(() => { Element.prototype.animate = undefined; });
    await page.addInitScript(() => {
        window.launchFrames = {};
        function recordOpeningFrame() {
            const overlay = document.getElementById('launch-wordmark');
            if (overlay?.dataset.phase === 'opening') {
                const word = overlay.querySelector('.launch-name');
                if (Number(getComputedStyle(word).opacity) === 0 && word.getClientRects().length > 0) {
                    window.launchFrames.opening = performance.now();
                    return;
                }
            }
            if (!window.launchFrames.docking) requestAnimationFrame(recordOpeningFrame);
        }
        const phases = new MutationObserver(changes => {
            for (const { target } of changes) {
                if (target.id !== 'launch-wordmark') continue;
                const phase = target.dataset.phase;
                if (phase === 'tracing' || phase === 'docking') window.launchFrames[phase] ??= performance.now();
            }
        });
        phases.observe(document, { subtree: true, attributes: true, attributeFilter: ['data-phase'] });
        requestAnimationFrame(recordOpeningFrame);
    });
    await page.route('http://loop.test/**', async route => {
        const name = new URL(route.request().url()).pathname.slice(1) || 'index.html';
        if (name === 'js/launch-wordmark.js') {
            if (moduleGate) await moduleGate;
            if (moduleFailure) return route.abort();
        }
        if (name === '_framework/blazor.webview.js') {
            return route.fulfill({ contentType: 'text/javascript', body: early ? `document.getElementById('app').innerHTML = ${JSON.stringify(earlyView)};` : '' });
        }
        const aliases = {
            'loop-mark.svg': '../Resources/AppIcon/appiconfg.svg',
            'LoopCx.styles.css': '../Features/StartRun/StartRunPage.razor.css'
        };
        const file = path.join(assets, aliases[name] ?? name);
        if (!fs.statSync(file, { throwIfNoEntry: false })?.isFile()) return route.fulfill({ status: 404 });
        return route.fulfill({ path: file, contentType: mime[path.extname(file)] });
    });
    await page.goto('http://loop.test' + url, { waitUntil: moduleGate ? 'commit' : 'load' });
    return page;
}

async function ready(page, surface = 'training') {
    await page.locator('#app').evaluate((app, markup) => { app.innerHTML = markup; }, earlyView.replace('training', surface));
}

async function assertStaticLoading(page) {
    const visible = await page.locator('.launch-name').evaluate(word => {
        return getComputedStyle(word).opacity === '1' && word.getClientRects().length > 0;
    });
    assert.equal(visible, true, 'static LOOP text remains visible while no destination is rendered');
}

(async () => {
    const browser = await chromium.launch({ headless: true, channel: process.env.PLAYWRIGHT_CHANNEL || undefined });
    try {
        let releaseModule;
        const moduleGate = new Promise(resolve => { releaseModule = resolve; });
        const firstFrame = await open(browser, { moduleGate });
        try {
            await firstFrame.locator('#launch-wordmark').waitFor();
            assert.equal(await firstFrame.locator('.launch-name').evaluate(word => getComputedStyle(word).opacity), '0',
                'eligible first-frame text remains hidden before the launch module loads');
            assert.equal(await firstFrame.locator('#launch-wordmark').getAttribute('data-phase'), null,
                'preflight does not start the opening clock');
        } finally {
            releaseModule();
            await firstFrame.close();
        }
        for (const signal of ['native', 'browser']) {
            let release;
            const pendingModule = new Promise(resolve => { release = resolve; });
            const pausedLaunch = await open(browser, { moduleGate: pendingModule });
            try {
                await pausedLaunch.locator('#launch-wordmark').waitFor();
                if (signal === 'native') {
                    await pausedLaunch.evaluate(() => {
                        window.dispatchEvent(new CustomEvent('loop-launch-motion', { detail: 'reduce' }));
                        window.dispatchEvent(new CustomEvent('loop-launch-motion', { detail: 'full' }));
                    });
                } else {
                    await pausedLaunch.emulateMedia({ reducedMotion: 'reduce' });
                    await pausedLaunch.waitForFunction(() => !document.documentElement.hasAttribute('data-launch-pending'));
                    await pausedLaunch.emulateMedia({ reducedMotion: 'no-preference' });
                }
                release();
                await pausedLaunch.waitForLoadState('load');
                await assertStaticLoading(pausedLaunch);
                assert.equal(await pausedLaunch.locator('#launch-wordmark').getAttribute('data-phase'), null,
                    `${signal} reduction before module readiness prevents replay`);
            } finally {
                release();
                await pausedLaunch.close();
            }
        }
        const missingModule = await open(browser, { moduleFailure: true });
        await assertStaticLoading(missingModule);
        assert.equal(new URL(missingModule.url()).searchParams.has('launch-wordmark'), false,
            'a module load failure still consumes one-shot eligibility');
        await ready(missingModule);
        assert.equal(await missingModule.locator('#app').getAttribute('inert'), null);
        await missingModule.close();

        const fast = await open(browser, { early: true });
        assert.equal(await fast.locator('#launch-wordmark img').count(), 0, 'app-owned opening has no separate static icon');
        await fast.locator('#launch-wordmark[data-phase="tracing"]').waitFor();
        const traceTiming = await fast.locator('.launch-actor path').evaluate(stroke => {
            const trace = stroke.getAnimations()[0].effect.getTiming();
            return [trace.duration, trace.easing];
        });
        assert.deepEqual(traceTiming, [1750, 'cubic-bezier(0.8, 0, 0.2, 1)']);
        const signature = await fast.locator('.launch-name').evaluate(word => {
            const art = word.closest('.launch-art');
            const trace = art.querySelector('path').getAnimations()[0];
            const lettering = word.getAnimations()[0];
            const [head, tail] = lettering.effect.getKeyframes();
            const mask = getComputedStyle(art);
            return [lettering.startTime === trace.startTime, lettering.effect.getTiming().duration,
                lettering.effect.getTiming().easing, head.opacity, head.transform, head.letterSpacing,
                tail.opacity, tail.transform, tail.letterSpacing, /rgba\(0, 0, 0, 0\)/.test(mask.maskImage),
                mask.maskImage.includes('0.667'), mask.maskComposite.includes('intersect'), art.getAnimations().length];
        });
        assert.deepEqual(signature, [true, 1750, 'cubic-bezier(0.8, 0, 0.2, 1)', '0', 'scale(0.96)', '-0.06em',
            '1', 'scale(1)', '0.04em', true, true, true, 2]);
        await fast.locator('#launch-wordmark[data-phase="docking"]').waitFor();
        assert.equal(await fast.locator('.launch-art').evaluate(art => getComputedStyle(art).maskImage), 'none');
        const timing = await fast.locator('main').evaluate(main => {
            const overlay = document.getElementById('launch-wordmark');
            const landing = overlay.getAnimations()[0].effect.getTiming();
            const reveal = main.querySelector('section').getAnimations()[0].effect.getTiming();
            return [landing.duration, landing.easing, reveal.delay, reveal.duration, main.parentElement.inert];
        });
        assert.deepEqual(timing, [850, 'cubic-bezier(0.8, 0, 0.2, 1)', 760, 300, true]);
        await fast.waitForFunction(() => window.launchFrames.docking !== undefined);
        const frames = await fast.evaluate(() => window.launchFrames);
        assert.ok(frames.tracing - frames.opening >= 150 && frames.docking - frames.opening >= 2500,
            `static, trace and minimum opening observed ${JSON.stringify(frames)}`);
        const inspection = await fast.context().newCDPSession(fast);
        const beforeReveal = await inspection.send('Accessibility.getFullAXTree');
        assert.ok(!beforeReveal.nodes.some(node => !node.ignored && node.role?.value === 'button' && node.name?.value === 'Start Easy'));
        const hidden = await fast.locator('button').evaluate(button => {
            button.focus();
            const bounds = button.getBoundingClientRect();
            const hit = document.elementFromPoint(bounds.x + bounds.width / 2, bounds.y + bounds.height / 2);
            return [document.activeElement === button, hit === button, getComputedStyle(button.closest('section')).opacity];
        });
        assert.deepEqual(hidden, [false, false, '0']);
        await fast.waitForFunction(() => !document.getElementById('app').inert);
        assert.ok(await fast.locator('section').evaluate(section => Number(getComputedStyle(section).opacity) > 0));
        const inReveal = await inspection.send('Accessibility.getFullAXTree');
        assert.ok(inReveal.nodes.some(node => !node.ignored && node.role?.value === 'button' && node.name?.value === 'Start Easy'));
        await fast.locator('button').focus();
        assert.equal(await fast.locator('button').evaluate(button => document.activeElement === button), true);
        assert.equal(await fast.locator('section').evaluate(section => getComputedStyle(section).opacity), '1');
        assert.equal(await fast.locator('main').getAttribute('data-launch-docking'), null);
        const effects = await fast.evaluate(async () => {
            const motion = await import('/js/core-dialog.js');
            motion.setSystemMotion(false);
            motion.syncMotion(false);
            const before = document.getAnimations().length;
            document.querySelector('main').dataset.motionSurface = 'history';
            motion.syncMotion(false);
            return [before, document.getAnimations().length];
        });
        assert.deepEqual(effects, [0, 1], 'startup suppresses only the duplicate initial group reveal');
        await fast.reload();
        assert.equal(await fast.locator('main').getAttribute('data-launch-entrance'), null);
        assert.equal(await fast.locator('#app').getAttribute('inert'), null);
        await fast.close();

        const slow = await open(browser);
        await slow.evaluate(() => { document.documentElement.style.fontSize = '200%'; });
        await slow.locator('#launch-wordmark[data-phase="tracing"]').waitFor();
        await slow.locator('.launch-actor path').evaluate(stroke => stroke.getAnimations()[0].finished);
        await slow.waitForFunction(() => performance.now() - window.launchFrames.opening >= 2800);
        assert.equal(await slow.locator('#launch-wordmark').getAttribute('data-phase'), 'tracing');
        assert.ok(await slow.locator('.launch-art').evaluate(art => getComputedStyle(art).maskImage !== 'none'));
        assert.equal(await slow.locator('.launch-name').evaluate(word => getComputedStyle(word).opacity), '1');
        await ready(slow);
        assert.equal(await slow.locator('#launch-wordmark').getAttribute('data-phase'), 'docking', 'ready after the minimum docks immediately');
        await slow.evaluate(() => document.fonts.ready);
        const coordinates = await slow.locator('#launch-wordmark').evaluate(overlay => {
            const animation = overlay.getAnimations()[0];
            animation.pause();
            animation.currentTime = 849;
            return ['name', 'icon'].map((part, index) => {
                const target = document.querySelector('.app-wordmark-' + part).getBoundingClientRect();
                const source = overlay.querySelector(index ? '.launch-actor' : '.launch-name').getBoundingClientRect();
                return [Math.abs(source.x + source.width / 2 - target.x - target.width / 2),
                    Math.abs(source.y + source.height / 2 - target.y - target.height / 2), Math.abs(source.width - target.width)];
            });
        });
        assert.ok(coordinates.flat().every(delta => delta < 1), `shared endpoint geometry ${coordinates}`);
        await slow.evaluate(() => window.dispatchEvent(new CustomEvent('loop-launch-motion', { detail: 'reduce' })));
        assert.equal(await slow.locator('section').evaluate(section => getComputedStyle(section).opacity), '1');
        assert.equal(await slow.locator('#app').getAttribute('inert'), null);
        assert.equal(await slow.locator('main').getAttribute('data-launch-docking'), null);
        await slow.close();

        const suppressedReady = await open(browser, { early: true });
        await suppressedReady.locator('#launch-wordmark[data-phase="tracing"]').waitFor();
        await suppressedReady.evaluate(() => window.dispatchEvent(new CustomEvent('loop-launch-motion', { detail: 'reduce' })));
        assert.equal(await suppressedReady.locator('#app').getAttribute('inert'), null);
        assert.equal(await suppressedReady.locator('section').evaluate(section => getComputedStyle(section).opacity), '1');
        await suppressedReady.close();

        for (const options of [{ reducedMotion: 'reduce' }, { supported: false }, { url: '/' }, { nativeInterrupted: true }]) {
            const page = await open(browser, options);
            if (options.nativeInterrupted) {
                await page.locator('#launch-wordmark[data-phase="tracing"]').waitFor();
                await page.evaluate(() => window.dispatchEvent(new CustomEvent('loop-launch-motion', { detail: 'reduce' })));
            }
            await assertStaticLoading(page);
            await ready(page);
            assert.equal(await page.locator('main').getAttribute('data-launch-entrance'), null);
            assert.equal(await page.locator('section').evaluate(section => getComputedStyle(section).opacity), '1');
            await page.close();
        }

        const different = await open(browser);
        await ready(different, 'run');
        assert.equal(await different.locator('main').getAttribute('data-launch-entrance'), null);
        await different.close();

        const header = await open(browser, { url: '/' });
        await ready(header);
        const positions = await header.locator('.app-header').evaluate(bar => {
            document.documentElement.style.fontSize = '200%';
            const brand = bar.querySelector('.app-wordmark');
            const initial = brand.getBoundingClientRect();
            const settings = document.createElement('button');
            settings.textContent = 'Settings';
            bar.append(settings);
            const active = brand.getBoundingClientRect();
            return { initial: [initial.x, initial.y], active: [active.x, active.y],
                brandHeight: active.height, actionHeight: settings.getBoundingClientRect().height };
        });
        assert.ok(positions.actionHeight > positions.brandHeight, '200% Settings action grows beyond the wordmark slot');
        assert.deepEqual(positions.active, positions.initial, 'taller Settings action leaves the wordmark anchored');
        await header.close();
        console.log('PASS: synchronized lettering and trace, shared cuts, fast and slow readiness, unmasked dock, inert reveal, focus, motion fallbacks and 200% alignment');
    } finally {
        await browser.close();
    }
})().catch(error => { console.error(error); process.exitCode = 1; });
