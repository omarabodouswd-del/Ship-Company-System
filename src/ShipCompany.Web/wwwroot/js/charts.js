import { area, line, curveMonotoneX } from 'd3-shape';

const SVG_NS = 'http://www.w3.org/2000/svg';
const money = (value) => new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD', maximumFractionDigits: 0 }).format(value);

export const REPORT_SERIES = [
    { label: 'Dec 2025', value: 172368 },
    { label: 'Jan 2026', value: 796112 },
    { label: 'Feb 2026', value: 35490 },
    { label: 'Mar 2026', value: 298164 },
    { label: 'Apr 2026', value: 120218 },
    { label: 'May 2026', value: 327998 },
    { label: 'Jun 2026', value: 204114 },
    { label: 'Jul 2026', value: 164302 },
    { label: 'Aug 2026', value: 599578 },
    { label: 'Sep 2026', value: 87595 },
    { label: 'Oct 2026', value: 0 },
    { label: 'Nov 2026', value: 144494 }
];

export const UTILIZATION_ROWS = [
    { name: 'Med', value: 84 },
    { name: 'Red Sea', value: 78 },
    { name: 'Europe', value: 91 },
    { name: 'Asia', value: 72 },
    { name: 'Atlantic', value: 81 }
];

export const READINESS_ROWS = [
    { name: 'Active', count: 13, pct: 81, tone: 'cyan' },
    { name: 'Under maintenance', count: 2, pct: 13, tone: 'amber' },
    { name: 'Retired', count: 1, pct: 6, tone: 'rose' }
];

function svgEl(name, attrs, parent) {
    const node = document.createElementNS(SVG_NS, name);
    Object.entries(attrs).forEach(([key, value]) => node.setAttribute(key, String(value)));
    if (parent) {
        parent.appendChild(node);
    }
    return node;
}

function chartTooltip(host) {
    const tip = document.createElement('div');
    tip.className = 'chart-tooltip';
    tip.hidden = true;
    host.appendChild(tip);
    return tip;
}

export function renderRevenueTrend(host, series) {
    host.textContent = '';
    const width = 720;
    const height = 290;
    const pad = { top: 16, right: 16, bottom: 34, left: 58 };
    const innerW = width - pad.left - pad.right;
    const innerH = height - pad.top - pad.bottom;
    const max = Math.max(...series.map((d) => d.value), 1) * 1.12;
    const x = (i) => pad.left + (series.length === 1 ? innerW / 2 : (i / (series.length - 1)) * innerW);
    const y = (value) => pad.top + innerH - (value / max) * innerH;
    const svg = svgEl('svg', { viewBox: `0 0 ${width} ${height}`, role: 'img', 'aria-label': 'Voyage revenue trend chart, seeded invoice totals by month' }, host);
    const defs = svgEl('defs', {}, svg);
    const gradient = svgEl('linearGradient', { id: 'revenue-fill', x1: 0, y1: 0, x2: 0, y2: 1 }, defs);
    svgEl('stop', { offset: '0%', 'stop-color': '#00f0ff', 'stop-opacity': 0.34 }, gradient);
    svgEl('stop', { offset: '100%', 'stop-color': '#00f0ff', 'stop-opacity': 0 }, gradient);
    for (let step = 0; step <= 4; step += 1) {
        const value = (max / 1.12) * (step / 4);
        const gy = y(value);
        svgEl('line', { x1: pad.left, y1: gy, x2: width - pad.right, y2: gy, stroke: 'rgba(255,255,255,0.07)', 'stroke-width': 1 }, svg);
        const label = svgEl('text', { x: pad.left - 10, y: gy + 3, 'text-anchor': 'end', fill: '#64748b', 'font-size': 10 }, svg);
        label.textContent = value >= 1000 ? '$' + Math.round(value / 1000) + 'K' : '$' + Math.round(value);
    }
    series.forEach((d, i) => {
        if (i % 2 !== 0 && series.length > 8) {
            return;
        }
        const label = svgEl('text', { x: x(i), y: height - 10, 'text-anchor': 'middle', fill: '#64748b', 'font-size': 10 }, svg);
        label.textContent = d.label.split(' ')[0];
    });
    const areaGen = area()
        .x((d, i) => x(i))
        .y0(pad.top + innerH)
        .y1((d) => y(d.value))
        .curve(curveMonotoneX);
    svgEl('path', { d: areaGen(series), fill: 'url(#revenue-fill)' }, svg);
    const lineGen = line()
        .x((d, i) => x(i))
        .y((d) => y(d.value))
        .curve(curveMonotoneX);
    svgEl('path', { d: lineGen(series), fill: 'none', stroke: '#00f0ff', 'stroke-width': 2.5 }, svg);
    const tip = chartTooltip(host);
    const guide = svgEl('line', { x1: 0, y1: pad.top, x2: 0, y2: pad.top + innerH, stroke: 'rgba(0,240,255,0.35)', 'stroke-width': 1, visibility: 'hidden' }, svg);
    const overlay = svgEl('rect', { x: pad.left, y: pad.top, width: innerW, height: innerH, fill: 'transparent' }, svg);
    overlay.addEventListener('mousemove', (event) => {
        const rect = svg.getBoundingClientRect();
        const px = ((event.clientX - rect.left) / rect.width) * width;
        const index = Math.max(0, Math.min(series.length - 1, Math.round(((px - pad.left) / innerW) * (series.length - 1))));
        const point = series[index];
        guide.setAttribute('x1', x(index));
        guide.setAttribute('x2', x(index));
        guide.setAttribute('visibility', 'visible');
        tip.hidden = false;
        tip.textContent = point.label + ' · ' + money(point.value);
        tip.style.left = (x(index) / width) * rect.width + 'px';
        tip.style.top = (y(point.value) / height) * rect.height + 'px';
    });
    overlay.addEventListener('mouseleave', () => {
        guide.setAttribute('visibility', 'hidden');
        tip.hidden = true;
    });
}

