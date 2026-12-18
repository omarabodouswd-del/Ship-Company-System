import * as THREE from '../lib/three/three.module.min.js';

const PORTS = [
    { name: 'Alexandria', country: 'Egypt', lat: 31.2, lon: 29.88 },
    { name: 'Port Said', country: 'Egypt', lat: 31.26, lon: 32.3 },
    { name: 'Damietta', country: 'Egypt', lat: 31.42, lon: 31.82 },
    { name: 'Suez', country: 'Egypt', lat: 29.97, lon: 32.55 },
    { name: 'Aqaba', country: 'Jordan', lat: 29.53, lon: 35.0 },
    { name: 'Jeddah', country: 'Saudi Arabia', lat: 21.48, lon: 39.17 },
    { name: 'Piraeus', country: 'Greece', lat: 37.94, lon: 23.64 },
    { name: 'Rotterdam', country: 'Netherlands', lat: 51.95, lon: 4.14 },
    { name: 'Hamburg', country: 'Germany', lat: 53.55, lon: 9.99 },
    { name: 'Singapore', country: 'Singapore', lat: 1.26, lon: 103.82 },
    { name: 'Dubai', country: 'United Arab Emirates', lat: 25.01, lon: 55.06 },
    { name: 'Mersin', country: 'Turkey', lat: 36.8, lon: 34.63 },
    { name: 'Limassol', country: 'Cyprus', lat: 34.67, lon: 33.04 },
    { name: 'Izmir', country: 'Turkey', lat: 38.42, lon: 27.14 },
    { name: 'Abu Dhabi', country: 'United Arab Emirates', lat: 24.48, lon: 54.37 },
    { name: 'Barcelona', country: 'Spain', lat: 41.35, lon: 2.17 }
];

const VESSELS = ['MV Northern Star', 'MV Cedar Point', 'MV Harbor Light', 'MV Delta Queen', 'MV Aegean Spirit', 'MV Atlas Carrier', 'MV Baltic Crown', 'MV Coral Bridge', 'MV Delta Feeder', 'MV Kestrel Bay', 'MV Nile Breeze', 'MV Orion Falcon', 'MV Pacific Dawn', 'MV Red Sea Pioneer', 'MV Stella Voyager', 'MV Suez Mariner'];

