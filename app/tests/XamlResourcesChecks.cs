using System.Xml.Linq;

static class XamlResourcesChecks
{
 static string[] Duplicates(XDocument document)
 {
  XNamespace x="http://schemas.microsoft.com/winfx/2006/xaml";
  return document.Root!.DescendantsAndSelf()
   .Where(e=>e.Name.LocalName=="ResourceDictionary"||e.Name.LocalName.EndsWith(".Resources"))
   .SelectMany(dictionary=>dictionary.Elements()
    .Select(e=>(string?)e.Attribute(x+"Key")??(e.Name.LocalName=="Style"?"type:"+((string?)e.Attribute("TargetType")??"").Replace("{x:Type ","").TrimEnd('}'):null))
    .Where(key=>key!=null).GroupBy(key=>key).Where(group=>group.Count()>1).Select(group=>group.Key!)).ToArray();
 }
 public static void Run(Action<bool,string> check)
 {
  const string start="<ResourceDictionary xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'>";
  check(Duplicates(XDocument.Parse(start+"<Style TargetType='ToolTip'/><Style TargetType='ToolTip'/></ResourceDictionary>")).Length==1,"Detecta a duplicação ToolTip que impedia a inicialização");
  check(Duplicates(XDocument.Parse(start+"<Style TargetType='ToolTip'/><Style x:Key='NamedTip' TargetType='ToolTip'/></ResourceDictionary>")).Length==0,"Estilo nomeado não colide com estilo implícito");
  var main=XDocument.Load(Path.Combine(AppContext.BaseDirectory,"ThemeResources","MainWindow.xaml"));
  check(main.Root?.Attribute("AllowsTransparency")?.Value=="True"&&main.Root?.Attribute("WindowStyle")?.Value=="None","Janela cria superfície transparente por pixel desde a inicialização");
  check(!main.Descendants().Any(e=>e.Name.LocalName=="WindowChrome.WindowChrome"),"WindowChrome não substitui a superfície transparente por vidro nativo");
  var files=Directory.GetFiles(Path.Combine(AppContext.BaseDirectory,"ThemeResources"),"*.xaml");
  check(files.Length>=4,"Recursos XAML reais disponíveis para regressão");
  foreach(var file in files)
  {
   var duplicates=Duplicates(XDocument.Load(file));
   check(duplicates.Length==0,$"Recursos sem chaves duplicadas: {Path.GetFileName(file)} [{string.Join(", ",duplicates)}]");
  }
 }
}
