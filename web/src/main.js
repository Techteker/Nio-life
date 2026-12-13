import * as THREE from 'three';
import './style.css';

const app = document.querySelector('#app');
const loading = document.querySelector('#loading');
const hud = document.querySelector('#hud');
const toast = document.querySelector('#toast');
const scene = new THREE.Scene();
scene.background = new THREE.Color('#a9dff5');
scene.fog = new THREE.Fog('#a9dff5', 45, 170);

const camera = new THREE.PerspectiveCamera(62, innerWidth / innerHeight, 0.1, 300);
const renderer = new THREE.WebGLRenderer({ antialias: true, powerPreference: 'high-performance' });
renderer.setPixelRatio(Math.min(devicePixelRatio, 1.75));
renderer.setSize(innerWidth, innerHeight);
renderer.shadowMap.enabled = true;
renderer.shadowMap.type = THREE.PCFSoftShadowMap;
renderer.outputColorSpace = THREE.SRGBColorSpace;
renderer.toneMapping = THREE.ACESFilmicToneMapping;
renderer.toneMappingExposure = 1.1;
app.prepend(renderer.domElement);

scene.add(new THREE.HemisphereLight(0xe9f8ff, 0x809a82, 2.1));
const sun = new THREE.DirectionalLight(0xfff1d7, 2.8);
sun.position.set(-35, 55, 25); sun.castShadow = true;
sun.shadow.mapSize.set(2048, 2048); sun.shadow.camera.left = -65; sun.shadow.camera.right = 65; sun.shadow.camera.top = 65; sun.shadow.camera.bottom = -65;
scene.add(sun);