export function startGlobe(host, infoHost) {
    if (!host || host.dataset.globeReady === '1') {
        return;
    }
    host.dataset.globeReady = '1';
    const reduced = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    const scene = new THREE.Scene();
    const camera = new THREE.PerspectiveCamera(45, 1, 0.1, 100);
    camera.position.set(0, 0.6, 3.2);
    let renderer;
    try {
        renderer = new THREE.WebGLRenderer({ antialias: true, alpha: true });
    } catch {
        host.classList.add('scene-status', 'scene-status-error');
        host.textContent = '3D preview unavailable in this browser';
        return;
    }
    renderer.setPixelRatio(Math.min(window.devicePixelRatio || 1, 2));
    renderer.domElement.setAttribute('role', 'img');
    renderer.domElement.setAttribute('aria-label', 'Interactive globe with amber port pins and moving vessel beacons, preview data');
    host.appendChild(renderer.domElement);
    const globe = new THREE.Group();
    scene.add(globe);
    const sphere = new THREE.Mesh(
        new THREE.SphereGeometry(1, 64, 64),
        new THREE.MeshPhongMaterial({ color: 0x062a4a, emissive: 0x021a33, shininess: 18, transparent: true, opacity: 0.96 })
    );
    globe.add(sphere);
    const wire = new THREE.Mesh(
        new THREE.SphereGeometry(1.01, 24, 24),
        new THREE.MeshBasicMaterial({ color: 0x00f0ff, wireframe: true, transparent: true, opacity: 0.07 })
    );
    globe.add(wire);
    const glow = new THREE.Mesh(
        new THREE.SphereGeometry(1.08, 32, 32),
        new THREE.MeshBasicMaterial({ color: 0x00f0ff, transparent: true, opacity: 0.06, side: THREE.BackSide })
    );
    globe.add(glow);
    const latLon = (lat, lon, r) => {
        const phi = ((90 - lat) * Math.PI) / 180;
        const theta = ((lon + 180) * Math.PI) / 180;
        return new THREE.Vector3(-r * Math.sin(phi) * Math.cos(theta), r * Math.cos(phi), r * Math.sin(phi) * Math.sin(theta));
    };
    const pinGeo = new THREE.SphereGeometry(0.018, 10, 10);
    const pinMat = new THREE.MeshBasicMaterial({ color: 0xf59e0b });
    PORTS.forEach((port) => {
        const pin = new THREE.Mesh(pinGeo, pinMat.clone());
        pin.position.copy(latLon(port.lat, port.lon, 1.02));
        pin.userData = { name: port.name, kind: 'Port', detail: port.country };
        globe.add(pin);
    });
    const beacons = [];
    const beaconGeo = new THREE.SphereGeometry(0.022, 10, 10);
    VESSELS.slice(0, 14).forEach((vessel, i) => {
        const beacon = new THREE.Mesh(beaconGeo, new THREE.MeshBasicMaterial({ color: 0x00f0ff }));
        beacon.userData = {
            t: Math.random(),
            speed: 0.02 + Math.random() * 0.03,
            from: PORTS[i % PORTS.length],
            to: PORTS[(i + 7) % PORTS.length],
            name: vessel,
            kind: 'Vessel',
            detail: 'Preview vessel track'
        };
        const startA = latLon(beacon.userData.from.lat, beacon.userData.from.lon, 1.02);
        const startB = latLon(beacon.userData.to.lat, beacon.userData.to.lon, 1.02);
        const startMid = startA.clone().add(startB).multiplyScalar(0.5).normalize().multiplyScalar(1.3);
        beacon.position.copy(new THREE.QuadraticBezierCurve3(startA, startMid, startB).getPoint(beacon.userData.t));
        globe.add(beacon);
        beacons.push(beacon);
    });
    const arcMat = new THREE.LineBasicMaterial({ color: 0x00f0ff, transparent: true, opacity: 0.35 });
    const arcCurves = [];
    for (let i = 0; i < 10; i += 1) {
        const a = latLon(PORTS[i].lat, PORTS[i].lon, 1.02);
        const b = latLon(PORTS[(i + 7) % PORTS.length].lat, PORTS[(i + 7) % PORTS.length].lon, 1.02);
        const mid = a.clone().add(b).multiplyScalar(0.5).normalize().multiplyScalar(1.35);
        const curve = new THREE.QuadraticBezierCurve3(a, mid, b);
        arcCurves.push(curve);
        const geo = new THREE.BufferGeometry().setFromPoints(curve.getPoints(40));
        globe.add(new THREE.Line(geo, arcMat));
    }
    const flowPulses = [];
    const pulseGeo = new THREE.SphereGeometry(0.013, 8, 8);
    arcCurves.forEach((curve, i) => {
        const pulse = new THREE.Mesh(pulseGeo, new THREE.MeshBasicMaterial({ color: 0x9ff3ff }));
        pulse.userData = { curve: curve, t: i / arcCurves.length, speed: 0.0045 + (i % 3) * 0.0012 };
        pulse.position.copy(curve.getPoint(pulse.userData.t));
        globe.add(pulse);
        flowPulses.push(pulse);
    });
    const dustPts = new Float32Array(240 * 3);
    for (let i = 0; i < 240; i += 1) {
        const r = 1.55 + Math.random() * 1.7;
        const theta = Math.random() * Math.PI * 2;
        const phi = Math.acos(2 * Math.random() - 1);
        dustPts[i * 3] = r * Math.sin(phi) * Math.cos(theta);
        dustPts[i * 3 + 1] = r * Math.cos(phi);
        dustPts[i * 3 + 2] = r * Math.sin(phi) * Math.sin(theta);
    }
    const dustGeo = new THREE.BufferGeometry();
    dustGeo.setAttribute('position', new THREE.BufferAttribute(dustPts, 3));
    const dust = new THREE.Points(dustGeo, new THREE.PointsMaterial({ color: 0x69d8e8, size: 0.016, transparent: true, opacity: 0.5 }));
    globe.add(dust);
    scene.add(new THREE.AmbientLight(0x88ccff, 1.2));
    const key = new THREE.DirectionalLight(0xffffff, 1.5);
    key.position.set(3, 2, 3);
    scene.add(key);
    const showInfo = (info) => {
        if (!infoHost) {
            return;
        }
        infoHost.hidden = false;
        infoHost.querySelector('[data-globe-kind]').textContent = info.kind;
        infoHost.querySelector('[data-globe-name]').textContent = info.name;
        infoHost.querySelector('[data-globe-detail]').textContent = info.detail;
    };
    const ray = new THREE.Raycaster();
    const mouse = new THREE.Vector2();
    let dragDistance = 0;
    const inspect = (e) => {
        if (dragDistance > 4) {
            dragDistance = 0;
            return;
        }
        const r = renderer.domElement.getBoundingClientRect();
        mouse.x = ((e.clientX - r.left) / r.width) * 2 - 1;
        mouse.y = -((e.clientY - r.top) / r.height) * 2 + 1;
        ray.setFromCamera(mouse, camera);
        const hit = ray.intersectObjects(globe.children, true)[0];
        if (hit && hit.object.userData && hit.object.userData.name) {
            showInfo({ name: hit.object.userData.name, kind: hit.object.userData.kind, detail: hit.object.userData.detail });
        }
    };
    renderer.domElement.addEventListener('click', inspect);
    let dragging = false;
    let px = 0;
    let py = 0;
    const onDown = (e) => {
        dragging = true;
        dragDistance = 0;
        px = e.clientX;
        py = e.clientY;
        renderer.domElement.setPointerCapture(e.pointerId);
    };
    const onUp = (e) => {
        dragging = false;
        if (renderer.domElement.hasPointerCapture(e.pointerId)) {
            renderer.domElement.releasePointerCapture(e.pointerId);
        }
    };
    const onMove = (e) => {
        if (!dragging) {
            return;
        }
        const dx = e.clientX - px;
        const dy = e.clientY - py;
        dragDistance += Math.abs(dx) + Math.abs(dy);
        globe.rotation.y += dx * 0.005;
        globe.rotation.x = Math.max(-0.8, Math.min(0.8, globe.rotation.x + dy * 0.005));
        px = e.clientX;
        py = e.clientY;
        if (reduced) {
            render();
        }
    };
    renderer.domElement.addEventListener('pointerdown', onDown);
    renderer.domElement.addEventListener('pointerup', onUp);
    renderer.domElement.addEventListener('pointercancel', onUp);
    renderer.domElement.addEventListener('pointermove', onMove);
    const resize = () => {
        const w = host.clientWidth;
        const h = host.clientHeight;
        if (!w || !h) {
            return;
        }
        camera.aspect = w / h;
        camera.updateProjectionMatrix();
        renderer.setSize(w, h, false);
    };
    const observer = new ResizeObserver(resize);
    observer.observe(host);
    resize();
    const render = () => {
        renderer.render(scene, camera);
    };
    const tick = () => {
        if (!reduced) {
            raf = requestAnimationFrame(tick);
            if (!dragging) {
                globe.rotation.y += 0.0018;
            }
            beacons.forEach((beacon) => {
                const data = beacon.userData;
                data.t = (data.t + data.speed * 0.016) % 1;
                const a = latLon(data.from.lat, data.from.lon, 1.02);
                const c = latLon(data.to.lat, data.to.lon, 1.02);
                const mid = a.clone().add(c).multiplyScalar(0.5).normalize().multiplyScalar(1.3);
                beacon.position.copy(new THREE.QuadraticBezierCurve3(a, mid, c).getPoint(data.t));
            });
            flowPulses.forEach((pulse) => {
                const data = pulse.userData;
                data.t = (data.t + data.speed) % 1;
                pulse.position.copy(data.curve.getPoint(data.t));
            });
            dust.rotation.y += 0.0007;
        }
        render();
    };
    let raf = 0;
    tick();
    window.addEventListener('pagehide', () => {
        cancelAnimationFrame(raf);
        observer.disconnect();
        renderer.domElement.removeEventListener('click', inspect);
        renderer.domElement.removeEventListener('pointerdown', onDown);
        renderer.domElement.removeEventListener('pointerup', onUp);
        renderer.domElement.removeEventListener('pointercancel', onUp);
        renderer.domElement.removeEventListener('pointermove', onMove);
        scene.traverse((o) => {
            if (o.geometry) {
                o.geometry.dispose();
            }
            const mat = o.material;
            if (Array.isArray(mat)) {
                mat.forEach((m) => m.dispose());
            } else if (mat) {
                mat.dispose();
            }
        });
        renderer.dispose();
    });
}
