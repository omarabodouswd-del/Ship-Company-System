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

const ROUTES = [
    ['Alexandria', 'Piraeus'], ['Alexandria', 'Barcelona'], ['Port Said', 'Jeddah'], ['Port Said', 'Rotterdam'],
    ['Suez', 'Dubai'], ['Suez', 'Singapore'], ['Damietta', 'Hamburg'], ['Aqaba', 'Mersin'],
    ['Jeddah', 'Singapore'], ['Piraeus', 'Izmir'], ['Rotterdam', 'Hamburg'], ['Dubai', 'Abu Dhabi'],
    ['Limassol', 'Alexandria'], ['Barcelona', 'Rotterdam']
];

function earthTexture() {
    const c = document.createElement('canvas');
    c.width = 1536;
    c.height = 768;
    const x = c.getContext('2d');
    const g = x.createLinearGradient(0, 0, 0, c.height);
    g.addColorStop(0, '#0a3655');
    g.addColorStop(0.5, '#062946');
    g.addColorStop(1, '#031a30');
    x.fillStyle = g;
    x.fillRect(0, 0, c.width, c.height);
    for (let i = 0; i < 24; i++) {
        x.strokeStyle = `rgba(50,157,191,${0.018 + i * 0.0006})`;
        x.lineWidth = 1;
        x.beginPath();
        x.ellipse(c.width * 0.5, c.height * 0.5, 120 + i * 27, 38 + i * 12, 0, 0, Math.PI * 2);
        x.stroke();
    }
    const drawLand = (pts) => {
        x.beginPath();
        pts.forEach(([u, v], i) => {
            if (i) {
                x.lineTo(u * c.width, v * c.height);
            } else {
                x.moveTo(u * c.width, v * c.height);
            }
        });
        x.closePath();
        const land = x.createLinearGradient(0, 0, c.width, c.height);
        land.addColorStop(0, '#577f77');
        land.addColorStop(0.48, '#82937f');
        land.addColorStop(1, '#526f6c');
        x.fillStyle = land;
        x.fill();
        x.strokeStyle = 'rgba(191,212,183,.28)';
        x.lineWidth = 2;
        x.stroke();
    };
    drawLand([[0.06, 0.17], [0.1, 0.12], [0.16, 0.13], [0.2, 0.18], [0.19, 0.24], [0.23, 0.28], [0.2, 0.36], [0.16, 0.39], [0.15, 0.48], [0.12, 0.51], [0.1, 0.45], [0.08, 0.37], [0.05, 0.31]]);
    drawLand([[0.2, 0.48], [0.25, 0.48], [0.28, 0.54], [0.27, 0.62], [0.25, 0.68], [0.24, 0.78], [0.21, 0.87], [0.18, 0.79], [0.17, 0.69], [0.18, 0.59]]);
    drawLand([[0.31, 0.2], [0.35, 0.16], [0.39, 0.19], [0.4, 0.24], [0.37, 0.28], [0.34, 0.26]]);
    drawLand([[0.42, 0.19], [0.47, 0.15], [0.53, 0.16], [0.59, 0.19], [0.65, 0.18], [0.7, 0.22], [0.75, 0.21], [0.79, 0.25], [0.77, 0.31], [0.72, 0.32], [0.68, 0.37], [0.63, 0.35], [0.6, 0.39], [0.57, 0.34], [0.52, 0.35], [0.5, 0.31], [0.46, 0.32], [0.44, 0.27], [0.4, 0.25]]);
    drawLand([[0.48, 0.34], [0.53, 0.35], [0.56, 0.42], [0.54, 0.51], [0.52, 0.59], [0.5, 0.66], [0.47, 0.6], [0.46, 0.51], [0.45, 0.42]]);
    drawLand([[0.7, 0.36], [0.74, 0.36], [0.76, 0.4], [0.73, 0.43], [0.7, 0.41]]);
    drawLand([[0.76, 0.51], [0.8, 0.48], [0.84, 0.5], [0.87, 0.55], [0.85, 0.62], [0.82, 0.65], [0.78, 0.61], [0.76, 0.56]]);
    drawLand([[0.85, 0.32], [0.9, 0.29], [0.94, 0.33], [0.94, 0.39], [0.9, 0.42], [0.86, 0.39]]);
    for (let i = 0; i < 1700; i++) {
        const u = Math.random() * c.width;
        const v = Math.random() * c.height;
        x.fillStyle = Math.random() > 0.5 ? 'rgba(193,218,192,.11)' : 'rgba(0,14,31,.13)';
        x.fillRect(u, v, 1 + Math.random() * 2, 1 + Math.random() * 2);
    }
    const tex = new THREE.CanvasTexture(c);
    tex.colorSpace = THREE.SRGBColorSpace;
    tex.anisotropy = 4;
    return tex;
}

