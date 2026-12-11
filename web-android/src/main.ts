import './style.css';
import Matter from 'matter-js';

const { Engine, Bodies, Body, Composite, Constraint, Vector, Events } = Matter;
const canvas = document.querySelector<HTMLCanvasElement>('#world')!;
const ctx = canvas.getContext('2d')!;
const flipLabel = document.querySelector<HTMLElement>('#flipCount')!;
const hint = document.querySelector<HTMLElement>('#hint')!;
const engine = Engine.create({ gravity: { x: 0, y: 1.05, scale: 0.001 } });
engine.positionIterations = 8; engine.velocityIterations = 7;
const world = engine.world;
let w = innerWidth, h = innerHeight, dpr = Math.min(devicePixelRatio || 1, 2);
let cameraX = 0, cameraY = 0, timeScale = 1, flipDegrees = 0, flips = 0, lastAngle = 0;
let grabbing = false, grabHeld = false, tucked = false, steer = 0, soundCtx: AudioContext | null = null;
let rag: { head: Matter.Body; torso: Matter.Body; leftArm: Matter.Body; rightArm: Matter.Body; leftLeg: Matter.Body; rightLeg: Matter.Body } | null = null;
let grabLinks: Matter.Constraint[] = [];
const bars: Matter.Body[] = [];

function resize(){w=innerWidth;h=innerHeight;dpr=Math.min(devicePixelRatio||1,2);canvas.width=Math.floor(w*dpr);canvas.height=Math.floor(h*dpr);canvas.style.width=w+'px';canvas.style.height=h+'px';ctx.setTransform(dpr,0,0,dpr,0,0);}
addEventListener('resize',resize);resize();
function tone(freq=440,duration=.08,type:OscillatorType='sine'){try{soundCtx??=new AudioContext();const o=soundCtx.createOscillator(),g=soundCtx.createGain();o.type=type;o.frequency.value=freq;g.gain.setValueAtTime(.055,soundCtx.currentTime);g.gain.exponentialRampToValueAtTime(.001,soundCtx.currentTime+duration);o.connect(g);g.connect(soundCtx.destination);o.start();o.stop(soundCtx.currentTime+duration);}catch{}}
function addBar(x:number,y:number,width=150,angle=0){const b=Bodies.rectangle(x,y,width,12,{isStatic:true,angle,friction:.8,restitution:.15,render:{fillStyle:'#f5b84f'}});Composite.add(world,b);bars.push(b);}
function addRopeBar(x:number,y:number){const ropeA=Bodies.rectangle(x-55,y-70,5,130,{isStatic:true,render:{fillStyle:'#8293aa'}}),ropeB=Bodies.rectangle(x+55,y-70,5,130,{isStatic:true,render:{fillStyle:'#8293aa'}}),bar=Bodies.rectangle(x,y,125,10,{friction:.8,render:{fillStyle:'#65e6c2'}});Composite.add(world,[ropeA,ropeB,bar,Constraint.create({bodyA:ropeA,pointA:{x:0,y:-60},bodyB:bar,pointB:{x:-55,y:0},length:75,stiffness:.95}),Constraint.create({bodyA:ropeB,pointA:{x:0,y:-60},bodyB:bar,pointB:{x:55,y:0},length:75,stiffness:.95})]);bars.push(bar);}
function makeRagdoll(x:number,y:number){
 const group=Body.nextGroup(true),common={collisionFilter:{group},friction:.65,restitution:.02};
 const head=Bodies.circle(x,y-66,17,{...common,density:.0012,render:{fillStyle:'#ffd5b5'}});
 const torso=Bodies.rectangle(x,y-20,28,64,{...common,density:.002,render:{fillStyle:'#55a6ff'}});
 const leftArm=Bodies.rectangle(x-29,y-20,13,48,{...common,density:.0008,render:{fillStyle:'#ffca70'}});
 const rightArm=Bodies.rectangle(x+29,y-20,13,48,{...common,density:.0008,render:{fillStyle:'#ffca70'}});
 const leftLeg=Bodies.rectangle(x-10,y+39,15,48,{...common,density:.001,render:{fillStyle:'#9b8cff'}});
 const rightLeg=Bodies.rectangle(x+10,y+39,15,48,{...common,density:.001,render:{fillStyle:'#9b8cff'}});
 const pin=(a:Matter.Body,b:Matter.Body,pa:Matter.Vector,pb:Matter.Vector)=>Constraint.create({bodyA:a,bodyB:b,pointA:pa,pointB:pb,length:0,stiffness:.82,damping:.16});
 const joints=[pin(head,torso,{x:0,y:16},{x:0,y:-29}),pin(leftArm,torso,{x:0,y:-20},{x:-14,y:-22}),pin(rightArm,torso,{x:0,y:-20},{x:14,y:-22}),pin(leftLeg,torso,{x:0,y:-22},{x:-8,y:30}),pin(rightLeg,torso,{x:0,y:-22},{x:8,y:30})];
 Composite.add(world,[head,torso,leftArm,rightArm,leftLeg,rightLeg,...joints]);rag={head,torso,leftArm,rightArm,leftLeg,rightLeg};lastAngle=torso.angle;
}
function reset(){Composite.clear(world,false);Engine.clear(engine);bars.length=0;grabLinks=[];grabbing=false;flipDegrees=0;flips=0;flipLabel.textContent='0';engine.gravity.y=1.05;timeScale=1;
 const floor=Bodies.rectangle(1100,650,2600,60,{isStatic:true,render:{fillStyle:'#29364b'}}),wallL=Bodies.rectangle(-40,300,50,900,{isStatic:true}),wallR=Bodies.rectangle(2400,300,50,900,{isStatic:true});
 const mat=Bodies.rectangle(420,615,250,18,{isStatic:true,restitution:.08,render:{fillStyle:'#4d6c91'}}),trampoline=Bodies.rectangle(980,610,180,16,{isStatic:true,restitution:1.35,render:{fillStyle:'#ff6d8d'}});
 Composite.add(world,[floor,wallL,wallR,mat,trampoline]);addBar(320,340);addBar(690,280,155);addRopeBar(1150,310);addBar(1550,360,170,-.15);addRopeBar(1900,270);makeRagdoll(245,420);cameraX=0;cameraY=0;tone(520,.09);}
