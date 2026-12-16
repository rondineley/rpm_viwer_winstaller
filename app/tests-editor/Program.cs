using System;
using System.IO;
using RPMViewer.Services;
var root=Path.Combine(Path.GetTempPath(),"rpm-editor-tests-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);int count=0;
void Check(bool ok,string name){if(!ok)throw new Exception(name);Console.WriteLine("OK: "+name);count++;}
try {
TextDocumentChecks.Run(root,Check);
foreach(var ext in new[]{"js","ts","py","c","cpp","h","cs","java","php","rb","go","rs","swift","r","jl","html","htm","css","scss","sass","less","xml","md","json","yaml","yml","toml","ini","sh","ps1","txt","log"})Check(FileKinds.Kind("ação."+ext)=="Código e texto","Roteamento para edição: "+ext);
foreach(var name in new[]{"Dockerfile","Dockerfile.dev","Makefile","GNUmakefile",".env",".gitignore"})Check(FileKinds.Kind(name)=="Código e texto","Arquivo sem extensão: "+name);
Check(FileKinds.Kind("dados.csv")=="Planilhas","CSV mantém leitor de planilha e opção de edição textual");
Check(FileKinds.Kind("documento.rtf")=="Documentos","RTF encaminhado ao LibreOffice");
Check(FileKinds.Kind("script.exe")=="","Executável não reconhecido como texto");
Console.WriteLine(count+" verificações passaram.");
}finally{Directory.Delete(root,true);}
