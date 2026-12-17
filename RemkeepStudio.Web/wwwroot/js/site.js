// Remkeep Studio site script: light and dark theme, hero slides and console, copy buttons, larger screenshots, docs menu, section list and search, download page.
(function () {
    'use strict';

    document.addEventListener('DOMContentLoaded', function () {
        initTheme();
        initSlides();
        initTerminal();
        initCopy();
        initZoom();
        initDocsMenu();
        initDocsToc();
        initDocsSearch();
        initDownload();
    });

    // ---- Light and dark: follows the system until the switch is used (_Layout.cshtml sets the first one) ----
    function initTheme() {
        var root = document.documentElement, button = document.getElementById('theme'), system = window.matchMedia('(prefers-color-scheme: dark)');

        function saved() { try { return localStorage.getItem('theme'); } catch (e) { return null; } }
        function apply(theme) {
            root.setAttribute('data-theme', theme);
            button.setAttribute('aria-pressed', theme === 'dark');
            document.querySelector('meta[name="theme-color"]').content = theme === 'dark' ? '#0b0c0e' : '#ffffff';
            // The slides are ready before they come into view; the other theme's are only loaded when it is chosen
            document.querySelectorAll('.slide .in-' + theme).forEach(function (i) { i.loading = 'eager'; });
        }

        button.addEventListener('click', function () {
            var theme = root.getAttribute('data-theme') === 'dark' ? 'light' : 'dark';
            try { localStorage.setItem('theme', theme); } catch (e) { }
            apply(theme);
        });
        system.addEventListener('change', function () { if (!saved()) apply(system.matches ? 'dark' : 'light'); });
        window.addEventListener('storage', function (e) { if (e.key === 'theme' && e.newValue) apply(e.newValue); });
        apply(root.getAttribute('data-theme'));
    }

    // ---- Hero slides: move by dots, side pictures, arrow keys or a finger, and by themselves until someone does ----
    function initSlides() {
        var root = document.getElementById('slides');
        if (!root) return;
        var track = root.querySelector('.slides-track'), nav = root.querySelector('.slides-nav');
        var slides = Array.prototype.slice.call(root.querySelectorAll('.slide'));
        var count = slides.length, half = Math.floor(count / 2), current = 0;
        var offsets = slides.map(function (s) { return parseInt(s.style.getPropertyValue('--o'), 10); });
        var playing = !window.matchMedia('(prefers-reduced-motion: reduce)').matches;
        var resting = false, visible = true, timer = 0;

        var dots = slides.map(function (slide, i) {
            var b = document.createElement('button');
            b.type = 'button';
            b.setAttribute('aria-label', slide.getAttribute('data-name'));
            b.title = slide.getAttribute('data-name');
            b.innerHTML = '<i></i>';
            b.addEventListener('click', function () { stop(); go(i); });
            nav.appendChild(b);
            return b;
        });
        var toggle = document.createElement('button');
        toggle.type = 'button';
        toggle.addEventListener('click', function () { playing = !playing; schedule(); });
        nav.appendChild(toggle);

        function go(n) {
            current = (n + count) % count;
            slides.forEach(function (slide, i) {
                var o = (i - current + count + half) % count - half;
                // A slide that changes ends goes there at once, out of sight
                slide.classList.toggle('jump', Math.abs(o - offsets[i]) > half);
                offsets[i] = o;
                slide.style.setProperty('--o', o);
                slide.tabIndex = o === 0 ? 0 : -1;
                slide.setAttribute('aria-hidden', o !== 0);
                if (o === 0) dots[i].setAttribute('aria-current', 'true'); else dots[i].removeAttribute('aria-current');
            });
            root.classList.toggle('away', current !== 0);
            schedule();
        }

        function schedule() {
            clearTimeout(timer);
            toggle.setAttribute('aria-label', playing ? 'Pause the slides' : 'Play the slides');
            toggle.title = toggle.getAttribute('aria-label');
            toggle.innerHTML = playing ? '<svg viewBox="0 0 12 12" aria-hidden="true"><path d="M2 1h3v10H2zM7 1h3v10H7z" /></svg>' : '<svg viewBox="0 0 12 12" aria-hidden="true"><path d="M2.5 1l8 5-8 5z" /></svg>';
            if (playing && !resting && visible) timer = setTimeout(function () { go(current + 1); }, current === 0 ? 8000 : 5000);
        }
        function stop() { playing = false; }

        // Waits while the pointer or the keyboard focus is on a picture, and while the slides are out of view
        track.parentElement.addEventListener('mouseenter', function () { resting = true; schedule(); });
        track.parentElement.addEventListener('mouseleave', function () { resting = false; schedule(); });
        track.addEventListener('focusin', function () { resting = true; schedule(); });
        track.addEventListener('focusout', function () { resting = false; schedule(); });
        if (window.IntersectionObserver) new IntersectionObserver(function (e) { visible = e[e.length - 1].isIntersecting; schedule(); }, { threshold: .3 }).observe(track);

        root.addEventListener('keydown', function (e) {
            if (e.key !== 'ArrowLeft' && e.key !== 'ArrowRight') return;
            e.preventDefault();
            stop();
            go(current + (e.key === 'ArrowRight' ? 1 : -1));
            if (track.contains(document.activeElement)) slides[current].focus({ preventScroll: true });
            else if (document.activeElement !== toggle) dots[current].focus({ preventScroll: true });
        });

        // A side picture comes to the middle; only the middle one opens at full size
        var startX = 0, dx = 0, finger = null, dragged = false;
        track.addEventListener('click', function (e) {
            var i = slides.indexOf(e.target.closest('.slide'));
            if (i < 0 || (!dragged && i === current)) return;
            e.preventDefault();
            e.stopPropagation();
            if (!dragged) { stop(); go(i); }
        }, true);

        track.addEventListener('pointerdown', function (e) {
            dragged = false;
            if (e.pointerType === 'mouse') return;
            finger = e.pointerId; startX = e.clientX; dx = 0;
        });
        track.addEventListener('pointermove', function (e) {
            if (e.pointerId !== finger) return;
            dx = e.clientX - startX;
            if (Math.abs(dx) < 8 && !dragged) return;
            dragged = true;
            track.classList.add('dragging');
            track.style.setProperty('--drag', dx + 'px');
        });
        function release(e) {
            if (e.pointerId !== finger) return;
            finger = null;
            track.classList.remove('dragging');
            track.style.removeProperty('--drag');
            if (e.type === 'pointerup' && Math.abs(dx) > 40) { stop(); go(current + (dx < 0 ? 1 : -1)); }
        }
        track.addEventListener('pointerup', release);
        track.addEventListener('pointercancel', release);

        go(0);
    }

    // ---- Hero terminal: types commands and prints redis-cli style replies ----
    function initTerminal() {
        var body = document.getElementById('terminal-body');
        if (!body) return;

        var P = '127.0.0.1:6379> ';
        var script = [
            { cmd: 'XADD orders * item keyboard qty 1', out: [['t-str', '"1763460512834-0"']] },
            { cmd: 'XLEN orders', out: [['t-int', '(integer) 50021']] },
            { cmd: 'PUBLISH news.sports "Match finished 2:1"', out: [['t-int', '(integer) 3']] },
            { cmd: 'MEMORY USAGE session:4821', out: [['t-int', '(integer) 1184']] },
            { cmd: 'HGETALL user:1001', out: [['', '1) "name"'], ['', '2) "Ann Smith"'], ['', '3) "plan"'], ['', '4) "pro"']] },
            { prompt: 'prod:6379> ', cmd: 'FLUSHDB', out: [['t-err', '(error) "Prod" is a read-only connection, so FLUSHDB was not run.']] }
        ];

        function line(cls, text) {
            var span = document.createElement('span');
            if (cls) span.className = cls;
            span.textContent = text;
            body.appendChild(span);
            body.appendChild(document.createTextNode('\n'));
        }

        function staticRender() {
            body.textContent = '';
            script.forEach(function (s) {
                var p = document.createElement('span'); p.className = 't-prompt'; p.textContent = s.prompt || P;
                var c = document.createElement('span'); c.className = 't-cmd'; c.textContent = s.cmd;
                body.appendChild(p); body.appendChild(c); body.appendChild(document.createTextNode('\n'));
                s.out.forEach(function (o) { line(o[0], o[1]); });
            });
        }

        // The console keeps its size and follows the last line.
        function follow() { body.scrollTop = body.scrollHeight; }

        if (window.matchMedia('(prefers-reduced-motion: reduce)').matches) { staticRender(); follow(); return; }

        var caret = document.createElement('span');
        caret.className = 't-caret';
        var step = 0;

        function wait(ms) { return new Promise(function (r) { setTimeout(r, ms); }); }

        function run() {
            if (step === 0) body.textContent = '';
            var s = script[step];
            var prompt = document.createElement('span');
            prompt.className = 't-prompt';
            prompt.textContent = s.prompt || P;
            var cmd = document.createElement('span');
            cmd.className = 't-cmd';
            body.appendChild(prompt);
            body.appendChild(cmd);
            body.appendChild(caret);
            follow();

            var i = 0;
            (function type() {
                if (i < s.cmd.length) {
                    cmd.textContent += s.cmd[i++];
                    follow();
                    setTimeout(type, 28 + Math.random() * 45);
                    return;
                }
                wait(320).then(function () {
                    body.removeChild(caret);
                    body.appendChild(document.createTextNode('\n'));
                    s.out.forEach(function (o) { line(o[0], o[1]); });
                    follow();
                    step = (step + 1) % script.length;
                    return wait(step === 0 ? 3600 : 900);
                }).then(run);
            })();
        }

        run();
    }

    // ---- Copy buttons on code blocks and hashes ----
    function initCopy() {
        document.querySelectorAll('[data-copy], .code-block .copy-btn').forEach(function (btn) {
            btn.addEventListener('click', function () {
                var text = btn.getAttribute('data-copy');
                if (!text) {
                    var code = btn.parentElement.querySelector('code');
                    text = code ? code.innerText : '';
                }
                var label = btn.textContent;
                var done = function () {
                    btn.textContent = 'Copied';
                    btn.classList.add('copied');
                    setTimeout(function () { btn.textContent = label; btn.classList.remove('copied'); }, 1400);
                };
                if (navigator.clipboard && navigator.clipboard.writeText) {
                    navigator.clipboard.writeText(text).then(done, done);
                } else {
                    var ta = document.createElement('textarea');
                    ta.value = text; document.body.appendChild(ta); ta.select();
                    try { document.execCommand('copy'); } catch (e) { }
                    document.body.removeChild(ta); done();
                }
            });
        });
    }

    // ---- Screenshots open at full size; on small screens the link opens the picture itself, to pinch and zoom ----
    function initZoom() {
        var links = document.querySelectorAll('.zoom');
        if (!links.length || !window.HTMLDialogElement) return;

        var dialog = document.createElement('dialog');
        dialog.className = 'viewer';
        dialog.innerHTML = '<img alt="" /><button type="button" aria-label="Close"><svg viewBox="0 0 10 10" aria-hidden="true"><path d="M0 0l10 10M10 0L0 10" /></svg></button>';
        dialog.addEventListener('click', function () { dialog.close(); });
        document.body.appendChild(dialog);
        var img = dialog.querySelector('img');

        links.forEach(function (link) {
            link.addEventListener('click', function (e) {
                // The picture in the page's theme
                var shown = Array.prototype.filter.call(link.querySelectorAll('img'), function (i) { return getComputedStyle(i).display !== 'none'; })[0];
                link.href = shown.src;
                if (e.ctrlKey || e.metaKey || e.shiftKey || window.matchMedia('(max-width: 900px)').matches) return;
                e.preventDefault();
                img.src = link.href;
                img.alt = shown.alt;
                dialog.setAttribute('aria-label', img.alt);
                dialog.showModal();
            });
        });
    }

    // ---- Docs menu: closed at first on phones and tablets ----
    function initDocsMenu() {
        var menu = document.getElementById('docs-menu');
        if (menu && window.matchMedia('(max-width: 992px)').matches) menu.open = false;
    }

    // ---- "On this page": marks the section being read ----
    function initDocsToc() {
        var links = Array.prototype.slice.call(document.querySelectorAll('.docs-toc a'));
        if (!links.length) return;
        var heads = links.map(function (a) { return document.getElementById(decodeURIComponent(a.hash.slice(1))); });
        var chosen = -1, waiting = false;

        function mark(n) {
            links.forEach(function (a, i) {
                if (i === n) a.setAttribute('aria-current', 'true'); else a.removeAttribute('aria-current');
            });
        }

        function update() {
            waiting = false;
            var n = -1;
            heads.forEach(function (h, i) { if (h.getBoundingClientRect().top < 130) n = i; });
            // The last sections can be too short to reach the top: at the end of the page, the one chosen or the last counts
            if (window.innerHeight + window.scrollY >= document.documentElement.scrollHeight - 4) n = chosen > n ? chosen : links.length - 1;
            else if (chosen >= 0 && heads[chosen].getBoundingClientRect().top > window.innerHeight) chosen = -1;
            mark(n);
        }

        links.forEach(function (a, i) { a.addEventListener('click', function () { chosen = i; }); });
        window.addEventListener('wheel', function () { chosen = -1; }, { passive: true });
        window.addEventListener('scroll', function () { if (!waiting) { waiting = true; requestAnimationFrame(update); } }, { passive: true });
        window.addEventListener('resize', update);
        update();
    }

    // ---- Docs search: full text of every page (docs/search.json, loaded when the search first opens) ----
    function initDocsSearch() {
        var button = document.getElementById('docs-search');
        if (!button || !window.HTMLDialogElement) return;
        if (/Mac|iPhone|iPad/.test(navigator.platform)) button.querySelector('kbd').textContent = '⌘ K';

        var dialog = document.createElement('dialog');
        dialog.className = 'search';
        dialog.setAttribute('aria-label', 'Search the docs');
        dialog.innerHTML = '<div class="search-box"><input type="text" placeholder="Search the docs" aria-label="Search the docs" autocomplete="off" spellcheck="false" ' +
            'role="combobox" aria-expanded="true" aria-controls="search-list" /><button type="button">Close</button></div>' +
            '<div class="search-list" id="search-list" role="listbox" aria-label="Results"></div><p class="search-note" role="status"></p>';
        document.body.appendChild(dialog);
        var input = dialog.querySelector('input'), list = dialog.querySelector('.search-list'), note = dialog.querySelector('.search-note');
        var indexUrl = new URL(button.getAttribute('data-href'), location.href);
        var entries = null, loading = false, current = 0;

        function open() {
            if (dialog.open) return;
            document.querySelectorAll('dialog[open]').forEach(function (d) { d.close(); });
            dialog.showModal();
            input.select();
            if (entries || loading) return;
            loading = true;
            note.textContent = 'Loading…';
            fetch(indexUrl).then(function (r) { if (!r.ok) throw new Error(); return r.json(); }).then(function (data) {
                entries = data; loading = false; show();
            }).catch(function () { loading = false; note.textContent = 'The search could not load. Check your connection and open it again.'; });
        }

        // Every word must be in the entry; a word in the title counts more than one in the text
        function find(words) {
            return entries.map(function (e, i) {
                var page = e.page.toLowerCase(), section = e.section.toLowerCase(), text = e.text.toLowerCase(), score = 0;
                var all = words.every(function (w) {
                    var s = section.indexOf(w) >= 0 ? (section.indexOf(w) === 0 ? 14 : 10) : 0;
                    if (!e.section && page.indexOf(w) >= 0) s += 16;
                    if (e.words.indexOf(w) >= 0) s += 2;
                    if (text.indexOf(w) >= 0) s += 3;
                    else if (!s && page.indexOf(w) >= 0 && words.length > 1) s = 1;
                    score += s;
                    return s > 0;
                });
                return { e: e, i: i, score: all ? score : 0 };
            }).filter(function (r) { return r.score; }).sort(function (a, b) { return b.score - a.score || a.i - b.i; }).slice(0, 12).map(function (r) { return r.e; });
        }

        function add(parent, cls, text, words) {
            var el = document.createElement('span');
            el.className = cls;
            var low = text.toLowerCase(), at = 0;
            while (at < text.length) {
                var next = -1, len = 0;
                words.forEach(function (w) { var p = low.indexOf(w, at); if (p >= 0 && (next < 0 || p < next || (p === next && w.length > len))) { next = p; len = w.length; } });
                if (next < 0) break;
                el.appendChild(document.createTextNode(text.slice(at, next)));
                var m = document.createElement('mark');
                m.textContent = text.slice(next, next + len);
                el.appendChild(m);
                at = next + len;
            }
            el.appendChild(document.createTextNode(text.slice(at)));
            parent.appendChild(el);
        }

        function snippet(text, words) {
            var low = text.toLowerCase(), at = -1;
            words.forEach(function (w) { var p = low.indexOf(w); if (p >= 0 && (at < 0 || p < at)) at = p; });
            var from = at > 50 ? text.indexOf(' ', at - 40) + 1 : 0;
            if (from > at) from = Math.max(at, 0);
            return (from > 0 ? '… ' : '') + text.slice(from, from + 150) + (from + 150 < text.length ? ' …' : '');
        }

        function choose(n) {
            var items = list.children;
            if (!items.length) { input.removeAttribute('aria-activedescendant'); return; }
            current = (n + items.length) % items.length;
            for (var i = 0; i < items.length; i++) items[i].setAttribute('aria-selected', i === current ? 'true' : 'false');
            input.setAttribute('aria-activedescendant', items[current].id);
            items[current].scrollIntoView({ block: 'nearest' });
        }

        function show() {
            if (!entries) return;
            var words = input.value.trim().toLowerCase().split(/\s+/).filter(Boolean);
            var found = words.length ? find(words) : entries.filter(function (e) { return !e.section; });
            list.textContent = '';
            found.forEach(function (e, i) {
                var a = document.createElement('a');
                a.id = 'search-' + i;
                a.href = new URL(e.url, indexUrl).href;
                a.tabIndex = -1;
                a.setAttribute('role', 'option');
                add(a, 'search-title', e.section ? e.page + ' › ' + e.section : e.page, words);
                add(a, 'search-text', snippet(e.text, words), words);
                a.addEventListener('mousemove', function () { if (current !== i) choose(i); });
                a.addEventListener('click', function () { dialog.close(); });
                list.appendChild(a);
            });
            note.textContent = found.length ? '' : 'Nothing found for “' + input.value.trim() + '”. Try fewer or shorter words.';
            list.scrollTop = 0;
            choose(0);
        }

        button.addEventListener('click', open);
        dialog.querySelector('button').addEventListener('click', function () { dialog.close(); });
        dialog.addEventListener('click', function (e) { if (e.target === dialog) dialog.close(); });
        input.addEventListener('input', show);
        input.addEventListener('keydown', function (e) {
            if (e.key === 'ArrowDown' || e.key === 'ArrowUp') { e.preventDefault(); choose(current + (e.key === 'ArrowDown' ? 1 : -1)); }
            else if (e.key === 'Enter' && !e.isComposing && list.children[current]) { e.preventDefault(); list.children[current].click(); }
        });
        document.addEventListener('keydown', function (e) {
            if ((e.ctrlKey || e.metaKey) && !e.shiftKey && !e.altKey && e.key.toLowerCase() === 'k') { e.preventDefault(); open(); }
        });
    }

    // ---- Download page: the buttons that show the other system (the page picks the visitor's own in Download.cshtml) ----
    function initDownload() {
        document.querySelectorAll('[data-show-os]').forEach(function (btn) {
            btn.addEventListener('click', function () {
                var os = btn.getAttribute('data-show-os');
                document.documentElement.setAttribute('data-os', os);
                history.replaceState(null, '', '#' + os);
                document.querySelector('#' + os + ' h2').focus({ preventScroll: true });
            });
        });
    }
})();