function cloudTexture() {
    const c = document.createElement('canvas');
    c.width = 1024;
    c.height = 512;
    const x = c.getContext('2d');
    x.clearRect(0, 0, c.width, c.height);
    for (let i = 0; i < 250; i++) {
        const u = Math.random() * c.width;
        const v = Math.random() * c.height;
        const r = 5 + Math.random() * 26;
        x.fillStyle = `rgba(210,239,245,${0.025 + Math.random() * 0.07})`;
        x.beginPath();
        x.ellipse(u, v, r * 1.8, r * 0.55, Math.random(), 0, Math.PI * 2);
        x.fill();
    }
    return new THREE.CanvasTexture(c);
}

export function startGlobe(host, infoHost) {
    if (!host || host.dataset.globeReady === '1') {
        return;
    }
    host.dataset.globeReady = '1';
    const reduced = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    const scene = new THREE.Scene();
    scene.background = new THREE.Color('#020913');
    const camera = new THREE.PerspectiveCamera(38, 1, 0.1, 100);
    camera.position.set(0, 0.15, 3.25);
    let renderer;
    try {
        renderer = new THREE.WebGLRenderer({ antialias: true, alpha: false, powerPreference: 'low-power' });
    } catch {
        host.classList.add('scene-status', 'scene-status-error');
        host.textContent = '3D preview unavailable in this browser';
        return;
    }
    renderer.outputColorSpace = THREE.SRGBColorSpace;
    renderer.setPixelRatio(Math.min(window.devicePixelRatio || 1, 1.6));
    renderer.toneMapping = THREE.ACESFilmicToneMapping;
    renderer.toneMappingExposure = 1.05;
    renderer.domElement.setAttribute('role', 'img');
    renderer.domElement.setAttribute('aria-label', 'Interactive globe with port pins and vessel routes, preview data');
    host.appendChild(renderer.domElement);
    scene.add(new THREE.AmbientLight(0x668db0, 0.85));
    const sun = new THREE.DirectionalLight(0xe6f6ff, 2.6);
    sun.position.set(-3, 2, 5);
    scene.add(sun);
    const fill = new THREE.PointLight(0x008bb8, 5, 12);
    fill.position.set(3, -2, 3);
    scene.add(fill);
    const starGeo = new THREE.BufferGeometry();
    const starPts = new Float32Array(950 * 3);
    for (let i = 0; i < 950; i++) {
        starPts[i * 3] = (Math.random() - 0.5) * 32;
        starPts[i * 3 + 1] = (Math.random() - 0.5) * 18;
        starPts[i * 3 + 2] = -3 - Math.random() * 18;
    }
    starGeo.setAttribute('position', new THREE.BufferAttribute(starPts, 3));
    scene.add(new THREE.Points(starGeo, new THREE.PointsMaterial({ color: 0x9ed7ee, size: 0.022, transparent: true, opacity: 0.75 })));
    const earth = new THREE.Group();
    scene.add(earth);
    const sphere = new THREE.Mesh(new THREE.SphereGeometry(1, 96, 72), new THREE.MeshStandardMaterial({ map: earthTexture(), roughness: 0.92, metalness: 0.03 }));
    earth.add(sphere);
    const cloud = new THREE.Mesh(new THREE.SphereGeometry(1.012, 72, 56), new THREE.MeshStandardMaterial({ map: cloudTexture(), transparent: true, opacity: 0.48, depthWrite: false, roughness: 1 }));
    earth.add(cloud);
    const atmosphere = new THREE.Mesh(new THREE.SphereGeometry(1.075, 48, 40), new THREE.MeshBasicMaterial({ color: 0x13bce7, transparent: true, opacity: 0.105, side: THREE.BackSide, blending: THREE.AdditiveBlending }));
    earth.add(atmosphere);
    const latLon = (lat, lon, r) => {
        const phi = (90 - lat) * Math.PI / 180;
        const theta = (lon + 180) * Math.PI / 180;
        return new THREE.Vector3(-r * Math.sin(phi) * Math.cos(theta), r * Math.cos(phi), r * Math.sin(phi) * Math.sin(theta));
    };
    const portByName = new Map(PORTS.map((p) => [p.name, p]));
    const selectable = [];
    PORTS.forEach((p) => {
        const pin = new THREE.Group();
        pin.position.copy(latLon(p.lat, p.lon, 1.018));
        const halo = new THREE.Mesh(new THREE.SphereGeometry(0.025, 12, 10), new THREE.MeshBasicMaterial({ color: 0xf4a94d, transparent: true, opacity: 0.32 }));
        const core = new THREE.Mesh(new THREE.SphereGeometry(0.012, 10, 8), new THREE.MeshBasicMaterial({ color: 0xffd28a }));
        pin.add(halo, core);
        pin.userData = { kind: 'Port', name: p.name, detail: `${p.country} · preview network node` };
        earth.add(pin);
        selectable.push(pin);
    });
    const routeObjects = [];
    const vesselObjects = [];
    const movers = [];
    ROUTES.forEach((pair, i) => {
        const start = portByName.get(pair[0]);
        const end = portByName.get(pair[1]);
        if (!start || !end) {
            return;
        }
        const a = latLon(start.lat, start.lon, 1.022);
        const b = latLon(end.lat, end.lon, 1.022);
        const mid = a.clone().add(b).multiplyScalar(0.5).normalize().multiplyScalar(1.12 + (i % 4) * 0.025);
        const curve = new THREE.QuadraticBezierCurve3(a, mid, b);
        const tube = new THREE.Mesh(new THREE.TubeGeometry(curve, 48, 0.0028, 5, false), new THREE.MeshBasicMaterial({ color: 0x18bdd5, transparent: true, opacity: 0.46 }));
        tube.userData = { kind: 'Route', name: `${pair[0]} to ${pair[1]}`, detail: `${pair[0]} → ${pair[1]} · preview lane` };
        earth.add(tube);
        routeObjects.push(tube);
        const group = new THREE.Group();
        const marker = new THREE.Mesh(new THREE.ConeGeometry(0.018, 0.06, 5), new THREE.MeshBasicMaterial({ color: i % 4 === 0 ? 0xf5ad51 : 0x70f5ef }));
        marker.rotation.x = Math.PI / 2;
        group.add(marker);
        group.userData = { kind: 'Vessel', name: VESSELS[i % VESSELS.length], detail: `Preview movement · ${pair[0]} to ${pair[1]}` };
        earth.add(group);
        vesselObjects.push(group);
        movers.push({ mesh: group, curve, t: Math.random(), speed: 0.018 + (i % 4) * 0.004, routeName: `${pair[0]} to ${pair[1]}` });
    });
    const ray = new THREE.Raycaster();
    ray.params.Line = { threshold: 0.012 };
    const mouse = new THREE.Vector2();
    let dragging = false;
    let downX = 0;
    let downY = 0;
    let lastX = 0;
    let lastY = 0;
    let targetZoom = 3.25;
    let zoom = 3.25;
    let focusY = earth.rotation.y;
    let focusX = earth.rotation.x;
    const showInfo = (info) => {
        if (!infoHost) {
            return;
        }
        infoHost.hidden = false;
        const kindEl = infoHost.querySelector('[data-globe-kind]');
        const nameEl = infoHost.querySelector('[data-globe-name]');
        const detailEl = infoHost.querySelector('[data-globe-detail]');
        if (kindEl) {
            kindEl.textContent = `${info.kind} selected`;
        }
        if (nameEl) {
            nameEl.textContent = info.name;
        }
        if (detailEl) {
            detailEl.textContent = info.detail;
        }
    };
    const pointerDown = (e) => {
        dragging = true;
        downX = e.clientX;
        downY = e.clientY;
        lastX = e.clientX;
        lastY = e.clientY;
        renderer.domElement.setPointerCapture(e.pointerId);
    };
    const pointerMove = (e) => {
        if (dragging) {
            earth.rotation.y += (e.clientX - lastX) * 0.006;
            earth.rotation.x = Math.max(-0.85, Math.min(0.85, earth.rotation.x + (e.clientY - lastY) * 0.004));
            focusY = earth.rotation.y;
            focusX = earth.rotation.x;
            lastX = e.clientX;
            lastY = e.clientY;
            renderer.domElement.style.cursor = 'grabbing';
            if (reduced) {
                renderer.render(scene, camera);
            }
        } else {
            renderer.domElement.style.cursor = 'grab';
        }
    };
    const pointerUp = (e) => {
        dragging = false;
        renderer.domElement.style.cursor = 'grab';
        if (Math.abs(e.clientX - downX) + Math.abs(e.clientY - downY) > 7) {
            return;
        }
        const r = renderer.domElement.getBoundingClientRect();
        mouse.x = (e.clientX - r.left) / r.width * 2 - 1;
        mouse.y = -(e.clientY - r.top) / r.height * 2 + 1;
        ray.setFromCamera(mouse, camera);
        const all = [...vesselObjects, ...selectable, ...routeObjects];
        const hit = ray.intersectObjects(all, true)[0];
        let target = hit ? hit.object : null;
        while (target && !target.userData.kind && target.parent) {
            target = target.parent;
        }
        if (!target || !target.userData.kind) {
            return;
        }
        showInfo({ name: target.userData.name, kind: target.userData.kind, detail: target.userData.detail });
        const chosenRoute = target.userData.kind === 'Route' ? target.userData.name : (movers.find((m) => m.mesh === target) || {}).routeName;
        routeObjects.forEach((route) => {
            const opacity = chosenRoute && route.userData.name === chosenRoute ? 0.92 : 0.16;
            route.material.opacity = opacity;
        });
        if (target.userData.kind === 'Port') {
            const p = portByName.get(target.userData.name);
            if (p) {
                const pt = latLon(p.lat, p.lon, 1);
                focusY = -Math.atan2(pt.x, pt.z);
                focusX = Math.atan2(pt.y, Math.hypot(pt.x, pt.z));
            }
        } else {
            focusY = earth.rotation.y + Math.PI * 0.18;
        }
        if (reduced) {
            earth.rotation.y = focusY;
            earth.rotation.x = focusX;
            camera.position.z = targetZoom;
            renderer.render(scene, camera);
        }
    };
    const wheel = (e) => {
        e.preventDefault();
        targetZoom = Math.max(2.15, Math.min(4.6, targetZoom + e.deltaY * 0.002));
        if (reduced) {
            zoom = targetZoom;
            camera.position.z = zoom;
            renderer.render(scene, camera);
        }
    };
    renderer.domElement.addEventListener('pointerdown', pointerDown);
    renderer.domElement.addEventListener('pointermove', pointerMove);
    renderer.domElement.addEventListener('pointerup', pointerUp);
    renderer.domElement.addEventListener('wheel', wheel, { passive: false });
    let raf = 0;
    let last = 0;
    const tick = (now) => {
        if (!reduced) {
            raf = requestAnimationFrame(tick);
        }
        const dt = Math.min(0.04, (now - last) / 1000 || 0);
        last = now;
        if (!dragging) {
            earth.rotation.y += (focusY - earth.rotation.y) * 0.035;
            if (Math.abs(focusY - earth.rotation.y) < 0.02) {
                earth.rotation.y += dt * 0.025;
            }
            earth.rotation.x += (focusX - earth.rotation.x) * 0.035;
        }
        if (!reduced) {
            cloud.rotation.y += dt * 0.004;
        }
        zoom += (targetZoom - zoom) * 0.12;
        camera.position.z = zoom;
        movers.forEach((m) => {
            m.t = (m.t + m.speed * dt) % 1;
            m.mesh.position.copy(m.curve.getPoint(m.t));
            m.mesh.lookAt(m.curve.getPoint(Math.min(0.999, m.t + 0.01)));
        });
        renderer.render(scene, camera);
    };
    raf = requestAnimationFrame(tick);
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
    if (infoHost) {
        const closeBtn = infoHost.querySelector('[data-globe-close]');
        if (closeBtn) {
            closeBtn.addEventListener('click', () => {
                infoHost.hidden = true;
            });
        }
    }
    window.addEventListener('pagehide', () => {
        cancelAnimationFrame(raf);
        observer.disconnect();
        scene.traverse((o) => {
            if (o.geometry) {
                o.geometry.dispose();
            }
            const mat = o.material;
            if (Array.isArray(mat)) {
                mat.forEach((m) => {
                    if (m.map) {
                        m.map.dispose();
                    }
                    m.dispose();
                });
            } else if (mat) {
                if (mat.map) {
                    mat.map.dispose();
                }
                mat.dispose();
            }
        });
        renderer.dispose();
    });
}
