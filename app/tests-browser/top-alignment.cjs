const fs=require('fs'),vm=require('vm'),assert=require('assert');
const source=fs.readFileSync(require('path').join(__dirname,'..','src','RPMViewer','Viewers','BrowserViewer.cs'),'utf8');
const script=source.slice(source.indexOf('const string ImageHtml')).match(/<script>([\s\S]*?)<\/script>/)[1];
let checks=0;
for(const dims of [[720,1280],[1920,1080],[3000,500],[1000,1000]])for(const size of [[640,480],[1280,720]]){
 const photo={naturalWidth:dims[0],naturalHeight:dims[1],style:{}},stage={clientWidth:size[0],clientHeight:size[1],setPointerCapture(){}};
 const context={document:{querySelector(s){return s==='#photo'?photo:s==='#stage'?stage:{style:{}};}},chrome:{webview:{postMessage(){}}},Math};vm.createContext(context);vm.runInContext(script,context);
 for(const angle of [0,90]){vm.runInContext(`r=${angle};fit(false)`,context);const state=vm.runInContext('({s,x,y,r})',context),h=angle?dims[0]:dims[1];assert(Math.abs(size[1]/2+state.y-h*state.s/2)<1e-8);checks++;}
 vm.runInContext('fit(true)',context);assert.strictEqual(vm.runInContext('y',context),0);checks++;
}
console.log(checks+' verificações do leitor de imagens alternativo passaram.');
