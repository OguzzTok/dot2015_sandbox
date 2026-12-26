const {createCanvas,Path2D}=require('@napi-rs/canvas'),fs=require('fs')
const dir=__dirname+'/../Assets/Finder/Art/'
fs.mkdirSync(dir,{recursive:true})
let g,seed=379,rand=()=>((seed=seed*16807%2147483647)/2147483647),R=(a,b)=>a+rand()*(b-a)
const make=(id,w,h,f)=>{let c=createCanvas(w,h);g=c.getContext('2d');f();fs.writeFileSync(dir+id+'.png',c.toBuffer('image/png'))}
function at(x,y,r,f){g.save();g.translate(x,y);g.rotate(r);f();g.restore()}
function oval(c,x,y,w,h=w,r=0){g.fillStyle=c;g.beginPath();g.ellipse(x,y,w,h,r,0,7);g.fill()}
function rect(c,x,y,w,h){g.fillStyle=c;g.fillRect(x,y,w,h)}
function path(c,d,b=0){let p=new Path2D(d);if(b){g.strokeStyle=c;g.lineCap='round';g.lineJoin='round';g.lineWidth=b;g.stroke(p)}else{g.fillStyle=c;g.fill(p)}}
function grad(h,...cs){let l=g.createLinearGradient(0,0,0,h);cs.forEach((c,i)=>l.addColorStop(i/(cs.length-1),c));return l}
function leaf(x,y,r,s,c='#ffda55',d='#fff9a3'){at(x,y,r,()=>{g.scale(s,s);path(c,'M0 0Q-29 -23 0 -51Q30 -22 0 0');path(d,'M0 0L0 -51Q-29 -23 0 0')})}
function sprout(x,y,s){leaf(x,y,0,s);leaf(x,y,-1,s*.78);leaf(x,y,1,s*.78)}
const ink='#102337',cream='#fff6cc',gold='#ffb43b'
function pipHead(blink){
path('#527d33','M-4 -122Q-7 -147 -19 -156',4)
leaf(-11,-141,-1.05,.92,'#8ab836','#c4e457');leaf(-10,-142,.55,.81,'#8dc941','#e9f677')
path('#e88822','M-29 -87Q-54 -113 -21 -137Q9 -157 27 -120L21 -89Q-3 -74 -29 -87')
path('#ffb02c','M-41 -112Q-31 -148 2 -143L21 -131Q-10 -123 -17 -92')
oval(cream,10,-111,28,29,-.35)
for(let x of [12,32])oval(ink,x,-109,3.65,blink?1:6)
}
// A compact portrait keeps Pip's expression legible at taskbar size.
make('PipIcon',512,512,()=>{
  g.scale(4.14,4.14)
  at(74,184,0,()=>{
    path('#cb3220','M-18 -85Q-49 -97 -66 -75Q-49 -81 -47 -64Q-30 -62 -12 -76')
    path('#ff6036','M-16 -83Q-54 -98 -66 -75Q-47 -84 -27 -72')
    path('#d73c22','M-28 -92Q-2 -78 26 -91L25 -72Q0 -62 -28 -77Z')
    path('#ff6436','M-28 -91Q1 -83 26 -89L26 -81Q3 -73 -28 -82Z')
    pipHead(false)
  })
})
for(let i=0;i<14;i++)make('Pip'+i,256,192,()=>{
let t=i*Math.PI/4,run=i<8,b=run?Math.sin(t*2)*3:i==9?-2:0,a=run?Math.cos(t):i==10?.72:i==11?-.64:0
at(128,186,0,()=>{
for(let k of [-1,1])at(k*8,-39,a*k*.78,()=>{let c=k==1?'#302032':ink;rect(c,-5,0,10,34);oval(c,3,32,10,6)})
at(0,b,i==12?-.18:0,()=>{
path('#ce3826',`M-9 -86C-46 -67 -69 ${-119+a*10} -124 ${-78+a*13} Q-96 ${-84+a*15} -72 -61 Q-61 -51 -13 -67`)
path('#fa6130',`M-7 -82Q-83 ${-116+a*10} -110 ${-63+a*8} Q-80 -89 -54 -75 Q-36 -63 -7 -80`)
path('#b8511a','M-8 -81Q-21 -52 -48 -33Q-10 -16 32 -35L15 -79')
path('#ed8121','M-14 -79Q-29 -49 -50 -39Q-20 -27 30 -37L14 -82')
path('#ffb733','M1 -79L-17 -32Q13 -21 34 -38L16 -80')
path('#9e4e21','M15 -67L44 -55L60 -64',8)
at(60,i==13?-86:-64,0,()=>{path('#612b1c','M-9 14Q0 -12 9 14',3);path('#884524','M-17 17L0 7L17 17L12 45L-12 45');path('#ffcc4a','M-12 18H12L9 41H-9');oval('#ffffcc',0,31,6,9);rect('#482136',-14,41,28,5)})
path('#db3a26','M-24 -89Q0 -74 22 -88L22 -72Q0 -66 -25 -78')
path('#ff6336','M-26 -90Q0 -81 25 -89L24 -81Q-5 -74 -26 -83')
pipHead(i==9)
})})})
make('Heart',64,64,()=>path('#ff874b','M32 58L7 32C-8 13 15 -5 32 14C48 -6 73 13 57 32Z'))
make('Leaf',64,64,()=>{leaf(14,56,.63,1.19,'#f69726','#ffcb38');path('#fff9c9','M15 53L42 16',2)})
make('Seed',96,96,()=>{oval('#ffc44c',48,48,45);oval('#754337',48,48,40);sprout(48,72,1.14)})
make('Door',256,320,()=>{
path('#112434','M9 320V121A119 119 0 0 1 247 121V320')
path('#3f5952','M36 320V128A92 92 0 0 1 220 128V320')
for(let k of [0,1])for(let j=0;j<4;j++){rect('#647567',k*199+4,126+j*49,49,46);rect('#819074',k*199+4,126+j*49,43,8)}
for(let k=-4;k<=4;k++)at(128,127,k*.35,()=>{path(k%2?'#819074':'#96a077','M-20 -124H20L12 -73H-12');path('#536659','M-12 -73H12L13 -81H-13')})
path(ink,'M128 56V320',5);oval('#132e34',128,168,54);sprout(128,201,1.57)
for(let i=0;i<33;i++){let x=R(8,130);oval(i%2?'#779636':'#b2c855',x,14+(x-128)**2/144,R(7,18),R(4,11))}})
make('Gate',64,256,()=>{rect(ink,3,0,58,256);for(let j=0;j<4;j++){rect('#487072',7,j*64+3,50,58);rect('#68998b',8,j*64+3,7,58);leaf(30,j*64+51,.15,.72)}})
make('Orb',128,128,()=>{let l=g.createRadialGradient(64,64,0,64,64,64);['#ffffffff','#ffffff69','#ffffff1e','#ffffff00'].forEach((c,i)=>l.addColorStop([0,.16,.53,1][i],c));rect(l,0,0,128,128)})
make('Dot',32,32,()=>path('white','M16 0Q16 15 31 16Q17 16 16 32Q14 17 0 16Q15 15 16 0'))
make('Beam',128,32,()=>{rect('#ffd849a8',1,2,126,28);path('#ffea89','M3 4H126V29H3Z',2);rect(cream,2,2,124,4);path('#fff29d88','M10 28L45 5H71L38 28M72 28L110 5H119L90 28')})
make('Boat',192,42,()=>{path('#344e57','M0 0H192L162 40H30');rect('#e7b769',0,0,192,9);for(let x=25;x<190;x+=36)leaf(x,29,.8,.35)})
make('Thorn',128,64,()=>{for(let i=0;i<4;i++){at(i*32,0,0,()=>{path('#a23c46','M0 64L20 3L32 64');path('#ff7655','M0 64L20 3L15 46')})}})
make('Box',96,96,()=>{rect('#582f24',1,1,94,94);rect('#ae5827',6,6,84,84);path('#fca551','M10 11H86V85H10ZM14 14L83 83M14 83L83 14',9);oval(ink,48,48,18);leaf(43,62,.35,.56)})
make('Shade',116,96,()=>{path('#130f2d','M5 95Q26 72 15 21L35 35Q56 23 82 35L107 4Q93 65 113 95L72 88L55 96L34 86');for(let i of [46,80])oval('#ff6565',i,58,5,10,.25);path('#613b76','M23 36L33 46L56 38Q36 53 26 51')})
make('Key',96,64,()=>{oval(gold,24,32,23);oval(ink,24,32,13);rect(gold,42,26,50,11);rect(gold,79,30,12,21);rect(gold,61,30,9,17)})
make('Beacon',100,160,()=>{path('#1d4247','M8 160L24 103H76L93 160');rect('#b69966',14,98,72,12);path('#cf9750','M50 1L88 53L50 105L12 53Z');path('#243452','M50 10L80 53L50 96L20 53');leaf(48,79,.1,1)})
make('Plate',112,26,()=>{rect(ink,0,12,112,14);rect('#ff924a',8,0,96,16);rect(cream,8,0,96,4)})
make('Mirror',100,144,()=>{rect(ink,42,68,16,76);oval('#c39a56',50,52,48);oval('#284660',50,52,42);path('#7decfc','M17 61L59 19L82 42L39 85');path('white','M28 71L71 29',4)})
make('Fern',164,84,()=>{for(let k=0;k<25;k++){let x=R(32,132);leaf(x,84,R(-1,1),R(.2,1.35),'#488765','#81b657')}})
make('Vine',128,192,()=>{for(let k of [17,55,104]){let h=R(60,170);path('#54874e',`M${k} 0v${h}`,3);for(let j=9;j<h;j+=18)leaf(k,j,(j%4==1?1:-1)*2.3,.42,'#64a956','#b5d852')}})

