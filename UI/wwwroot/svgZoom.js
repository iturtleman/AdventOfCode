// Zoom and pan for any <svg data-zoomable> on the page, done in the browser by rewriting its viewBox:
//   - mouse wheel zooms around the pointer
//   - drag pans
//   - double-click resets to the view the page rendered
// Listeners are delegated from the document, so SVGs Blazor adds or replaces later work without any interop.
// Blazor only rewrites viewBox when the value it renders changes (new data), and that is picked up as the new home view.
(() => {
    const read = svg => svg.getAttribute('viewBox').split(/[\s,]+/).map(Number);

    const write = (svg, [x, y, w, h]) => {
        const value = `${x} ${y} ${w} ${h}`;
        svg.setAttribute('viewBox', value);
        svg.dataset.zoomedViewBox = value;
    };

    /** The view the page rendered: refreshed whenever the viewBox isn't the last one set here. */
    const home = svg => {
        const current = svg.getAttribute('viewBox');
        if (svg.dataset.zoomedViewBox !== current) {
            svg.dataset.homeViewBox = current;
            svg.dataset.zoomedViewBox = current;
        }
        return svg.dataset.homeViewBox.split(/[\s,]+/).map(Number);
    };

    /** Screen point → SVG user units, using the given (or current) screen transform. */
    const toSvg = (svg, clientX, clientY, matrix = svg.getScreenCTM()) =>
        new DOMPoint(clientX, clientY).matrixTransform(matrix.inverse());

    const zoomable = target => target instanceof Element ? target.closest('svg[data-zoomable]') : null;

    document.addEventListener('wheel', e => {
        const svg = zoomable(e.target);
        if (svg) {
            e.preventDefault();
            home(svg);
            const [x, y, w, h] = read(svg);
            const factor = Math.exp(e.deltaY * 0.0015);
            const p = toSvg(svg, e.clientX, e.clientY);
            write(svg, [p.x - (p.x - x) * factor, p.y - (p.y - y) * factor, w * factor, h * factor]);
        }
    }, { passive: false });

    let drag = null;

    document.addEventListener('pointerdown', e => {
        const svg = zoomable(e.target);
        if (svg && e.button === 0) {
            home(svg);
            drag = { svg, matrix: svg.getScreenCTM(), start: toSvg(svg, e.clientX, e.clientY), viewBox: read(svg), id: e.pointerId };
            svg.setPointerCapture(e.pointerId);
            svg.style.cursor = 'grabbing';
        }
    });

    document.addEventListener('pointermove', e => {
        if (drag && e.pointerId === drag.id) {
            const now = toSvg(drag.svg, e.clientX, e.clientY, drag.matrix);
            const [x, y, w, h] = drag.viewBox;
            write(drag.svg, [x - (now.x - drag.start.x), y - (now.y - drag.start.y), w, h]);
        }
    });

    const endDrag = e => {
        if (drag && e.pointerId === drag.id) {
            drag.svg.style.cursor = '';
            drag = null;
        }
    };
    document.addEventListener('pointerup', endDrag);
    document.addEventListener('pointercancel', endDrag);

    document.addEventListener('dblclick', e => {
        const svg = zoomable(e.target);
        if (svg) {
            write(svg, home(svg));
        }
    });
})();
