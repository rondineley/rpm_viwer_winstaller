const fs=require('fs'),path=require('path'),assert=require('assert');
const root=path.resolve(__dirname,'..');
const kinds=fs.readFileSync(path.join(root,'src/RPMViewer/Services/LibraryStore.cs'),'utf8');
const association=fs.readFileSync(path.join(root,'installer/associations.nsh'),'utf8');
const office=fs.readFileSync(path.join(root,'src/RPMViewer/Services/OfficeFormats.cs'),'utf8').split('public static string Family')[0];
const extensions=[...(kinds.split('public sealed class LibraryStore')[0]+office).matchAll(/"(\.[a-z0-9]+)"/g)].map(m=>m[1]);
const registered=[...association.matchAll(/Capabilities\\FileAssociations" "(\.[a-z0-9]+)" "(RPMViewer\.\w+)"/g)];
assert.deepStrictEqual([...new Set(registered.map(m=>m[1]))].sort(),[...new Set(extensions)].sort());console.log('OK: todos os formatos reconhecidos têm registro de abertura no instalador');
for(const [,ext,prog] of registered){assert(association.includes(`Software\\Classes\\${prog}\\shell\\open\\command`),`ProgID sem comando: ${prog}`);assert(association.includes(`Software\\Classes\\${ext}\\OpenWithProgids" "${prog}"`));assert(association.includes(`DeleteRegValue HKCU "Software\\Classes\\${ext}\\OpenWithProgids" "${prog}"`));}
console.log('OK: Abrir com e desinstalação são consistentes para cada extensão');
const commands=association.split('\n').filter(l=>l.includes('WriteRegStr')&&l.includes('shell\\open\\command'));
assert(commands.length===8);assert(commands.every(l=>l.includes('\'"$INSTDIR\\RPMViewer.exe" "%1"\'')));console.log('OK: executável e arquivo têm aspas para caminhos com espaços');
assert(!association.split('\n').some(l=>l.includes('WriteReg')&&l.includes('UserChoice')));assert(!/WriteRegStr[^\n]*Software\\Classes\\\.[^\n]*"" "/.test(association));console.log('OK: não altera UserChoice nem o programa padrão atual');