const palettes=[
['#124557','#b2eccc','#48988c','#458c83','#196168','#0b424e','#092635','#acce55','#588945'],
['#7e4e60','#ffd690','#d18961','#c18266','#8b5150','#533549','#301f34','#ffc65b','#cb6944'],
['#271846','#71a4d4','#615fa8','#69589d','#473c85','#312458','#160f32','#68ece4','#538acb']]
for(let n=0;n<3;n++){
let [a,b,c,d,e,f,h,j,k]=palettes[n]
make('Sky'+n,1920,1080,()=>{
rect(grad(1080,a,b,c),0,0,1920,1080)
for(let i=0;i<125;i++){let x=R(0,1920),y=R(122,780);oval('#fff9cb61',x,y,R(.4,2.5))}
for(let i=0;i<15;i++){let x=R(0,2150);path('#ffffdf11',`M${x} 0l-560 975h${R(4,180)}l470 -975`)}
})
function crystal(x,y,s,r){at(x,y,r,()=>{g.scale(s,s);path('#83ecff88','M-40 0L-35 -145L0 -220L35 -140L40 0');path('#defdff77','M-35 -145L0 -220L-6 -124L-10 0L-40 0');path('#4144ac88','M-6 -124L35 -140L40 0L-10 0')})}
for(let layer=0;layer<2;layer++)make((layer?'Bough':'Vale')+n,2048,1280,()=>{
let color=layer?f:d
function tree(x,s){at(x,0,0,()=>{g.scale(s,1)
path(color,'M-80 0Q-35 235 -11 351Q17 447 3 600Q-20 979 -149 1190L180 1190Q50 900 74 605Q45 420 245 296Q372 203 386 0H348Q310 250 60 327L81 0Z')
path(color,'M48 701Q-6 492 -157 428Q-260 387 -340 199Q-250 335 -123 364Q-18 388 35 501')
for(let t=0;t<100;t++){let x=R(-450,485),y=R(-50,200)+Math.sin(x*.008)*60;oval(color,x,y,R(25,85),R(22,72))}
for(let t=0;t<12;t++){let x=R(-300,320),y=R(123,363);oval(color,x,y,16,6,R(-1,1))}
for(let t=0;t<10;t++){let x=R(-295,275),y=R(110,304);path(color,`M${x} 60v${y}`,3);for(let i=20;i<y;i+=25)oval(color,x+(i%2?6:-6),i,11,5,i%2?1:-1)}
})}
function wrap(x,fn){for(let i=-1;i<=1;i++){let save=seed;fn(x+2048*i);if(i<1)seed=save}}
g.globalAlpha=layer?1:.26
if(!layer){
for(let i=0;i<(n==2?0:9);i++){let x=R(0,2048),s=R(.25,.65);wrap(x,v=>tree(v,s))}
g.globalAlpha=n==0?.41:.65
if(n!=2)for(let i=0;i<8;i++)at(i*256, (n?308:465),0,()=>{
path(e,'M0 710V0H256V710H232V172C232 25 24 25 24 172V710Z');rect(e,0,-12,256,12);for(let u=0;u<8;u++){let height=R(8,31);rect(e,u*32,-12-height,30,height)}})
}
if(n!=2)for(let i of (layer?[275,1600]:[60,772,1190,1820]))wrap(i,v=>tree(v,layer?1.06:.89))
if(n==1&&layer)for(let i of [213,1260,1402]){let y=R(285,644);rect(f,i,y,81,900);rect(f,i-16,y,113,42);rect(f,i-8,y+54,97,12)}
if(n==2){for(let i=0;i<48;i++){let x=i*43;let y=R(90,layer?292:563);wrap(x,v=>{path(color,`M${v-88} 0l88 ${y}l94 -${y}`);if(i%4==0)crystal(v,934,R(.5,1.55),Math.sin(i)*.56)})}}
for(let i=0;i<140;i++){let x=R(0,2048),y=R(882,1200)+Math.sin(x/144)*61;wrap(x,v=>oval(color,v,y,130,112))}
rect(color,0,1025,2048,255)
})
for(let i=0;i<4;i++)make('Grass'+n+i,96,96,()=>{
rect(h,0,0,96,96);for(let u=0;u<13;u++)oval(k,R(0,96),18,R(5,18),R(4,18))
rect(k,0,0,96,19);rect(j,0,0,96,11);for(let u=0;u<13;u++)oval(j,R(0,96),8,R(2,12),R(3,9))
for(let u=0;u<5;u++)oval('#88ada618',R(5,90),R(44,88),R(4,13),5,-.5)})
make('Earth'+n,96,96,()=>rect(h,0,0,96,96))
make('Gem'+n,200,220,()=>{for(let i of [-1,1,0])crystal(100,220,i?.54:.93,.75*i)})
}
make('Title',1000,260,()=>{
const letters={T:'M1 0H83M42 0V122',H:'M0 0V122M82 0V122M0 59H82',E:'M72 0H0V122H72M0 56H54',F:'M72 0H0V122M0 56H54',I:'M0 0V122',N:'M0 122V0L82 122V0',D:'M0 0V122H25Q88 122 88 61Q88 0 25 0Z',R:'M0 122V0H40C97 0 97 63 40 63H0M37 63L84 122'}
at(159,96,0,()=>{for(let l of 'FINDER'){path('#fff4cf',letters[l],13);g.translate(l=='I'?56:125,0)}})
at(408,14,0,()=>{g.scale(.32,.32);for(let l of 'THE'){path('#ffcd5b',letters[l],19);g.translate(152,0)}})
leaf(373,46,-1.3,.96);leaf(553,46,1.3,.96)})

