import * as THREE from '../lib/three/three.module.min.js';

function easeOutCubic(t) {
    return 1 - Math.pow(1 - t, 3);
}

function easeSineOut(t) {
    return Math.sin((t * Math.PI) / 2);
}

export function startHarbor(host) {
    if (!host || host.dataset.harborReady === '1') {
        return;
    }
    host.dataset.harborReady = '1';
    const reduced = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    const scene = new THREE.Scene();
    scene.background = new THREE.Color('#061625');
    scene.fog = new THREE.FogExp2('#071a29', 0.018);
    const camera = new THREE.PerspectiveCamera(42, 1, 0.1, 180);
    camera.position.set(0, 8, reduced ? 19 : 22);
    camera.lookAt(0, 1, 0);
    let renderer;
    try {
        renderer = new THREE.WebGLRenderer({ antialias: true, alpha: false, powerPreference: 'low-power' });
    } catch {
        host.classList.add('scene-status', 'scene-status-error');
        host.textContent = '3D preview unavailable in this browser';
        return;
    }
    renderer.setPixelRatio(Math.min(window.devicePixelRatio || 1, 1.6));
    renderer.outputColorSpace = THREE.SRGBColorSpace;
    renderer.toneMapping = THREE.ACESFilmicToneMapping;
    renderer.toneMappingExposure = 1.15;
    renderer.domElement.setAttribute('role', 'img');
    renderer.domElement.setAttribute('aria-label', 'Cinematic harbor scene with a container ship at sea');
    host.appendChild(renderer.domElement);
    scene.add(new THREE.HemisphereLight(0x98d9f4, 0x07101c, 1.6));
    const sun = new THREE.DirectionalLight(0xffbd79, 3.3);
    sun.position.set(-7, 12, 5);
    scene.add(sun);
    const rim = new THREE.PointLight(0x12c5ef, reduced ? 24 : 0, 36);
    rim.position.set(7, 5, -1);
    scene.add(rim);
    const oceanGeo = new THREE.PlaneGeometry(180, 180, 78, 78);
    oceanGeo.rotateX(-Math.PI / 2);
    const pos = oceanGeo.attributes.position;
    const base = new Float32Array(pos.array);
    const ocean = new THREE.Mesh(oceanGeo, new THREE.MeshStandardMaterial({ color: 0x06304a, metalness: 0.64, roughness: 0.24, emissive: 0x03121c, emissiveIntensity: 0.5 }));
    ocean.position.y = -0.5;
    scene.add(ocean);
    const ship = new THREE.Group();
    ship.position.set(-0.4, 0.05, 0);
    ship.scale.setScalar(reduced ? 0.86 : 0.86);
    scene.add(ship);
    const hullShape = new THREE.Shape();
    hullShape.moveTo(-5, -0.05);
    hullShape.lineTo(-4.1, 0.58);
    hullShape.lineTo(3.8, 0.58);
    hullShape.lineTo(5, -0.05);
    hullShape.lineTo(4.35, -0.65);
    hullShape.lineTo(-4.25, -0.65);
    hullShape.closePath();
    const hullGeo = new THREE.ExtrudeGeometry(hullShape, { depth: 2.15, bevelEnabled: true, bevelSegments: 2, steps: 1, bevelSize: 0.08, bevelThickness: 0.08 });
    hullGeo.rotateX(Math.PI / 2);
    const hull = new THREE.Mesh(hullGeo, new THREE.MeshStandardMaterial({ color: 0x102b42, metalness: 0.72, roughness: 0.3 }));
    hull.position.y = -0.1;
    ship.add(hull);
    const waterline = new THREE.Mesh(new THREE.BoxGeometry(8.7, 0.08, 2.16), new THREE.MeshStandardMaterial({ color: 0xd05a42, metalness: 0.3, roughness: 0.5 }));
    waterline.position.set(-0.05, -0.45, 0);
    ship.add(waterline);
    const deck = new THREE.Mesh(new THREE.BoxGeometry(8.5, 0.18, 2.02), new THREE.MeshStandardMaterial({ color: 0x172f42, metalness: 0.48, roughness: 0.42 }));
    deck.position.set(-0.1, 0.58, 0);
    ship.add(deck);
    const palette = [0x173f5c, 0x1b526e, 0x9c572e, 0x244a5a, 0x73715c, 0x0e3854];
    for (let row = 0; row < 3; row++) {
        for (let col = 0; col < 10; col++) {
            const box = new THREE.Mesh(new THREE.BoxGeometry(0.76, 0.48, 0.78), new THREE.MeshStandardMaterial({ color: palette[(row * 13 + col * 7) % palette.length], metalness: 0.22, roughness: 0.65 }));
            box.position.set(-3.55 + col * 0.77, 0.94 + row * 0.51, row % 2 ? -0.4 : 0.4);
            ship.add(box);
            const ribs = new THREE.Mesh(new THREE.BoxGeometry(0.018, 0.48 * 0.78, 0.792), new THREE.MeshStandardMaterial({ color: 0x9db0b2, metalness: 0.45, roughness: 0.5 }));
            for (let k = 0; k < 4; k++) {
                const line = ribs.clone();
                line.position.set(box.position.x - 0.27 + k * 0.18, box.position.y, box.position.z);
                ship.add(line);
            }
        }
    }
    const bridge = new THREE.Group();
    const baseBridge = new THREE.Mesh(new THREE.BoxGeometry(1.2, 1.15, 1.25), new THREE.MeshStandardMaterial({ color: 0xe3e7df, metalness: 0.2, roughness: 0.52 }));
    baseBridge.position.y = 1.14;
    bridge.add(baseBridge);
    const windows = new THREE.Mesh(new THREE.BoxGeometry(1.22, 0.25, 1.27), new THREE.MeshStandardMaterial({ color: 0x133d56, metalness: 0.55, roughness: 0.22, emissive: 0x06243a }));
    windows.position.y = 1.46;
    bridge.add(windows);
    bridge.position.set(3.05, 0, 0);
    ship.add(bridge);
    const mast = new THREE.Mesh(new THREE.CylinderGeometry(0.035, 0.05, 1.3, 8), new THREE.MeshStandardMaterial({ color: 0xd5d5c7, metalness: 0.55 }));
    mast.position.set(3.22, 2.2, 0);
    ship.add(mast);
    const light = new THREE.PointLight(0xffb858, 4, 7);
    light.position.set(3.2, 1.95, 0.35);
    ship.add(light);
    const wakeMat = new THREE.MeshBasicMaterial({ color: 0x62c7d5, transparent: true, opacity: 0.22, side: THREE.DoubleSide });
    for (let i = 0; i < 7; i++) {
        const wake = new THREE.Mesh(new THREE.TorusGeometry(1.4 + i * 0.52, 0.012, 4, 80), wakeMat);
        wake.rotation.x = Math.PI / 2;
        wake.scale.set(2.3, 1, 0.36);
        wake.position.set(-4.3, -0.36, 0);
        wake.userData.phase = i * 0.8;
        scene.add(wake);
    }
    for (let i = 0; i < 3; i++) {
        const s = new THREE.Group();
        const b = new THREE.Mesh(new THREE.BoxGeometry(2.3, 0.48, 0.6), new THREE.MeshStandardMaterial({ color: 0x18354a, roughness: 0.8 }));
        s.add(b);
        const c = new THREE.Mesh(new THREE.BoxGeometry(0.45, 0.8, 0.5), new THREE.MeshStandardMaterial({ color: 0x82929a }));
        c.position.set(0.75, 0.55, 0);
        s.add(c);
        s.position.set(-10 + i * 10, 0.15, -12 - i * 6);
        scene.add(s);
    }
    const starsGeo = new THREE.BufferGeometry();
    const starPts = new Float32Array(450 * 3);
    for (let i = 0; i < 450; i++) {
        starPts[i * 3] = (Math.random() - 0.5) * 75;
        starPts[i * 3 + 1] = 3 + Math.random() * 24;
        starPts[i * 3 + 2] = -25 - Math.random() * 65;
    }
    starsGeo.setAttribute('position', new THREE.BufferAttribute(starPts, 3));
    const stars = new THREE.Points(starsGeo, new THREE.PointsMaterial({ color: 0xa2d9e8, size: 0.075, transparent: true, opacity: 0.72 }));
    scene.add(stars);
    let pointerX = 0;
    let pointerY = 0;
    const onPointer = (e) => {
        const r = host.getBoundingClientRect();
        pointerX = (e.clientX - r.left) / r.width - 0.5;
        pointerY = (e.clientY - r.top) / r.height - 0.5;
    };
    host.addEventListener('pointermove', onPointer);
    const introStart = performance.now();
    let raf = 0;
    const start = performance.now();
    const render = (now) => {
        if (!reduced) {
            raf = requestAnimationFrame(render);
        }
        const t = reduced ? 0 : (now - start) * 0.001;
        if (!reduced) {
            const it = Math.min(1, (now - introStart) / 2200);
            const et = easeOutCubic(it);
            ship.scale.setScalar(0.86 + (1 - 0.86) * et);
            const ct = Math.min(1, (now - introStart) / 3200);
            camera.position.z = 22 + (19 - 22) * easeSineOut(ct);
            const rt = Math.min(1, Math.max(0, (now - introStart - 250) / 2200));
            rim.intensity = 5 * easeOutCubic(rt);
        }
        const arr = oceanGeo.attributes.position.array;
        for (let i = 0; i < pos.count; i++) {
            const x = base[i * 3];
            const z = base[i * 3 + 2];
            arr[i * 3 + 1] = Math.sin(x * 0.23 + t * 1.15) * 0.055 + Math.sin(z * 0.31 - t * 0.8) * 0.04 + Math.sin((x + z) * 0.12 + t * 0.5) * 0.045;
        }
        oceanGeo.attributes.position.needsUpdate = true;
        oceanGeo.computeVertexNormals();
        ship.position.y = 0.04 + Math.sin(t * 1.2) * 0.045;
        ship.rotation.z = Math.sin(t * 0.55) * 0.008;
        ship.rotation.y = Math.sin(t * 0.18) * 0.035;
        camera.position.x += (pointerX * 1.7 - camera.position.x) * 0.015;
        camera.position.y += (7 + pointerY * 0.45 - camera.position.y) * 0.015;
        camera.lookAt(0, 0.6, 0);
        stars.rotation.y = t * 0.0015;
        scene.children.forEach((o) => {
            if (o.userData && o.userData.phase !== undefined) {
                o.scale.x = 2.1 + Math.sin(t + o.userData.phase) * 0.14;
            }
        });
        renderer.render(scene, camera);
    };
    raf = requestAnimationFrame(render);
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
    window.addEventListener('pagehide', () => {
        cancelAnimationFrame(raf);
        observer.disconnect();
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