const mat = (color, roughness=0.9) => new THREE.MeshStandardMaterial({ color, roughness });
const groundMat = mat('#91cda2'), roadMat = mat('#626e7b'), lineMat = mat('#e7e9df');
const ground = new THREE.Mesh(new THREE.PlaneGeometry(260,260), groundMat); ground.rotation.x=-Math.PI/2; ground.receiveShadow=true; scene.add(ground);
function box(w,h,d,x,y,z,material,shadow=true){const m=new THREE.Mesh(new THREE.BoxGeometry(w,h,d),material);m.position.set(x,y,z);m.castShadow=shadow;m.receiveShadow=true;scene.add(m);return m;}
box(15,.12,180,0,.03,0,roadMat); box(180,.12,15,0,.035,0,roadMat);
for(let i=-80;i<=80;i+=8){box(.12,.025,1.8,0,.11,i,lineMat,false);box(1.8,.025,.12,i,.11,0,lineMat,false);}
const buildingColors=['#f4c9d8','#c8d9f6','#e7e4fb','#c6e8df','#f6dfb7','#d5e7f7'];
for(let x=-55;x<=55;x+=14){for(let z=-55;z<=55;z+=14){if(Math.abs(x)<13||Math.abs(z)<13)continue;const h=5+Math.random()*17,w=6+Math.random()*3;const b=box(w,h,7,x,h/2,z,mat(buildingColors[Math.floor(Math.random()*buildingColors.length)]));const roof=box(w*.35,.4,7.05,x,h+.2,z,mat('#f8fbff'),false);roof.castShadow=false;for(let yy=2;yy<h-1;yy+=2.6){for(let xx=-w/2+1;xx<w/2;xx+=2){box(.8,1,.08,x+xx,yy,z+3.56,mat('#8bc9df'),false);}}}}
const treeMat=mat('#4c9b72'), trunkMat=mat('#8b684e');
for(let i=0;i<75;i++){const x=(Math.random()-.5)*145,z=(Math.random()-.5)*145;if(Math.abs(x)<11||Math.abs(z)<11)continue;const trunk=new THREE.Mesh(new THREE.CylinderGeometry(.22,.35,2,7),trunkMat);trunk.position.set(x,1,z);trunk.castShadow=true;scene.add(trunk);const crown=new THREE.Mesh(new THREE.IcosahedronGeometry(1.5+Math.random(),1),treeMat);crown.position.set(x,3,z);crown.castShadow=true;scene.add(crown);}
const player=new THREE.Group();scene.add(player);
const skin=mat('#f3c9ae'), hair=mat('#ed8ec3'), dress=mat('#73c7a3'), accent=mat('#fff0fa'), dark=mat('#554e70');
const body=new THREE.Mesh(new THREE.CapsuleGeometry(.48,.85,5,10),dress);body.position.y=1.05;body.castShadow=true;player.add(body);
const head=new THREE.Mesh(new THREE.SphereGeometry(.43,16,12),skin);head.position.y=2;head.castShadow=true;player.add(head);
const hairCap=new THREE.Mesh(new THREE.SphereGeometry(.46,16,10,0,Math.PI*2,0,Math.PI*.62),hair);hairCap.position.set(0,2.12,-.06);player.add(hairCap);
for(const side of [-1,1]){const ear=new THREE.Mesh(new THREE.ConeGeometry(.14,.42,5),hair);ear.position.set(side*.27,2.48,0);ear.rotation.z=side*-.22;player.add(ear);}
const eyeMat=mat('#55405d');for(const side of [-1,1]){const eye=new THREE.Mesh(new THREE.SphereGeometry(.045,8,8),eyeMat);eye.position.set(side*.15,2.02,.38);player.add(eye);}
const tail=new THREE.Mesh(new THREE.TorusGeometry(.32,.09,8,16,Math.PI),hair);tail.position.set(0,.75,-.55);tail.rotation.x=Math.PI/2;player.add(tail);
player.position.set(0,0,5);
const keys={};let yaw=0,pitch=.18,locked=false,started=false,paused=false,form=0,velocityY=0,onGround=true;
const clock=new THREE.Clock();
function say(t){toast.textContent=t;toast.classList.add('show');clearTimeout(say.timer);say.timer=setTimeout(()=>toast.classList.remove('show'),1800);}
function setForm(n){form=n;document.querySelectorAll('.form').forEach(b=>b.classList.toggle('active',Number(b.dataset.form)===n));const names=['Human form · Explorer','Snake form · Stealth crawl','Dragon form · Sky dash'];document.querySelector('#form-description').textContent=names[n];body.material=n===1?mat('#a5d5a4'):n===2?mat('#e9a0a9'):dress;head.material=n===1?mat('#b9dcae'):skin;tail.visible=n!==0;say(names[n]);}
document.querySelectorAll('.form').forEach(b=>b.addEventListener('click',()=>setForm(Number(b.dataset.form))));
addEventListener('keydown',e=>{keys[e.code]=true;if(['Space','ArrowUp','ArrowDown'].includes(e.code))e.preventDefault();if(e.code==='Digit1')setForm(0);if(e.code==='Digit2')setForm(1);if(e.code==='Digit3')setForm(2);if(e.code==='Space'&&onGround&&started&&!paused){velocityY=8.5;onGround=false;}});
addEventListener('keyup',e=>keys[e.code]=false);
renderer.domElement.addEventListener('click',()=>{if(started&&!paused&&!locked)renderer.domElement.requestPointerLock?.();});
document.addEventListener('pointerlockchange',()=>{locked=document.pointerLockElement===renderer.domElement;});
document.addEventListener('mousemove',e=>{if(!locked||paused)return;yaw-=e.movementX*.0022;pitch=THREE.MathUtils.clamp(pitch-e.movementY*.0016,-.15,.65);});
document.querySelector('#start-btn').addEventListener('click',()=>{started=true;document.querySelector('#start-overlay').classList.add('gone');renderer.domElement.requestPointerLock?.();say('Welcome to Neo City, Astra!');});
document.querySelector('#pause-btn').addEventListener('click',()=>{paused=!paused;document.querySelector('#pause-btn').textContent=paused?'▶':'Ⅱ';if(paused)document.exitPointerLock?.();else renderer.domElement.requestPointerLock?.();});
const cameraOffset=new THREE.Vector3(0,4.2,8.5);
function animate(){requestAnimationFrame(animate);const dt=Math.min(clock.getDelta(),.04);if(started&&!paused){const forward=new THREE.Vector3(-Math.sin(yaw),0,-Math.cos(yaw));const right=new THREE.Vector3(Math.cos(yaw),0,-Math.sin(yaw));const dir=new THREE.Vector3();if(keys.KeyW)dir.add(forward);if(keys.KeyS)dir.sub(forward);if(keys.KeyD)dir.add(right);if(keys.KeyA)dir.sub(right);if(dir.lengthSq()>0){dir.normalize();const speed=(keys.ShiftLeft||keys.ShiftRight?10:5.4)*(form===1?.58:form===2?1.55:1);player.position.addScaledVector(dir,speed*dt);player.rotation.y=Math.atan2(dir.x,dir.z);}velocityY-=20*dt;player.position.y+=velocityY*dt;if(player.position.y<=0){player.position.y=0;velocityY=0;onGround=true;}camera.position.copy(player.position).add(new THREE.Vector3(Math.sin(yaw)*cameraOffset.z, cameraOffset.y+pitch*4,Math.cos(yaw)*cameraOffset.z));camera.lookAt(player.position.x,player.position.y+1.4,player.position.z);document.querySelector('#coords').textContent='X '+player.position.x.toFixed(0)+' · Z '+player.position.z.toFixed(0);}else if(!started){camera.position.set(13,12,19);camera.lookAt(0,0,0);}renderer.render(scene,camera);}
animate();
addEventListener('resize',()=>{camera.aspect=innerWidth/innerHeight;camera.updateProjectionMatrix();renderer.setSize(innerWidth,innerHeight);renderer.setPixelRatio(Math.min(devicePixelRatio,1.75));});
loading.classList.add('hidden');hud.classList.remove('hidden');
