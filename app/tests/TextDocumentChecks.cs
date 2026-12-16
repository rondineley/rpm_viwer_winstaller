using System.Text;
using RPMViewer.Services;
internal static class TextDocumentChecks { public static void Run(string parent,Action<bool,string> Check) { var root=Path.Combine(parent,"text-checks");Directory.CreateDirectory(root);
 var path=System.IO.Path.Combine(root,"coração.js");File.WriteAllText(path,"const café = 'ação';\n",new UTF8Encoding(false));
 var d=TextDocument.Load(path,CancellationToken.None);Check(d.NewLine=="\n"&&!d.HasBom,"UTF-8 sem BOM e LF detectados");
 d.Save("const café = 'ótimo';\r\n");Check(File.ReadAllText(path)=="const café = 'ótimo';\n","salva acentos e preserva LF");
 var bom=System.IO.Path.Combine(root,"unicode.ps1");File.WriteAllText(bom,"Olá\r\n",new UnicodeEncoding(false,true));var u=TextDocument.Load(bom,CancellationToken.None);u.Save("Olá mundo\n");Check(File.ReadAllBytes(bom).Take(2).SequenceEqual(new byte[]{255,254})&&File.ReadAllText(bom)=="Olá mundo\r\n","UTF-16 BOM e CRLF preservados");
 var saved=File.ReadAllText(path);File.WriteAllText(path,"outro programa");bool conflict=false;try{d.Save("não sobrescrever");}catch(IOException){conflict=true;}Check(conflict&&File.ReadAllText(path)=="outro programa","conflito externo não sobrescreve original");
 var copy=System.IO.Path.Combine(root,"cópia.js");d.Save("cópia\n",copy);Check(d.Path==copy&&File.ReadAllText(copy)=="cópia\n","salvar como cria cópia e muda destino");
 bool overwrite=false;try{d.Save("perigo",path);}catch(IOException){overwrite=true;}Check(overwrite&&File.ReadAllText(path)=="outro programa","salvar como não sobrescreve arquivo existente");
 var binary=System.IO.Path.Combine(root,"falso.txt");File.WriteAllBytes(binary,new byte[]{65,0,66});bool rejected=false;try{TextDocument.Load(binary,CancellationToken.None);}catch(IOException){rejected=true;}Check(rejected,"conteúdo binário rejeitado");
 Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var legacy=System.IO.Path.Combine(root,"antigo.txt");File.WriteAllBytes(legacy,new byte[]{0x61,0xe7,0xe3,0x6f});rejected=false;try{TextDocument.Load(legacy,CancellationToken.None);}catch(IOException){rejected=true;}Check(rejected,"codificação inválida não é substituída silenciosamente");var l=TextDocument.Load(legacy,CancellationToken.None,true);l.Save("ação");Check(File.ReadAllBytes(legacy).SequenceEqual(new byte[]{0x61,0xe7,0xe3,0x6f}),"Windows-1252 preservado");
 var large=System.IO.Path.Combine(root,"grande.log");using(var f=File.Create(large))f.SetLength(TextDocument.MaximumBytes+1);rejected=false;try{TextDocument.Load(large,CancellationToken.None);}catch(IOException){rejected=true;}Check(rejected,"arquivo grande bloqueado antes de carregar");
 using var cts=new CancellationTokenSource();cts.Cancel();bool canceled=false;try{TextDocument.Load(path,cts.Token);}catch(OperationCanceledException){canceled=true;}Check(canceled,"cancelamento observado");
 Check(!Directory.EnumerateFiles(root,"*.tmp").Any(),"nenhum temporário abandonado");
 var destination=Path.Combine(root,"substituir.txt");File.WriteAllText(destination,"versão anterior");
 var before=TextDocument.FileHash(destination);
 d.Save("versão nova\n",destination,new TextWriteOptions(Overwrite:true,KeepBackup:true,ExpectedDestinationHash:before));
 Check(File.ReadAllText(destination)=="versão nova\n","Salvar como substitui destino confirmado");
 Check(Directory.EnumerateFiles(root,"substituir.txt.rpm-backup-*.bak").Select(File.ReadAllText).Single()=="versão anterior","Backup preserva destino antes da substituição");
 var other=Path.Combine(root,"outro.txt");File.WriteAllText(other,"primeiro");before=TextDocument.FileHash(other);File.WriteAllText(other,"mudou depois da confirmação");
 rejected=false;try{d.Save("não sobrescrever",other,new TextWriteOptions(Overwrite:true,ExpectedDestinationHash:before));}catch(IOException){rejected=true;}
 Check(rejected&&File.ReadAllText(other)=="mudou depois da confirmação","Destino alterado após confirmação não é sobrescrito");
 var utf8copy=Path.Combine(root,"utf8-bom.txt");d.Save("codificação\n",utf8copy,new TextWriteOptions(new UTF8Encoding(true,true),"\r\n",true));
 Check(File.ReadAllBytes(utf8copy).Take(3).SequenceEqual(new byte[]{239,187,191})&&File.ReadAllText(utf8copy)=="codificação\r\n","Salvar como aplica UTF-8 BOM e CRLF escolhidos");
 Check(d.HasBom&&d.NewLine=="\r\n","Novas preferências do documento passam a valer após salvar");
 var unchanged=File.ReadAllBytes(utf8copy);rejected=false;
 try{d.Save("emoji 😀",options:new TextWriteOptions(Encoding.GetEncoding(1252,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback)));}catch(EncoderFallbackException){rejected=true;}
 Check(rejected&&File.ReadAllBytes(utf8copy).SequenceEqual(unchanged),"Caracteres não representáveis não corrompem arquivo original");
 rejected=false;try{d.Save("inválido",options:new TextWriteOptions(NewLine:"inválido"));}catch(ArgumentException){rejected=true;}
 Check(rejected&&File.ReadAllBytes(utf8copy).SequenceEqual(unchanged),"Opção de quebra de linha inválida não modifica arquivo");
 Check(!Directory.EnumerateFiles(root,"*.tmp").Any(),"Novos fluxos também limpam temporários");
 Check(OfficeFormats.IsOffice("modelo.DOTX")&&OfficeFormats.IsOffice("planilha.XLSB")&&OfficeFormats.IsOffice("slides.PPTM"),"Famílias Office encaminham modelos e formatos adicionais ao mecanismo, sem prometer fidelidade");
 Check(!OfficeFormats.IsOffice("banco.accdb")&&!OfficeFormats.IsOffice("correio.pst"),"Access e Outlook não são apresentados como editores compatíveis");
 Check(OfficeFormats.SaveFormats("slides.pptm").All(f=>f.Extension is ".pptx" or ".odp" or ".ppt"),"Salvar apresentação oferece somente formatos de apresentação");

} }
