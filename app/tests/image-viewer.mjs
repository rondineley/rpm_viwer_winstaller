import fs from 'node:fs';import vm from 'node:vm';
const source=fs.readFileSync(new URL('../src/RPMViewer/Viewers/BrowserViewer.cs',import.meta.url),'utf8');
const code=source.match(/<script>([\s\S]*?)<\/script>/)[1];
const messages=[],photo={naturalWidth:1000,naturalHeight:500,style:{}},stage={clientWidth:800,clientHeight:600,setPointerCapture(){}},error={style:{}};
const context={document:{querySelector(s){return s==='#photo'?photo:s==='#stage'?stage:error;}},chrome:{webview:{postMessage(s){messages.push(s);}}},Math};vm.createContext(context);vm.runInContext(code,context);
function run(s){return vm.runInContext(s,context)}function check(v,title){if(!v)throw Error(title);console.log('OK: '+title)}
run('fit(false)');check(run('s')===.8,'Ajustar proporção');
stage.onwheel({preventDefault(){},deltaY:-1,clientX:400,clientY:300});check(Math.abs(run('s')-.88)<1e-6,'Zoom pela roda');
stage.onpointerdown({clientX:100,clientY:100,pointerId:1});stage.onpointermove({clientX:140,clientY:150});check(run('x===40&&y===50'),'Arraste da imagem');
run("viewerCommand('rotate')");check(run('s===.6&&r===90'),'Girar e ajustar');
run("viewerCommand('original')");check(run('s===1&&x===0&&y===0'),'Tamanho original');
run('parentNav(1);parentNav(-1)');check(messages.includes('next')&&messages.includes('prev'),'Setas navegam');
photo.onerror();check(error.style.display==='flex'&&photo.style.display==='none','Erro visível para imagem inválida');
context.document.onkeydown({key:'F11',preventDefault(){}});check(messages.includes('key:fullscreen'),'F11 do conteúdo encaminhado ao aplicativo');
check(!source.includes('<nav>'),'Visualizador sem segunda barra de ferramentas');

run("setZoom(125)");check(run('s===1.25&&x===0&&y===0'),'Zoom numérico de 125%');
run("viewerCommand('rotateleft')");check(run('r===0'),'Rotação para a esquerda reverte o giro');
run('setZoom(99999)');check(run('s===30'),'Limite seguro do zoom numérico');
run('setZoom(125)');stage.clientWidth=1600;stage.clientHeight=900;context.onresize();check(run('s===1.25'),'Redimensionar preserva zoom manual');
run("viewerCommand('fit')");check(Math.abs(run('s')-1.6)<1e-6,'Ajustar usa a área redimensionada');
run("viewerCommand('fill')");stage.clientWidth=800;stage.clientHeight=600;context.onresize();check(Math.abs(run('s')-1.2)<1e-6,'Redimensionar preserva modo Preencher');

run('setZoom(200);x=120;y=80;drag=[10,10]');let prevented=false;context.document.onkeydown({key:'0',ctrlKey:true,preventDefault(){prevented=true;}});check(prevented&&run('s===.8&&x===0&&y===0&&drag===null'),'Ctrl+0 centraliza, ajusta à janela e encerra o arraste');
