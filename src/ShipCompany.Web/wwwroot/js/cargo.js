import * as THREE from '../lib/three/three.module.min.js';

const CONTAINERS = [
    ['MSCU4100000', '20ft Standard', 28.2, 'AtPort'],
    ['CSNU5101371', '20ft Standard', 28.2, 'AtPort'],
    ['TGHU6102742', '20ft Standard', 28.2, 'AtPort'],
    ['CMAU7104113', '20ft Standard', 28.2, 'AtPort'],
    ['HLXU8105484', '20ft Standard', 28.2, 'AtPort'],
    ['EMCU4106855', '20ft Standard', 28.2, 'AtPort'],
    ['OOLU5108226', '20ft Standard', 28.2, 'AtPort'],
    ['ONEU6109597', '20ft Standard', 28.2, 'AtPort'],
    ['MSCU7110968', '20ft Standard', 28.2, 'AtPort'],
    ['CSNU8112339', '20ft Standard', 28.2, 'AtPort'],
    ['TGHU4113700', '20ft Standard', 28.2, 'AtPort'],
    ['CMAU5115071', '20ft Standard', 28.2, 'AtPort'],
    ['HLXU6116442', '20ft Standard', 28.2, 'AtPort'],
    ['EMCU7117813', '20ft Standard', 28.2, 'AtPort'],
    ['OOLU8119184', '20ft Standard', 28.2, 'AtPort'],
    ['ONEU4120555', '20ft Standard', 28.2, 'AtPort'],
    ['MSCU5121926', '20ft Standard', 28.2, 'AtPort'],
    ['CSNU6123297', '20ft Standard', 28.2, 'AtPort'],
    ['TGHU7124668', '20ft Standard', 28.2, 'AtPort'],
    ['CMAU8126039', '20ft Standard', 28.2, 'AtPort'],
    ['HLXU4127400', '20ft Standard', 28.2, 'AtPort'],
    ['EMCU5128771', '20ft Standard', 28.2, 'AtPort'],
    ['OOLU6130142', '20ft Standard', 28.2, 'InTransit'],
    ['ONEU7131513', '20ft Standard', 28.2, 'InTransit'],
    ['MSCU8132884', '20ft Standard', 28.2, 'InTransit'],
    ['CSNU4134255', '40ft Standard', 26.5, 'InTransit'],
    ['TGHU5135626', '40ft Standard', 26.5, 'InTransit'],
    ['CMAU6136997', '40ft Standard', 26.5, 'InTransit'],
    ['HLXU7138368', '40ft Standard', 26.5, 'InTransit'],
    ['EMCU8139739', '40ft Standard', 26.5, 'InTransit'],
    ['OOLU4141100', '40ft Standard', 26.5, 'InTransit'],
    ['ONEU5142471', '40ft Standard', 26.5, 'InTransit'],
    ['MSCU6143842', '40ft Standard', 26.5, 'InTransit'],
    ['CSNU7145213', '40ft Standard', 26.5, 'InTransit'],
    ['TGHU8146584', '40ft Standard', 26.5, 'Loading'],
    ['CMAU4147955', '40ft Standard', 26.5, 'Loading']
];

