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
    hullShape.moveTo(-5.2, -0.12);
    hullShape.quadraticCurveTo(-5.05, 0.6, -3.95, 0.62);
    hullShape.lineTo(3.55, 0.62);
    hullShape.quadraticCurveTo(4.95, 0.52, 5.35, -0.34);
    hullShape.lineTo(4.55, -0.68);
    hullShape.lineTo(-4.35, -0.68);
    hullShape.closePath();
    const hullGeo = new THREE.ExtrudeGeometry(hullShape, { depth: 2.15, bevelEnabled: true, bevelSegments: 2, steps: 1, bevelSize: 0.08, bevelThickness: 0.08 });
    hullGeo.rotateX(Math.PI / 2);
    const hull = new THREE.Mesh(hullGeo, new THREE.MeshStandardMaterial({ color: 0x102b42, metalness: 0.72, roughness: 0.3 }));
    hull.position.y = -0.1;
    ship.add(hull);
    const waterline = new THREE.Mesh(new THREE.BoxGeometry(8.9, 0.08, 2.16), new THREE.MeshStandardMaterial({ color: 0xd05a42, metalness: 0.3, roughness: 0.5 }));
    waterline.position.set(-0.1, -0.45, 0);
    ship.add(waterline);
    const bootTop = new THREE.Mesh(new THREE.BoxGeometry(9.05, 0.16, 2.2), new THREE.MeshStandardMaterial({ color: 0x0a1c2c, metalness: 0.5, roughness: 0.55 }));
    bootTop.position.set(-0.1, -0.58, 0);
    ship.add(bootTop);
    const deck = new THREE.Mesh(new THREE.BoxGeometry(8.5, 0.18, 2.02), new THREE.MeshStandardMaterial({ color: 0x172f42, metalness: 0.48, roughness: 0.42 }));
    deck.position.set(-0.1, 0.58, 0);
    ship.add(deck);
    const palette = [0x173f5c, 0x1b526e, 0x9c572e, 0x244a5a, 0x73715c, 0x0e3854];
    const bays = [
        { x: -3.75, tiers: 3 }, { x: -2.95, tiers: 2 }, { x: -2.15, tiers: 3 }, { x: -1.35, tiers: 3 },
        { x: -0.55, tiers: 2 }, { x: 0.25, tiers: 3 }, { x: 1.05, tiers: 3 }, { x: 1.85, tiers: 2 }
    ];
    bays.forEach((bay, bayIndex) => {
        for (let tier = 0; tier < bay.tiers; tier += 1) {
            for (let col = 0; col < 2; col += 1) {
                const box = new THREE.Mesh(new THREE.BoxGeometry(0.76, 0.48, 0.86), new THREE.MeshStandardMaterial({ color: palette[(tier * 13 + bayIndex * 7 + col * 3) % palette.length], metalness: 0.22, roughness: 0.65 }));
                box.position.set(bay.x, 0.94 + tier * 0.51, col ? 0.46 : -0.46);
                ship.add(box);
            }
        }
    });
    const craneMetal = new THREE.MeshStandardMaterial({ color: 0x82929a, metalness: 0.55, roughness: 0.4 });
    const craneCab = new THREE.MeshStandardMaterial({ color: 0xd7c9a3, metalness: 0.3, roughness: 0.5 });
    [-2.55, 0.65].forEach((craneX) => {
        const pedestal = new THREE.Mesh(new THREE.CylinderGeometry(0.13, 0.18, 1.1, 10), craneMetal);
        pedestal.position.set(craneX, 1.22, 0);
        ship.add(pedestal);
        const cab = new THREE.Mesh(new THREE.BoxGeometry(0.52, 0.38, 0.52), craneCab);
        cab.position.set(craneX, 1.92, 0);
        ship.add(cab);
        const boom = new THREE.Mesh(new THREE.BoxGeometry(2.4, 0.12, 0.14), craneMetal);
        boom.position.set(craneX + 1.05, 2.35, 0);
        boom.rotation.z = -0.42;
        ship.add(boom);
    });
    const superstructure = new THREE.Group();
    const tier1 = new THREE.Mesh(new THREE.BoxGeometry(1.62, 0.72, 1.78), new THREE.MeshStandardMaterial({ color: 0xe3e7df, metalness: 0.2, roughness: 0.52 }));
    tier1.position.y = 1.05;
    superstructure.add(tier1);
    const tier2 = new THREE.Mesh(new THREE.BoxGeometry(1.42, 0.58, 1.58), new THREE.MeshStandardMaterial({ color: 0xdde3da, metalness: 0.22, roughness: 0.5 }));
    tier2.position.y = 1.72;
    superstructure.add(tier2);
    const bridgeDeck = new THREE.Mesh(new THREE.BoxGeometry(1.95, 0.5, 1.42), new THREE.MeshStandardMaterial({ color: 0xe3e7df, metalness: 0.2, roughness: 0.52 }));
    bridgeDeck.position.y = 2.24;
    superstructure.add(bridgeDeck);
    const windowMat = new THREE.MeshStandardMaterial({ color: 0x133d56, metalness: 0.55, roughness: 0.22, emissive: 0x06243a });
    const windowStrip = new THREE.Mesh(new THREE.BoxGeometry(1.98, 0.2, 1.45), windowMat);
    windowStrip.position.y = 2.36;
    superstructure.add(windowStrip);
    const midStrip = new THREE.Mesh(new THREE.BoxGeometry(1.45, 0.16, 1.61), windowMat);
    midStrip.position.y = 1.78;
    superstructure.add(midStrip);
    superstructure.position.set(3.28, 0, 0);
    ship.add(superstructure);
    const funnel = new THREE.Mesh(new THREE.CylinderGeometry(0.26, 0.32, 0.92, 12), new THREE.MeshStandardMaterial({ color: 0x22323e, metalness: 0.5, roughness: 0.45 }));
    funnel.position.set(2.42, 1.72, 0);
    ship.add(funnel);
    const funnelBand = new THREE.Mesh(new THREE.CylinderGeometry(0.275, 0.29, 0.22, 12), new THREE.MeshStandardMaterial({ color: 0xf59e0b, metalness: 0.35, roughness: 0.5 }));
    funnelBand.position.set(2.42, 1.98, 0);
    ship.add(funnelBand);
    const mast = new THREE.Mesh(new THREE.CylinderGeometry(0.035, 0.05, 1.35, 8), new THREE.MeshStandardMaterial({ color: 0xd5d5c7, metalness: 0.55 }));
    mast.position.set(3.55, 3.25, 0);
    ship.add(mast);
    const light = new THREE.PointLight(0xffb858, 4, 7);
    light.position.set(3.5, 2.85, 0.35);
    ship.add(light);
    const moon = new THREE.Mesh(new THREE.CircleGeometry(2.2, 40), new THREE.MeshBasicMaterial({ color: 0xd9edff, transparent: true, opacity: 0.9 }));
    moon.position.set(-17, 16, -50);
    scene.add(moon);
    const moonGlow = new THREE.Mesh(new THREE.CircleGeometry(5.4, 40), new THREE.MeshBasicMaterial({ color: 0x8fc6e8, transparent: true, opacity: 0.14 }));
    moonGlow.position.set(-17, 16, -50.4);
    scene.add(moonGlow);
    const moonPath = new THREE.Mesh(new THREE.PlaneGeometry(5.5, 48), new THREE.MeshBasicMaterial({ color: 0xbfe4f5, transparent: true, opacity: 0.07 }));
    moonPath.rotation.x = -Math.PI / 2;
    moonPath.position.set(-9, -0.3, -13);
    scene.add(moonPath);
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
