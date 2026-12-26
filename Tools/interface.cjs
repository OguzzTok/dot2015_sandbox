// The Finder • original interface silhouettes and icons
const {createCanvas,Path2D}=require('@napi-rs/canvas'),fs=require('fs')
const dir=__dirname+'/../Assets/Finder/Resources/Ink/'
fs.mkdirSync(dir,{recursive:true})
let g
const draw=(id,w,h,paint)=>{let c=createCanvas(w,h);g=c.getContext('2d');g.lineCap='round';g.lineJoin='round';paint();fs.writeFileSync(dir+id+'.png',c.toBuffer('image/png'))}
function path(c,d,b=0){let p=new Path2D(d);if(b){g.strokeStyle=c;g.lineWidth=b;g.stroke(p)}else{g.fillStyle=c;g.fill(p)}}
function dot(c,x,y,w,h=w,r=0){g.fillStyle=c;g.beginPath();g.ellipse(x,y,w,h,r,0,7);g.fill()}
function box(x,y,w,h,r,c){g.beginPath();g.roundRect(x,y,w,h,r);g.fillStyle=c;g.fill()}
const white='#ffffff',ink='#082934',deep='#061f2a'
draw('Veil',1440,900,()=>{
 let grad=g.createLinearGradient(295,0,1250,0)
 ;[[0,'#05243300'],[.28,'#08293772'],[.6,'#092633f4'],[1,deep]].forEach(([a,b])=>grad.addColorStop(a,b))
 g.fillStyle=grad;g.fillRect(0,0,1440,900)
 path('#06212ca6','M1070 900C1360 720 1393 386 1283 214Q1192 54 886 60L799 0H1440V900Z')
 path('#051c26','M1230 900C1409 647 1429 407 1330 218Q1253 104 1096 64Q1328 86 1351 148L1340 0H1440V900Z')
 path('#051c26','M725 0Q920 168 1139 62Q964 112 858 0')
 for(let i=0;i<27;i++){let a=i*13.73;dot('#051c26',908+Math.cos(a)*107,75+Math.sin(a)*26,18+(i%4)*3,9,a*1.9)}
 for(let x of [1012,1072,1109,1289,1318]){
 let h=x%100+52;path('#051c26','M'+x+' 0V'+h,3)
 for(let i=13;i<h;i+=18)dot('#051c26',x+(i%4==1?6:-6),i,11,5,i%4==1?1:-1)}
 for(let i=0;i<46;i++){
 let x=963+i*12, y=918-Math.pow((x-900)/540,2)*180
 dot('#051c26',x,y,54,13,i*4.65)}
})
draw('Shade',720,176,()=>{let l=g.createLinearGradient(0,0,0,176);l.addColorStop(0,'#031c29d4');l.addColorStop(.43,'#041f2b83');l.addColorStop(1,'#05243300');g.fillStyle=l;g.fillRect(0,0,720,176)})
draw('Cap',96,96,()=>{box(3,4,90,89,19,'#b49660');box(3,3,90,80,17,'#fff4d7');box(10,9,76,69,13,'#fff9e7')})
draw('Call',544,128,()=>{path(ink,'M0 51Q0 6 45 5Q203 0 501 4Q544 5 544 52Q544 100 502 101L297 102Q281 102 272 127Q264 103 246 103L45 103Q0 102 0 51')})
draw('Marker',88,88,()=>{path('#ffce68','M3 64Q22 9 84 16Q67 80 3 64');path('#b77e33','M5 65L71 25Q37 55 5 65')})
draw('Dash',456,32,()=>path(white,'M0 16Q32 3 72 4L395 4Q421 4 456 15Q442 28 395 28H45Q23 28 0 16'))
draw('Clock',96,96,()=>{dot(ink,48,53,42);path('#ffe5a5','M39 6H57M48 6V14M48 27V53L68 61',7)})
draw('Check',88,88,()=>path('#92ebbf','M12 43L34 64L78 19',11))
draw('Flame',70,92,()=>{path('#ffb443','M26 0Q69 33 65 62A31 30 0 1 1 4 51Q6 44 15 32L18 45Q32 29 26 0');path('#fff4cc','M34 35Q59 67 43 80Q30 89 22 73Q17 63 34 35')})
draw('Warning',160,160,()=>{let l=g.createRadialGradient(80,80,48,80,80,113);l.addColorStop(0,'#e4543700');l.addColorStop(1,'#ef4821de');g.fillStyle=l;g.fillRect(0,0,160,160)})