export function renderUtilizationBars(host, rows) {
    host.textContent = '';
    const width = 420;
    const height = 290;
    const pad = { top: 16, right: 12, bottom: 34, left: 38 };
    const innerW = width - pad.left - pad.right;
    const innerH = height - pad.top - pad.bottom;
    const max = 100;
    const slot = innerW / rows.length;
    const barW = Math.min(46, slot * 0.55);
    const y = (value) => pad.top + innerH - (value / max) * innerH;
    const svg = svgEl('svg', { viewBox: `0 0 ${width} ${height}`, role: 'img', 'aria-label': 'Fleet utilization by route group chart, preview data' }, host);
    for (let step = 0; step <= 4; step += 1) {
        const value = (max / 4) * step;
        const gy = y(value);
        svgEl('line', { x1: pad.left, y1: gy, x2: width - pad.right, y2: gy, stroke: 'rgba(255,255,255,0.07)', 'stroke-width': 1 }, svg);
        const label = svgEl('text', { x: pad.left - 8, y: gy + 3, 'text-anchor': 'end', fill: '#64748b', 'font-size': 10 }, svg);
        label.textContent = value + '%';
    }
    rows.forEach((row, i) => {
        const cx = pad.left + slot * i + slot / 2;
        const top = y(row.value);
        const radius = 5;
        const bx = cx - barW / 2;
        const bh = pad.top + innerH - top;
        svgEl('path', {
            d: `M ${bx} ${top + radius} a ${radius} ${radius} 0 0 1 ${radius} ${-radius} h ${barW - radius * 2} a ${radius} ${radius} 0 0 1 ${radius} ${radius} v ${bh - radius} h ${-barW} z`,
            fill: '#f59e0b'
        }, svg);
        const name = svgEl('text', { x: cx, y: height - 10, 'text-anchor': 'middle', fill: '#64748b', 'font-size': 10 }, svg);
        name.textContent = row.name;
        const value = svgEl('text', { x: cx, y: top - 8, 'text-anchor': 'middle', fill: '#fcd9a0', 'font-size': 11 }, svg);
        value.textContent = row.value + '%';
    });
}

export function renderReadiness(host, rows) {
    host.textContent = '';
    host.classList.add('readiness-list');
    rows.forEach((row) => {
        const wrap = document.createElement('div');
        wrap.className = 'readiness-row';
        const head = document.createElement('div');
        head.className = 'readiness-head';
        const name = document.createElement('span');
        name.textContent = row.name;
        const detail = document.createElement('span');
        detail.className = 'readiness-detail';
        detail.textContent = row.count + ' vessels · ' + row.pct + '%';
        head.appendChild(name);
        head.appendChild(detail);
        const track = document.createElement('div');
        track.className = 'readiness-track';
        const fill = document.createElement('div');
        fill.className = 'readiness-fill readiness-fill-' + row.tone;
        track.appendChild(fill);
        wrap.appendChild(head);
        wrap.appendChild(track);
        host.appendChild(wrap);
        requestAnimationFrame(() => {
            fill.style.width = row.pct + '%';
        });
    });
}

export function exportTrendCsv(series) {
    const rows = [['Month', 'Invoiced revenue (USD)']].concat(series.map((d) => [d.label, String(d.value)]));
    const csv = rows.map((row) => row.map((cell) => '"' + String(cell).replaceAll('"', '""') + '"').join(',')).join('\n');
    const link = document.createElement('a');
    link.href = URL.createObjectURL(new Blob([csv], { type: 'text/csv' }));
    link.download = 'executive-report.csv';
    link.click();
    URL.revokeObjectURL(link.href);
}
