using System.IO;
namespace RPMViewer.Services;
public sealed record OfficeExportFormat(string Label,string Extension,string Filter);
public static class OfficeFormats
{
 public static readonly string[] Writer={".doc",".docx",".docm",".dot",".dotx",".dotm",".odt",".ott",".fodt",".rtf"};
 public static readonly string[] Calc={".xls",".xlsx",".xlsm",".xlsb",".xlt",".xltx",".xltm",".ods",".ots",".fods",".csv"};
 public static readonly string[] Impress={".ppt",".pptx",".pptm",".pps",".ppsx",".ppsm",".pot",".potx",".potm",".odp",".otp",".fodp"};
 public static string Family(string path)
 {
  var e=Path.GetExtension(path);return Writer.Contains(e,StringComparer.OrdinalIgnoreCase)?"Writer":Calc.Contains(e,StringComparer.OrdinalIgnoreCase)?"Calc":Impress.Contains(e,StringComparer.OrdinalIgnoreCase)?"Impress":"";
 }
 public static bool IsOffice(string path)=>Family(path)!="";
 public static string PdfFilter(string path)=>Family(path) switch{"Writer"=>"writer_pdf_Export","Calc"=>"calc_pdf_Export","Impress"=>"impress_pdf_Export",_=>throw new ArgumentException("Formato Office não suportado.")};
 public static OfficeExportFormat[] SaveFormats(string path)=>Family(path) switch
 {
  "Writer"=>new[]{new OfficeExportFormat("Word (*.docx)",".docx","Office Open XML Text"),new("OpenDocument (*.odt)",".odt","writer8"),new("Word 97–2003 (*.doc)",".doc","MS Word 97"),new("Rich Text (*.rtf)",".rtf","Rich Text Format")},
  "Calc"=>new[]{new OfficeExportFormat("Excel (*.xlsx)",".xlsx","Calc MS Excel 2007 XML"),new("OpenDocument (*.ods)",".ods","calc8"),new("Excel 97–2003 (*.xls)",".xls","MS Excel 97")},
  "Impress"=>new[]{new OfficeExportFormat("PowerPoint (*.pptx)",".pptx","Impress MS PowerPoint 2007 XML"),new("OpenDocument (*.odp)",".odp","impress8"),new("PowerPoint 97–2003 (*.ppt)",".ppt","MS PowerPoint 97")},
  _=>Array.Empty<OfficeExportFormat>()
 };
 public static string UnsupportedMessage(string path)=>Path.GetExtension(path).ToLowerInvariant() switch
 {".accdb" or ".mdb"=>"Bancos do Access exigem um mecanismo de banco de dados. Não são documentos Writer, Calc ou Impress.",".pst" or ".ost" or ".msg"=>"Arquivos do Outlook exigem um leitor de mensagens específico; não têm edição Office integrada nesta versão.",".mpp"=>"Projetos do Microsoft Project não são suportados pelo mecanismo Office integrado.",".pub"=>"Arquivos Publisher não têm edição integrada nesta versão.",".one" or ".onepkg"=>"Cadernos do OneNote não têm edição integrada nesta versão.",_=>"Formato não suportado. Não é possível garantir a abertura de qualquer arquivo do pacote Office."};
}