reset();
function release(){for(const c of grabLinks)Composite.remove(world,c);grabLinks=[];grabbing=false;tone(260,.12,'triangle');}
function nearestBar(hand:Matter.Body){let best:Matter.Body|null=null,dist=100;for(const b of bars){const d=Vector.magnitude(Vector.sub(hand.position,b.position));if(d<dist){dist=d;best=b;}}return best;}
function grab(){if(!rag)return;let attached=0;for(const hand of [rag.leftArm,rag.rightArm]){const bar=nearestBar(hand);if(bar&&Vector.magnitude(Vector.sub(hand.position,bar.position))<155){const link=Constraint.create({bodyA:hand,bodyB:bar,pointA:{x:0,y:-20},pointB:{x:Math.max(-bar.bounds.max.x+bar.position.x,Math.min(bar.bounds.max.x-bar.position.x,hand.position.x-bar.position.x)),y:0},length:0,stiffness:.92,damping:.12});grabLinks.push(link);Composite.add(world,link);attached++;}}if(attached){grabbing=true;tone(740,.1);hint.textContent='Держишься! Отпусти GRAB для полёта';}else hint.textContent='Подлети ближе к перекладине';}
function control(name:string,down:boolean){if(name==='left')steer=down?-1:(steer===-1?0:steer);if(name==='right')steer=down?1:(steer===1?0:steer);if(name==='tuck')tucked=down;if(name==='slow')timeScale=down?.28:1;if(name==='grab'){if(down){grabHeld=true;grab();}else{grabHeld=false;release();}}if(name==='restart'&&down)reset();}
document.querySelectorAll<HTMLButtonElement>('[data-control]').forEach(btn=>{const name=btn.dataset.control!;const down=(e:Event)=>{e.preventDefault();btn.classList.add('active');control(name,true);};const up=(e:Event)=>{e.preventDefault();btn.classList.remove('active');control(name,false);};btn.addEventListener('pointerdown',down);btn.addEventListener('pointerup',up);btn.addEventListener('pointercancel',up);btn.addEventListener('pointerleave',up);});
Events.on(engine,'collisionStart',event=>{for(const pair of event.pairs){if(pair.bodyA.restitution>.8||pair.bodyB.restitution>.8){tone(190,.16,'square');hint.textContent='БАТУТ! Лови момент для сальто';}}});
function drawBody(b:Matter.Body,color:string){ctx.save();ctx.translate(b.position.x-cameraX,b.position.y-cameraY);ctx.rotate(b.angle);ctx.fillStyle=color;ctx.shadowColor='#0005';ctx.shadowBlur=8;if(b.circleRadius){ctx.beginPath();ctx.arc(0,0,b.circleRadius,0,Math.PI*2);ctx.fill();}else{const bw=b.bounds.max.x-b.bounds.min.x,bh=b.bounds.max.y-b.bounds.min.y;ctx.beginPath();ctx.roundRect(-bw/2,-bh/2,bw,bh,7);ctx.fill();}ctx.restore();}
function draw(){ctx.clearRect(0,0,w,h);const sky=ctx.createLinearGradient(0,0,0,h);sky.addColorStop(0,'#111a2b');sky.addColorStop(1,'#202d42');ctx.fillStyle=sky;ctx.fillRect(0,0,w,h);ctx.save();ctx.translate(-cameraX,-cameraY);for(let x=0;x<2600;x+=180){ctx.fillStyle='#ffffff08';ctx.fillRect(x,80,2,450);}for(const b of Composite.allBodies(world)){if(b.isStatic){ctx.save();ctx.translate(b.position.x,b.position.y);ctx.rotate(b.angle);ctx.fillStyle=(b.render.fillStyle as string)||'#52647c';ctx.fillRect(-(b.bounds.max.x-b.bounds.min.x)/2,-(b.bounds.max.y-b.bounds.min.y)/2,b.bounds.max.x-b.bounds.min.x,b.bounds.max.y-b.bounds.min.y);ctx.restore();}}for(const c of Composite.allConstraints(world)){if(c.bodyA&&c.bodyB){const a=Vector.add(c.bodyA.position,c.pointA),b=Vector.add(c.bodyB.position,c.pointB);ctx.strokeStyle='#c8d7e8';ctx.lineWidth=3;ctx.beginPath();ctx.moveTo(a.x,a.y);ctx.lineTo(b.x,b.y);ctx.stroke();}}if(rag){drawBody(rag.leftLeg,'#9b8cff');drawBody(rag.rightLeg,'#9b8cff');drawBody(rag.leftArm,'#ffca70');drawBody(rag.rightArm,'#ffca70');drawBody(rag.torso,'#55a6ff');drawBody(rag.head,'#ffd5b5');}ctx.restore();}
let last=performance.now();
function frame(now:number){const dt=Math.min((now-last)/1000,.033);last=now;if(grabHeld&&!grabbing)grab();if(rag){const t=rag.torso;if(steer!==0){Body.applyForce(t,t.position,{x:steer*.0018,y:0});for(const limb of [rag.leftLeg,rag.rightLeg,rag.leftArm,rag.rightArm])Body.applyForce(limb,limb.position,{x:steer*.0007,y:0});}if(tucked){Body.setAngularVelocity(t,t.angularVelocity+(t.angularVelocity>=0?-.0008:.0008));for(const leg of [rag.leftLeg,rag.rightLeg])Body.applyForce(leg,leg.position,{x:(t.position.x-leg.position.x)*.000025,y:-.00012});}else if(!grabbing){Body.applyForce(rag.leftLeg,rag.leftLeg.position,{x:-.00005,y:0});Body.applyForce(rag.rightLeg,rag.rightLeg.position,{x:.00005,y:0});}const delta=Math.atan2(Math.sin(t.angle-lastAngle),Math.cos(t.angle-lastAngle));flipDegrees+=Math.abs(delta)*180/Math.PI;lastAngle=t.angle;const count=Math.floor(flipDegrees/360);if(count>flips){flips=count;flipLabel.textContent=String(flips);tone(880,.12);}cameraX+=(t.position.x-w*.48-cameraX)*Math.min(1,dt*4);cameraY+=(t.position.y-h*.55-cameraY)*Math.min(1,dt*4);cameraX=Math.max(0,Math.min(1900,cameraX));cameraY=Math.max(0,Math.min(180,cameraY));}engine.timing.timeScale=timeScale;Engine.update(engine,dt*1000);draw();requestAnimationFrame(frame);}
requestAnimationFrame(frame);
document.addEventListener('visibilitychange',()=>{if(document.hidden)timeScale=1;});