export function startCargo(host, onSelect) {
    if (!host || host.dataset.cargoReady === '1') {
        return;
    }
    host.dataset.cargoReady = '1';
    const reduced = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    const scene = new THREE.Scene();
    const camera = new THREE.PerspectiveCamera(45, 1, 0.1, 100);
    camera.position.set(4, 3.5, 5);
    let renderer;
    try {
        renderer = new THREE.WebGLRenderer({ antialias: true, alpha: true });
    } catch {
        host.classList.add('scene-status', 'scene-status-error');
        host.textContent = '3D preview unavailable in this browser';
        return;
    }
    renderer.setPixelRatio(Math.min(window.devicePixelRatio || 1, 2));
    renderer.outputColorSpace = THREE.SRGBColorSpace;
    renderer.toneMapping = THREE.ACESFilmicToneMapping;
    renderer.toneMappingExposure = 1.1;
    renderer.domElement.setAttribute('role', 'img');
    renderer.domElement.setAttribute('aria-label', 'Container yard scene with selectable cargo containers, preview data');
    host.appendChild(renderer.domElement);
    scene.add(new THREE.AmbientLight(0xffffff, 0.9));
    const key = new THREE.DirectionalLight(0x00f0ff, 1.2);
    key.position.set(4, 6, 4);
    scene.add(key);
    const hull = new THREE.Mesh(new THREE.BoxGeometry(5, 0.6, 2.2), new THREE.MeshStandardMaterial({ color: 0x0b2a4a, metalness: 0.6, roughness: 0.4 }));
    hull.position.y = 0.3;
    scene.add(hull);
    const colors = [0x00f0ff, 0xf59e0b, 0x2563eb, 0x10b981, 0xef4444, 0x8b5cf6];
    const boxes = [];
    const byNumber = new Map();
    CONTAINERS.forEach((c, i) => {
        const x = (i % 9) - 4;
        const z = Math.floor(i / 9) % 2 ? 0.55 : -0.55;
        const y = 0.85 + Math.floor(i / 18) * 0.55;
        const mesh = new THREE.Mesh(new THREE.BoxGeometry(0.85, 0.45, 0.9), new THREE.MeshStandardMaterial({ color: colors[i % colors.length], metalness: 0.3, roughness: 0.5 }));
        mesh.position.set(x, y, z);
        mesh.userData = { index: i };
        scene.add(mesh);
        boxes.push(mesh);
        byNumber.set(c[0], mesh);
    });
    const railMat = new THREE.MeshStandardMaterial({ color: 0x12324a, metalness: 0.5, roughness: 0.5 });
    [-1.14, 1.14].forEach((z) => {
        const wall = new THREE.Mesh(new THREE.BoxGeometry(5.3, 0.2, 0.12), railMat);
        wall.position.set(0, 0.72, z);
        scene.add(wall);
    });
    const gantryMat = new THREE.MeshStandardMaterial({ color: 0x2a4a5e, metalness: 0.5, roughness: 0.45 });
    [-1.7, 1.7].forEach((craneX) => {
        const beam = new THREE.Mesh(new THREE.BoxGeometry(0.16, 0.16, 2.7), gantryMat);
        beam.position.set(craneX, 2.62, 0);
        scene.add(beam);
        [-1.18, 1.18].forEach((z) => {
            const leg = new THREE.Mesh(new THREE.BoxGeometry(0.16, 1.9, 0.16), gantryMat);
            leg.position.set(craneX, 1.66, z);
            scene.add(leg);
        });
        const trolley = new THREE.Mesh(new THREE.BoxGeometry(0.36, 0.22, 0.36), new THREE.MeshStandardMaterial({ color: 0xf59e0b, metalness: 0.35, roughness: 0.5 }));
        trolley.position.set(craneX, 2.42, 0.3);
        scene.add(trolley);
    });
    const showInfo = (index) => {
        if (!onSelect) {
            return;
        }
        const row = CONTAINERS[index];
        onSelect({ code: row[0], type: row[1], maxWeight: row[2], status: row[3], index: index });
    };
    const ray = new THREE.Raycaster();
    const mouse = new THREE.Vector2();
    const inspect = (e) => {
        const r = renderer.domElement.getBoundingClientRect();
        mouse.x = ((e.clientX - r.left) / r.width) * 2 - 1;
        mouse.y = -((e.clientY - r.top) / r.height) * 2 + 1;
        ray.setFromCamera(mouse, camera);
        const hit = ray.intersectObjects(boxes, false)[0];
        if (!hit) {
            return;
        }
        const target = hit.object;
        boxes.forEach((b) => {
            b.material.emissive.set(b === target ? 0xf59e0b : 0x000000);
            b.material.color.set(b === target ? 0xffffff : colors[b.userData.index % colors.length]);
        });
        showInfo(target.userData.index);
    };
    renderer.domElement.addEventListener('click', inspect);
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
    let raf = 0;
    const tick = () => {
        if (!reduced) {
            raf = requestAnimationFrame(tick);
            scene.rotation.y += 0.003;
        }
        renderer.render(scene, camera);
    };
    tick();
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
