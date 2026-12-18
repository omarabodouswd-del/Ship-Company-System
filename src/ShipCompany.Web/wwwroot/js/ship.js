import * as THREE from '/lib/three/three.module.min.js';

export function startShip(host) {
    if (!host) {
        return null;
    }

    let renderer;
    try {
        renderer = new THREE.WebGLRenderer({ antialias: true, alpha: true });
    } catch (error) {
        host.classList.add('scene-fallback');
        host.textContent = '3D vessel model requires a WebGL-capable browser.';
        return null;
    }

    const reducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    renderer.setPixelRatio(Math.min(window.devicePixelRatio || 1, 2));
    renderer.setSize(host.clientWidth || 900, host.clientHeight || 340);
    host.appendChild(renderer.domElement);

    const scene = new THREE.Scene();
    scene.fog = new THREE.Fog(0x04101d, 14, 30);

    const camera = new THREE.PerspectiveCamera(42, (host.clientWidth || 900) / (host.clientHeight || 340), 0.1, 60);
    camera.position.set(6.4, 3.6, 7.6);
    camera.lookAt(0, 0.4, 0);

    const ambient = new THREE.AmbientLight(0x88ccff, 1.15);
    scene.add(ambient);
    const key = new THREE.DirectionalLight(0xbfe9ff, 1.25);
    key.position.set(6, 9, 5);
    scene.add(key);
    const rim = new THREE.DirectionalLight(0x00f0ff, 0.5);
    rim.position.set(-7, 3, -6);
    scene.add(rim);

    const waterGeo = new THREE.PlaneGeometry(36, 22, 48, 30);
    const water = new THREE.Mesh(waterGeo, new THREE.MeshPhongMaterial({ color: 0x06263f, emissive: 0x031422, shininess: 60, specular: 0x2b6f86 }));
    water.rotation.x = -Math.PI / 2;
    water.position.y = -0.62;
    scene.add(water);
    const waterBase = Float32Array.from(waterGeo.attributes.position.array);

    const ship = new THREE.Group();
    scene.add(ship);

    const hullMat = new THREE.MeshPhongMaterial({ color: 0x123a55, shininess: 24 });
    const hullDark = new THREE.MeshPhongMaterial({ color: 0x0b2436, shininess: 18 });
    const stripeMat = new THREE.MeshPhongMaterial({ color: 0xf59e0b, shininess: 30 });
    const deckMat = new THREE.MeshPhongMaterial({ color: 0x2b4a63, shininess: 14 });
    const whiteMat = new THREE.MeshPhongMaterial({ color: 0xd7e3ee, shininess: 40 });
    const windowMat = new THREE.MeshPhongMaterial({ color: 0x0a1a2a, emissive: 0x00f0ff, emissiveIntensity: 0.22, shininess: 90 });

    const hull = new THREE.Mesh(new THREE.BoxGeometry(6.6, 1, 1.7), hullMat);
    hull.position.y = -0.02;
    ship.add(hull);
    const bow = new THREE.Mesh(new THREE.CylinderGeometry(0.86, 0.86, 1.6, 24, 1, false, 0, Math.PI), hullMat);
    bow.rotation.z = -Math.PI / 2;
    bow.rotation.y = Math.PI / 2;
    bow.position.set(3.3, -0.02, 0);
    ship.add(bow);
    const stern = new THREE.Mesh(new THREE.BoxGeometry(0.7, 1, 1.7), hullDark);
    stern.position.set(-3.55, -0.02, 0);
    ship.add(stern);
    const bootTop = new THREE.Mesh(new THREE.BoxGeometry(6.9, 0.16, 1.78), stripeMat);
    bootTop.position.y = -0.52;
    ship.add(bootTop);
    const deck = new THREE.Mesh(new THREE.BoxGeometry(6.3, 0.12, 1.5), deckMat);
    deck.position.y = 0.56;
    ship.add(deck);

    const containerColors = [0x0e7490, 0xf59e0b, 0x94a3b8, 0xb45309, 0x164e63, 0x34d399];
    const containerGeo = new THREE.BoxGeometry(0.62, 0.34, 0.52);
    for (let row = 0; row < 4; row += 1) {
        for (let col = 0; col < 5; col += 1) {
            for (let level = 0; level < (col % 3 === 0 ? 2 : 3); level += 1) {
                const mat = new THREE.MeshPhongMaterial({ color: containerColors[(row * 5 + col * 2 + level) % containerColors.length], shininess: 26 });
                const box = new THREE.Mesh(containerGeo, mat);
                box.position.set(-1.9 + col * 0.72, 0.82 + level * 0.36, -0.42 + row * 0.28);
                ship.add(box);
            }
        }
    }

    const bridgeBase = new THREE.Mesh(new THREE.BoxGeometry(1.15, 0.62, 1.42), whiteMat);
    bridgeBase.position.set(-2.72, 0.93, 0);
    ship.add(bridgeBase);
    const bridgeMid = new THREE.Mesh(new THREE.BoxGeometry(0.92, 0.5, 1.2), whiteMat);
    bridgeMid.position.set(-2.72, 1.48, 0);
    ship.add(bridgeMid);
    const bridgeTop = new THREE.Mesh(new THREE.BoxGeometry(0.68, 0.4, 1), whiteMat);
    bridgeTop.position.set(-2.72, 1.92, 0);
    ship.add(bridgeTop);
    const windows = new THREE.Mesh(new THREE.BoxGeometry(0.7, 0.12, 1.02), windowMat);
    windows.position.set(-2.72, 1.98, 0);
    ship.add(windows);

    const funnel = new THREE.Mesh(new THREE.CylinderGeometry(0.22, 0.28, 0.85, 18), hullDark);
    funnel.position.set(-3.16, 2.35, 0);
    ship.add(funnel);
    const funnelBand = new THREE.Mesh(new THREE.CylinderGeometry(0.235, 0.245, 0.16, 18), stripeMat);
    funnelBand.position.set(-3.16, 2.52, 0);
    ship.add(funnelBand);
    const mast = new THREE.Mesh(new THREE.CylinderGeometry(0.035, 0.045, 1.15, 10), whiteMat);
    mast.position.set(-2.3, 2.5, 0);
    ship.add(mast);
    const mastArm = new THREE.Mesh(new THREE.BoxGeometry(0.5, 0.04, 0.04), whiteMat);
    mastArm.position.set(-2.3, 2.82, 0);
    ship.add(mastArm);

    const wakeMat = new THREE.MeshBasicMaterial({ color: 0x9ff3ff, transparent: true, opacity: 0.16 });
    for (let side = -1; side <= 1; side += 2) {
        const wake = new THREE.Mesh(new THREE.PlaneGeometry(5.4, 0.34), wakeMat);
        wake.rotation.x = -Math.PI / 2;
        wake.position.set(-4.4, -0.58, side * 1.15);
        wake.rotation.z = side * 0.12;
        scene.add(wake);
    }

    const state = { yaw: -0.42, pitch: 0.12, auto: !reducedMotion, dragging: false, lastX: 0, lastY: 0, distance: 1 };

    const applyCamera = () => {
        const base = 11.2 * state.distance;
        camera.position.set(Math.sin(state.yaw) * Math.cos(state.pitch) * base * 0.72, 3.6 + state.pitch * 3.2, Math.cos(state.yaw) * Math.cos(state.pitch) * base * 0.72);
        camera.lookAt(0, 0.55, 0);
    };
    applyCamera();

    const onPointerDown = (event) => {
        state.dragging = true;
        state.auto = false;
        state.lastX = event.clientX;
        state.lastY = event.clientY;
        renderer.domElement.setPointerCapture(event.pointerId);
    };
    const onPointerMove = (event) => {
        if (!state.dragging) {
            return;
        }
        state.yaw -= (event.clientX - state.lastX) * 0.006;
        state.pitch = Math.min(0.5, Math.max(-0.18, state.pitch + (event.clientY - state.lastY) * 0.004));
        state.lastX = event.clientX;
        state.lastY = event.clientY;
        applyCamera();
    };
    const onPointerUp = (event) => {
        state.dragging = false;
        renderer.domElement.releasePointerCapture(event.pointerId);
    };
    const onWheel = (event) => {
        event.preventDefault();
        state.distance = Math.min(1.5, Math.max(0.62, state.distance + event.deltaY * 0.0009));
        applyCamera();
    };

    renderer.domElement.addEventListener('pointerdown', onPointerDown);
    renderer.domElement.addEventListener('pointermove', onPointerMove);
    renderer.domElement.addEventListener('pointerup', onPointerUp);
    renderer.domElement.addEventListener('pointercancel', onPointerUp);
    renderer.domElement.addEventListener('wheel', onWheel, { passive: false });

    const onResize = () => {
        const width = host.clientWidth || 900;
        const height = host.clientHeight || 340;
        renderer.setSize(width, height);
        camera.aspect = width / height;
        camera.updateProjectionMatrix();
    };
    window.addEventListener('resize', onResize);

    const waterPos = waterGeo.attributes.position;
    let frame = 0;
    let rafId = 0;
    const animate = (time) => {
        frame = time * 0.001;
        if (!reducedMotion) {
            for (let i = 0; i < waterPos.count; i += 1) {
                const x = waterBase[i * 3];
                const y = waterBase[i * 3 + 1];
                waterPos.array[i * 3 + 2] = Math.sin(x * 0.55 + frame * 1.1) * 0.07 + Math.cos(y * 0.7 + frame * 0.9) * 0.055;
            }
            waterPos.needsUpdate = true;
            ship.position.y = Math.sin(frame * 0.9) * 0.055;
            ship.rotation.z = Math.sin(frame * 0.7) * 0.016;
            if (state.auto) {
                state.yaw += 0.0016;
                applyCamera();
            }
        }
        renderer.render(scene, camera);
        rafId = window.requestAnimationFrame(animate);
    };
    rafId = window.requestAnimationFrame(animate);

    host.addEventListener('remove', () => {
        window.cancelAnimationFrame(rafId);
        window.removeEventListener('resize', onResize);
        renderer.domElement.removeEventListener('pointerdown', onPointerDown);
        renderer.domElement.removeEventListener('pointermove', onPointerMove);
        renderer.domElement.removeEventListener('pointerup', onPointerUp);
        renderer.domElement.removeEventListener('pointercancel', onPointerUp);
        renderer.domElement.removeEventListener('wheel', onWheel);
        scene.traverse((node) => {
            if (node.geometry) {
                node.geometry.dispose();
            }
            const mat = node.material;
            if (Array.isArray(mat)) {
                mat.forEach((m) => m.dispose());
            } else if (mat) {
                mat.dispose();
            }
        });
        renderer.dispose();
    });

    return { scene, ship };
}
