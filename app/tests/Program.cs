using RPMViewer.Services;
if(args.Length==3&&args[0]=="--validate-ui-font")
{
 var assembly=System.Reflection.Assembly.LoadFile(Path.GetFullPath(args[1]));
 using var stream=assembly.GetManifestResourceStream("RPMViewer.g.resources")??throw new Exception("Recursos WPF ausentes");
 using var reader=new System.Resources.ResourceReader(stream);string? fontKey=null;foreach(System.Collections.DictionaryEntry item in reader)if(((string)item.Key).Equals("assets/fonts/rpmpixel-bold.ttf",StringComparison.OrdinalIgnoreCase))fontKey=(string)item.Key;
 if(fontKey==null)throw new Exception("Fonte não foi incorporada");reader.GetResourceData(fontKey,out _,out var fontData);var expectedFont=File.ReadAllBytes(args[2]);
 if(fontData.Length<4||!fontData.AsSpan(4).SequenceEqual(expectedFont))throw new Exception("Bytes da fonte incorporada diferem do arquivo-fonte");
 Console.WriteLine("OK: fonte bold incorporada byte a byte no executável gerenciado.");return;
}
if(args.Length==2&&args[0]=="--validate-pe")
{
 int validated=0;foreach(var path in Directory.EnumerateFiles(args[1],"*",SearchOption.AllDirectories).Where(p=>Path.GetExtension(p).Equals(".dll",StringComparison.OrdinalIgnoreCase)||Path.GetExtension(p).Equals(".exe",StringComparison.OrdinalIgnoreCase))){PeFile.Validate(path);validated++;}
 Console.WriteLine($"OK: {validated} executáveis/DLLs com estrutura PE completa.");return;
}
if(args.Contains("--portable-check"))
{
 if(!LibraryStore.IsPortable)throw new Exception("O teste portátil requer portable.flag ao lado do executável de teste.");
 var expected=Path.Combine(AppContext.BaseDirectory,"Dados");
 if(LibraryStore.Root!=expected)throw new Exception("Diretório de dados portátil incorreto.");
 var settings=new LibraryStore();settings.Settings.TextWrap=true;settings.Save();
 if(!File.Exists(Path.Combine(expected,"preferences.json")))throw new Exception("Preferências não foram gravadas na pasta portátil.");
 Directory.Delete(expected,true);
 Console.WriteLine("OK: modo portátil, Dados ao lado do EXE e gravação local de preferências");
 return;
}
var root=Path.Combine(Path.GetTempPath(),"rpm-viewer-tests-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
int checks=0;void Check(bool value,string title){if(!value)throw new Exception(title);checks++;Console.WriteLine("OK: "+title);}
try
{
 for(int i=0;i<=2000;i++)
 {
  double percent=i/10d;var gain=PlaybackControls.AudioGain(percent);
  Check(Math.Abs(gain.NativeVolume*.25*Math.Pow(10,gain.Preamp/20d)-percent)<Math.Max(.00001,percent*.0000002),"Ganho real de volume: "+percent);
 }
 Check(PlaybackControls.AudioGain(0).NativeVolume==0,"Volume zero é silêncio");
 Check(PlaybackControls.Volume(-1)==0&&PlaybackControls.Volume(201)==200,"Limites de volume");
 var boost=PlaybackControls.AudioGain(200);
 Check(boost.NativeVolume==100&&Math.Abs(boost.NativeVolume*.25*Math.Pow(10,boost.Preamp/20d)-200)<.0001,"200% aplica ganho real de duas vezes (+6,02 dB)");
 var unity=PlaybackControls.AudioGain(100);
 Check(Math.Abs(unity.NativeVolume*.25*Math.Pow(10,unity.Preamp/20d)-100)<.00001,"Compensação do equalizador preserva 100% sem atenuação");
 Check(Math.Abs(100*.25*Math.Pow(10,6.0206/20d)-50)<.0001,"Regressão: pré-amplificação antiga de 200% resultava em aproximadamente 50% após filtro");
 Check(PlaybackControls.Volume(double.NaN)==0&&PlaybackControls.Volume(double.PositiveInfinity)==0,"Volume inválido não gera ganho inesperado");
 Check(PlaybackControls.Brightness(double.NaN)==100&&PlaybackControls.Brightness(double.PositiveInfinity)==100,"Brilho inválido volta ao padrão visível");
 Check(PlaybackControls.Brightness(-10)==0&&PlaybackControls.Brightness(210)==200,"Limites do brilho são 0 e 200%");
 Check(PlaybackControls.Brightness(100)==100&&PlaybackControls.Brightness(125.54)==125.5,"Brilho preserva padrão e ajuste fino");
 var brightnessPath=Path.Combine(root,"brightness");var brightnessStore=new LibraryStore(brightnessPath);
 Check(brightnessStore.Settings.VideoBrightnessPercent==100,"Preferências antigas/novas começam com brilho 100%");
 brightnessStore.Settings.VideoBrightnessPercent=175.5;Check(brightnessStore.Save(),"Salva brilho ajustado");
 Check(new LibraryStore(brightnessPath).Settings.VideoBrightnessPercent==175.5,"Brilho persiste ao abrir outro arquivo");
 var anotherBrightness=new LibraryStore(brightnessPath);brightnessStore.Settings.VideoBrightnessPercent=50;brightnessStore.Save();anotherBrightness.Settings.VideoLoop=false;anotherBrightness.Save();
 Check(new LibraryStore(brightnessPath).Settings.VideoBrightnessPercent==50,"Outra janela não sobrescreve brilho recém ajustado");
 brightnessStore.Settings.VideoBrightnessPercent=100;brightnessStore.Save();
 Check(new LibraryStore(brightnessPath).Settings.VideoBrightnessPercent==100,"Restaurar brilho padrão persiste em 100%");
 File.WriteAllText(Path.Combine(brightnessPath,"preferences.json"),"{\"VideoBrightnessPercent\":350}");
 Check(new LibraryStore(brightnessPath).Settings.VideoBrightnessPercent==200,"Brilho fora da faixa em disco é normalizado");
 foreach(double windowWidth in new[]{640d,800,1280,1920})foreach(double windowHeight in new[]{300d,720})
 {
  var overlay=MediaOverlayLayout.Calculate(windowWidth,windowHeight);
  var c=overlay.Controls;var info=overlay.Information;
  Check(c.X>=0&&c.Y>=0&&c.X+c.Width<=windowWidth&&c.Y+c.Height<=windowHeight,"Controles flutuantes cabem na janela");
  Check(info.X>=0&&info.Y>=0&&info.X+info.Width<=windowWidth&&info.Y+info.Height<=windowHeight,"Informações cabem na janela");
  Check(info.X+info.Width<=c.X||info.Y+info.Height<=c.Y,"Informações não encobrem controles em janela estreita");
  Check(Math.Abs(windowWidth-(c.X+c.Width)-12)<.001,"Painel acompanha canto inferior direito");
 }
 Check(BackdropPolicy.TintOpacity(false,.64)==.64,"Windows 10 preserva intensidade de vidro existente");
 Check(BackdropPolicy.TintOpacity(true,.64)<.25&&BackdropPolicy.TintOpacity(true,.45)<BackdropPolicy.TintOpacity(true,.78),"Acrílico não recebe uma segunda camada excessivamente escura");
 int dwmCalls=0,accentCalls=0;
 var backdrop=BackdropPolicy.Select(26100,()=>{dwmCalls++;return true;},()=>{accentCalls++;return true;});
 Check(backdrop==BackdropPolicy.Engine.DwmAcrylic&&dwmCalls==1&&accentCalls==0,"Windows 11 prefere DWM mesmo quando método antigo retornaria sucesso");
 dwmCalls=accentCalls=0;backdrop=BackdropPolicy.Select(22621,()=>{dwmCalls++;return false;},()=>{accentCalls++;return true;});
 Check(backdrop==BackdropPolicy.Engine.LegacyAccent&&dwmCalls==1&&accentCalls==1,"Falha no DWM tenta compatibilidade sem interromper janela");
 dwmCalls=accentCalls=0;backdrop=BackdropPolicy.Select(19045,()=>{dwmCalls++;return true;},()=>{accentCalls++;return true;});
 Check(backdrop==BackdropPolicy.Engine.LegacyAccent&&dwmCalls==0&&accentCalls==1,"Windows 10 não recebe atributo DWM exclusivo do Windows 11");
 Check(BackdropPolicy.Select(26100,()=>false,()=>false)==BackdropPolicy.Engine.None,"Rejeição dos dois mecanismos indica fundo sólido");
 Check(BackdropPolicy.Select(17000,()=>throw new Exception(),()=>throw new Exception())==BackdropPolicy.Engine.None,"Sistema antigo não recebe chamadas incompatíveis");
 var latestAudioPath=Path.Combine(root,"latest-audio");
 var audioA=new LibraryStore(latestAudioPath);var audioB=new LibraryStore(latestAudioPath);
 audioA.Settings.VideoVolumePercent=183.4;audioA.Settings.VideoMuted=true;audioA.Save();audioB.RefreshAudioPreferences();
 Check(audioB.Settings.VideoVolumePercent==183.4&&audioB.Settings.VideoMuted,"Nova abertura relê último volume e silêncio de outra janela");
 audioB.Settings.VideoVolumePercent=33.3;audioA.Settings.VideoVolumePercent=88.8;audioA.Save();audioB.RefreshAudioPreferences();
 Check(audioB.Settings.VideoVolumePercent==33.3,"Releitura não descarta volume ainda pendente da própria janela");
 audioB.Save();Check(new LibraryStore(latestAudioPath).Settings.VideoVolumePercent==33.3,"Último ajuste permanece salvo após fechar/reabrir");
 audioA.RefreshAudioPreferences();audioA.Settings.VideoLoop=false;audioA.Save();
 Check(new LibraryStore(latestAudioPath).Settings.VideoVolumePercent==33.3,"Atualizar preferências de áudio não regrava valor antigo na próxima alteração");
 Check(PlaybackControls.StartVolume(35,80)==35,"Novo vídeo conserva último nível audível salvo");
 Check(PlaybackControls.StartVolume(0,84.5)==84.5,"Volume salvo zero usa último nível audível na nova abertura");
 Check(PlaybackControls.StartVolume(0,0)==50,"Sem histórico audível inicia em nível seguro de 50%");
 Check(PlaybackControls.StartVolume(double.NaN,25)==25,"Volume inválido não força nova abertura silenciosa");
 Check(PlaybackControls.RepeatCount(true,false)==65535,"Loop local usa repetição interna do mesmo input");
 Check(PlaybackControls.RepeatCount(false,false)==0&&PlaybackControls.RepeatCount(true,true)==0,"Repetição respeita opção desativada e não repete transmissões nativamente");
 var audiblePath=Path.Combine(root,"audible");var audible=new LibraryStore(audiblePath);
 audible.Settings.VideoVolumePercent=0;audible.Settings.VideoMuted=true;audible.Settings.LastAudibleVolumePercent=67.8;audible.Save();var audibleReopen=new LibraryStore(audiblePath);
 Check(PlaybackControls.StartVolume(audibleReopen.Settings.VideoVolumePercent??0,audibleReopen.Settings.LastAudibleVolumePercent)==67.8,"Último nível audível persiste mesmo após silenciar e zerar volume");
 Check(Math.Abs(BackdropPolicy.TransparencyToDim(90)-.1)<1e-12,"Novo padrão usa somente 10% de escurecimento extra");
 Check(BackdropPolicy.TransparencyToDim(98)<BackdropPolicy.TransparencyToDim(90)&&BackdropPolicy.TransparencyToDim(90)<BackdropPolicy.TransparencyToDim(40),"Mais transparência reduz a camada escura sem inverter opções");
 var transparencyPath=Path.Combine(root,"transparency");var transparencyStore=new LibraryStore(transparencyPath);
 Check(transparencyStore.Settings.MediaTransparencyPercent==98,"Preferências sem valor recebem padrão de 98% sem apagar outros ajustes");
 transparencyStore.Settings.MediaTransparencyPercent=98;transparencyStore.Save();Check(new LibraryStore(transparencyPath).Settings.MediaTransparencyPercent==98,"Transparência escolhida persiste ao reabrir");
 Check(transparencyStore.Settings.MediaClearBackdrop,"Vidro suave habilitado por padrão sem apagar volume e histórico");
 transparencyStore.Settings.MediaClearBackdrop=false;transparencyStore.Settings.MediaTransparencyPercent=75;transparencyStore.Save();
 var clearReopen=new LibraryStore(transparencyPath);Check(!clearReopen.Settings.MediaClearBackdrop&&clearReopen.Settings.MediaTransparencyPercent==75,"Preferências de efeito e transparência persistem sem impor padrão salvo");
 int clearCalls=0;dwmCalls=accentCalls=0;
 Check(BackdropPolicy.Select(26100,true,()=>{clearCalls++;return true;},()=>{dwmCalls++;return true;},()=>{accentCalls++;return true;})==BackdropPolicy.Engine.HostBrush&&clearCalls==1&&dwmCalls==0&&accentCalls==0,"Vidro suave não aplica Acrylic sobre a superfície transparente");
 Check(BackdropPolicy.Select(26100,true,()=>false,()=>true,()=>false)==BackdropPolicy.Engine.DwmAcrylic,"Falha da transparência nítida preserva alternativa Acrylic");
 Check(BackdropPolicy.Select(26100,false,()=>throw new Exception(),()=>true,()=>false)==BackdropPolicy.Engine.DwmAcrylic,"Escolha Acrylic não tenta vidro suave");
 Check(BackdropPolicy.Select(17000,true,()=>throw new Exception(),()=>throw new Exception(),()=>throw new Exception())==BackdropPolicy.Engine.None,"Vidro suave respeita versão mínima");
 Check(BackdropPolicy.Select(19045,true,()=>throw new Exception(),()=>throw new Exception(),()=>true)==BackdropPolicy.Engine.LegacyAccent,"Windows 10 não tenta HostBackdropBrush exclusivo de Windows 11");
 Check(BackdropPolicy.Select(22000,true,()=>true,()=>throw new Exception(),()=>throw new Exception())==BackdropPolicy.Engine.HostBrush,"Windows 11 inicial usa host backdrop sem depender de Acrylic 22H2");
 Check(BackdropPolicy.Select(26100,true,()=>false,()=>false,()=>false)==BackdropPolicy.Engine.None,"Rejeição dos mecanismos não é reportada como vidro ativo");
 Check(BackdropPolicy.UsesMediaBackdrop("Imagens",true,false,false,false),"Imagem nativa ativa o mesmo fundo de mídia usado pelos vídeos");
 Check(BackdropPolicy.UsesMediaBackdrop("Imagens",false,true,false,false),"GIF/leitor de imagem alternativo também ativa fundo de mídia");
 Check(BackdropPolicy.UsesMediaBackdrop("Vídeos",false,false,true,false)&&BackdropPolicy.UsesMediaBackdrop(null,false,false,true,true),"Vídeo local e link conservam fundo de mídia");
 Check(!BackdropPolicy.UsesMediaBackdrop("PDFs",false,true,false,false)&&!BackdropPolicy.UsesMediaBackdrop("Áudios",false,false,true,false)&&!BackdropPolicy.UsesMediaBackdrop("Imagens",false,false,false,false),"PDF, áudio e ausência de leitor não recebem superfície acima do conteúdo");
 Check(ImageViewportClip.TryParse("clip:480,0,1440,1080,1920,1080",out var clipPortraitRegion),"Lê quadro retrato da página de imagem");
 Check(clipPortraitRegion.ToPixels(1920,1080)==new ImageViewportClip.Pixels(480,0,1440,1080),"Janela nativa fica só no quadro da foto, sem ocupar as laterais");
 Check(clipPortraitRegion.ToPixels(2880,1620)==new ImageViewportClip.Pixels(720,0,2160,1620),"Escala CSS para pixels de janela em DPI 150%");
 Check(clipPortraitRegion.Contains(500,300)&&!clipPortraitRegion.Contains(50,300)&&!clipPortraitRegion.Contains(1450,300),"Distingue foto das margens para encaminhar zoom sem duplicar eventos");
 Check(ImageViewportClip.TryParse("clip:-500,-400,2200,1400,1920,1080",out var clipLargeRegion)&&clipLargeRegion.ToPixels(1920,1080)==new ImageViewportClip.Pixels(0,0,1920,1080),"Foto ampliada usa apenas região visível, sem coordenadas fora da janela");
 Check(ImageViewportClip.TryParse("clip:2100,0,2600,900,1920,1080",out var clipPannedRegion)&&clipPannedRegion.ToPixels(1920,1080).Left==1920&&clipPannedRegion.ToPixels(1920,1080).Right==1920,"Foto arrastada para fora não mantém uma margem nativa preta");
 Check(ImageViewportClip.TryParse("clip:0,270,1920,810,1920,1080",out var clipLandscapeRegion)&&clipLandscapeRegion.ToPixels(1920,1080)==new ImageViewportClip.Pixels(0,270,1920,810),"Foto horizontal libera também as margens superior e inferior");
 foreach(var clipMalformedMessage in new[]{"clip:NaN,0,5,5,10,10","clip:0,0,Infinity,5,10,10","clip:0,0,5,5,0,10","clip:5,0,2,5,10,10","clip:0,0,1,1,10","state:0,0,1,1,10,10"})
  Check(!ImageViewportClip.TryParse(clipMalformedMessage,out _),"Região inválida não altera janela nativa: "+clipMalformedMessage);
 Check(MediaStageLayout.OverlayHeight(1920,1080,true,true)==1080,"Tela larga mantém controles e faixa na mesma base sem reduzir viewport");
 Check(MediaStageLayout.OverlayHeight(1280,720,true,true)==632,"Janela estreita afasta controles da faixa de miniaturas");
 Check(MediaStageLayout.OverlayHeight(640,480,false,true)==480,"Ocultar miniaturas devolve espaço dos controles");
 Check(MediaStageLayout.DimAlpha(72)==184&&MediaStageLayout.DimAlpha(45)<MediaStageLayout.DimAlpha(85),"Novo fundo escurecido tem opacidade limitada e ajustável");
 Check(MediaStageLayout.DimAlpha(double.NaN)==153&&MediaStageLayout.DimAlpha(200)==242,"Opacidade inválida não oculta completamente a área de trabalho");

 Check(WindowResizeGeometry.Hit(1,1,1280,820,6,24)==13,"Redimensionamento superior esquerdo sem WindowChrome");
 Check(WindowResizeGeometry.Hit(1,819,1280,820,6,24)==16&&WindowResizeGeometry.Hit(1279,819,1280,820,6,24)==17,"Cantos inferiores permitem redimensionar janela transparente");
 Check(WindowResizeGeometry.Hit(1279,1,1280,820,6,24)==0&&WindowResizeGeometry.Hit(1200,3,1280,820,6,24)==0,"Botões da janela permanecem clicáveis na borda superior direita");
 Check(WindowResizeGeometry.Hit(1279,50,1280,820,6,24)==11&&WindowResizeGeometry.Hit(500,1,1280,820,6,24)==12,"Bordas direita e superior mantêm redimensionamento");
 Check(WindowResizeGeometry.Hit(-1,50,1280,820,6,24)==0&&WindowResizeGeometry.Hit(500,400,1280,820,6,24)==0,"Fora da janela e centro não iniciam redimensionamento");
 Check(WindowResizeGeometry.Hit(1780,3,1920,1230,9,36)==0&&WindowResizeGeometry.Hit(1919,80,1920,1230,9,36)==11,"Borda em DPI ampliado preserva controles");
 Check(MediaStageLayout.InputRoot((nint)10,(nint)20,(nint)20)&&MediaStageLayout.InputRoot((nint)10,(nint)20,(nint)10),"Gestos de vídeo aceitam a nova superfície e a janela principal");
 Check(!MediaStageLayout.InputRoot((nint)10,(nint)20,(nint)30)&&!MediaStageLayout.InputRoot(0,(nint)20,(nint)20),"Gestos não consomem clique dos botões, miniaturas e outras janelas");
 var sequenceDir=Path.Combine(root,"mixed-sequence");Directory.CreateDirectory(sequenceDir);
 foreach(var filename in new[]{"foto 2.jpg","foto 3.mp4","foto 10.png","foto 11.mov","musica.mp3","texto.txt"})File.WriteAllText(Path.Combine(sequenceDir,filename),"fixture");
 var mixedSequence=FileNavigation.SortVisualFiles(Directory.EnumerateFiles(sequenceDir),"Name",false);
 Check(mixedSequence.Select(Path.GetFileName).SequenceEqual(new[]{"foto 2.jpg","foto 3.mp4","foto 10.png","foto 11.mov"}),"Imagens e vídeos intercalados em ordem natural, sem áudio/documentos");
 var mixedCurrent=mixedSequence[1];File.WriteAllText(Path.Combine(sequenceDir,"foto 4.webp"),"fixture");
 var mixedAdded=FileNavigation.SortVisualFiles(Directory.EnumerateFiles(sequenceDir),"Name",false);
 Check(Path.GetFileName(FileNavigation.NextFresh(mixedCurrent,mixedSequence,mixedAdded,1))=="foto 4.webp","Próximo inclui imagem criada entre o vídeo e o próximo arquivo");
 File.Move(Path.Combine(sequenceDir,"foto 4.webp"),Path.Combine(sequenceDir,"foto 1.webp"));
 var mixedRenamed=FileNavigation.SortVisualFiles(Directory.EnumerateFiles(sequenceDir),"Name",false);
 Check(Path.GetFileName(mixedRenamed[0])=="foto 1.webp"&&Path.GetFileName(FileNavigation.NextFresh(mixedCurrent,mixedAdded,mixedRenamed,1))=="foto 10.png","Renomeação altera a posição na sequência mista");
 File.Delete(mixedCurrent);var mixedRemoved=FileNavigation.SortVisualFiles(Directory.EnumerateFiles(sequenceDir),"Name",false);
 Check(Path.GetFileName(FileNavigation.NextFresh(mixedCurrent,mixedRenamed,mixedRemoved,1))=="foto 10.png","Exclusão do arquivo aberto avança para posição sobrevivente sem acrescentar caminho fantasma");
 Check(FileNavigation.NextFresh(mixedCurrent,mixedRemoved,mixedRemoved,1,2)==mixedRemoved[2],"Posição do arquivo excluído é preservada após atualização automática anterior ao clique");
 Check(FileNavigation.NextFresh("ausente",mixedSequence,Array.Empty<string>(),1)==null,"Pasta vazia não retorna caminho inexistente");
 var reverseMixed=FileNavigation.SortVisualFiles(Directory.EnumerateFiles(sequenceDir),"Name",true);Check(reverseMixed.SequenceEqual(mixedRemoved.Reverse()),"Ordem descendente compartilhada por faixa e navegação");
 File.SetLastWriteTimeUtc(Path.Combine(sequenceDir,"foto 11.mov"),new DateTime(2000,1,1,0,0,0,DateTimeKind.Utc));
 Check(Path.GetFileName(FileNavigation.SortVisualFiles(Directory.EnumerateFiles(sequenceDir),"Modified",false)[0])=="foto 11.mov","Ordenação de data usa metadados dos arquivos atuais");
 var stagePrefs=new LibraryStore(Path.Combine(root,"stage-prefs"));Check(stagePrefs.Settings.ShowFilmstrip&&stagePrefs.Settings.FollowExplorerOrder&&stagePrefs.Settings.MediaDimBackdrop,"Miniaturas, acompanhamento do Explorador e novo fundo habilitados por padrão");
 stagePrefs.Settings.ShowFilmstrip=false;stagePrefs.Settings.MediaDimPercent=65;stagePrefs.Settings.FolderOrders[sequenceDir]=new FolderOrderPreference("Modified",true);stagePrefs.Save();
 var stageReopen=new LibraryStore(Path.Combine(root,"stage-prefs"));Check(!stageReopen.Settings.ShowFilmstrip&&stageReopen.Settings.MediaDimPercent==65&&stageReopen.Settings.FolderOrders[sequenceDir]==new FolderOrderPreference("Modified",true),"Preferências da faixa, fundo e ordenação por pasta persistem");
 var windowPrefsDir=Path.Combine(root,"window-mode");var windowPrefs=new LibraryStore(windowPrefsDir);
 Check(windowPrefs.Settings.AlwaysMaximized,"Preferência ausente inicia sempre maximizada por padrão");
 windowPrefs.Settings.AlwaysMaximized=false;windowPrefs.Settings.VideoVolumePercent=137;windowPrefs.Save();
 var windowReopen=new LibraryStore(windowPrefsDir);Check(!windowReopen.Settings.AlwaysMaximized&&windowReopen.Settings.VideoVolumePercent==137,"Desativar maximização permanece salvo e preserva volume");
 windowReopen.Settings.AlwaysMaximized=true;windowReopen.Save();Check(new LibraryStore(windowPrefsDir).Settings.AlwaysMaximized,"Reativar maximização também persiste");
 var autoFilmstrip=new FilmstripVisibility();autoFilmstrip.Touch(0);
 Check(!autoFilmstrip.Tick(4.999,false),"Miniaturas permanecem visíveis antes dos cinco segundos");
 Check(autoFilmstrip.Tick(5,false),"Miniaturas se recolhem aos cinco segundos sem interação");
 Check(!autoFilmstrip.Tick(5.1,true),"Ponteiro sobre a faixa revela miniaturas recolhidas");
 Check(!autoFilmstrip.Tick(20,true),"Miniaturas não se escondem debaixo do ponteiro parado");
 Check(!autoFilmstrip.Tick(24.99,false)&&autoFilmstrip.Tick(25,false),"Saída do ponteiro reinicia o prazo de cinco segundos");
 autoFilmstrip.Touch(30);Check(!autoFilmstrip.Tick(34.9,false)&&autoFilmstrip.Tick(35,false),"Teclado ou mudança de arquivo reinicia prazo sem confundir consultas de pasta");
 var referenceDir=Path.Combine(root,"reference-profile");Directory.CreateDirectory(referenceDir);
 File.WriteAllText(Path.Combine(referenceDir,"preferences.json"),"{\"MediaDimPercent\":72,\"MediaDimBackdrop\":false,\"MediaGlass\":false,\"VideoVolumePercent\":61}");
 var referenceStore=new LibraryStore(referenceDir);Check(referenceStore.Settings.MediaDimPercent==60&&referenceStore.Settings.MediaDimBackdrop&&referenceStore.Settings.MediaGlass,"Atualização aplica perfil escuro sem desfoque uma única vez");
 referenceStore.Save();Check(new LibraryStore(referenceDir).Settings.MediaDimPercent==60&&new LibraryStore(referenceDir).Settings.VideoVolumePercent==61,"Perfil migra também no arquivo salvo sem alterar volume");
 referenceStore.Settings.MediaDimPercent=65;referenceStore.Save();Check(new LibraryStore(referenceDir).Settings.MediaDimPercent==65,"Ajustes posteriores do fundo não são redefinidos a cada abertura");
 var previousDimDir=Path.Combine(root,"previous-dim-profile");Directory.CreateDirectory(previousDimDir);
 File.WriteAllText(Path.Combine(previousDimDir,"preferences.json"),"{\"ReferenceBackgroundVersion\":1,\"MediaDimPercent\":85,\"MediaDimBackdrop\":true,\"MediaGlass\":true,\"VideoVolumePercent\":125}");
 var previousDim=new LibraryStore(previousDimDir);Check(previousDim.Settings.MediaDimPercent==60&&previousDim.Settings.ReferenceBackgroundVersion==2,"Perfil anterior 85% migra para 60% uma única vez");previousDim.Save();
 Check(new LibraryStore(previousDimDir).Settings.VideoVolumePercent==125,"Correção de transparência preserva amplificação salva");
 var customDimDir=Path.Combine(root,"custom-dim-profile");Directory.CreateDirectory(customDimDir);
 File.WriteAllText(Path.Combine(customDimDir,"preferences.json"),"{\"ReferenceBackgroundVersion\":1,\"MediaDimPercent\":65,\"MediaDimBackdrop\":false,\"MediaGlass\":false}");
 var customDim=new LibraryStore(customDimDir);Check(customDim.Settings.MediaDimPercent==65&&!customDim.Settings.MediaDimBackdrop&&!customDim.Settings.MediaGlass,"Correção preserva intensidade personalizada e efeito desativado");customDim.Save();
 Check(new LibraryStore(customDimDir).Settings.MediaDimPercent==65,"Personalização continua salva depois da migração");
 var boostedStore=new LibraryStore(Path.Combine(root,"volume-boost"));boostedStore.Settings.VideoVolumePercent=175.5;boostedStore.Save();
 Check(new LibraryStore(Path.Combine(root,"volume-boost")).Settings.VideoVolumePercent==175.5,"Amplificação acima de 100% persiste ao reabrir");
 Check(PlaybackControls.LegacyVolume(50)==25,"Migração mantém volume anterior");
 var glassStore=new LibraryStore(Path.Combine(root,"glass"));Check(glassStore.Settings.MediaGlass,"Fundo de vidro habilitado por padrão");glassStore.Settings.MediaGlass=false;Check(glassStore.Save()&&!new LibraryStore(Path.Combine(root,"glass")).Settings.MediaGlass,"Preferência de fundo sólido persiste ao reabrir");
 Check(glassStore.Settings.MediaBackdropDim==.64,"Escurecimento inicial do vidro corresponde à referência");glassStore.Settings.MediaBackdropDim=.78;glassStore.Save();Check(new LibraryStore(Path.Combine(root,"glass")).Settings.MediaBackdropDim==.78,"Intensidade de escurecimento persiste ao reabrir");
 var volumeStore=new LibraryStore(Path.Combine(root,"volume"));volumeStore.Settings.VideoVolumePercent=.1;volumeStore.Settings.VideoMuted=true;Check(volumeStore.Save(),"Salva volume fino");
 var reopenedVolume=new LibraryStore(Path.Combine(root,"volume"));Check(reopenedVolume.Settings.VideoVolumePercent==.1&&reopenedVolume.Settings.VideoMuted,"Reabrir preserva volume fino e silêncio");
 var otherWindow=new LibraryStore(Path.Combine(root,"volume"));volumeStore.Settings.VideoVolumePercent=.2;volumeStore.Save();otherWindow.Settings.VideoLoop=false;otherWindow.Save();Check(new LibraryStore(Path.Combine(root,"volume")).Settings.VideoVolumePercent==.2,"Outra janela não sobrescreve volume recente");
 // Stationary host: the native plane uses viewport coordinates at all zoom levels.
 foreach(var dpi in new[]{1d,1.25,1.5,2d})foreach(var portrait in new[]{false,true})
 {
  uint w=portrait?720u:1920u,h=portrait?1280u:1080u;
  var previous=(X:0,Y:0,Width:0,Height:0);
  for(int step=1;step<=180;step++)
  {
   double scale=.15+step*.004;
   var place=MediaZoomGeometry.StationaryPlane(w,h,960,540,scale,37,-21,dpi,dpi);
   var clip=MediaZoomGeometry.PlaneClip(place.X,place.Y,place.Width,place.Height,(int)(960*dpi),(int)(540*dpi));
   Check(clip.Left>=0&&clip.Right<=960*dpi&&clip.Top>=0&&clip.Bottom<=540*dpi&&clip.Left<=clip.Right&&clip.Top<=clip.Bottom,"Recorte nativo contido durante zoom/DPI");
   Check(Math.Abs(place.X/dpi+w*scale/2-(480+37))<=.51/dpi,"Centro estável ao cruzar a borda horizontal");
   Check(Math.Abs(place.Y/dpi+h*scale/2-(270-21))<=.51/dpi,"Centro estável ao cruzar a borda vertical");
   if(step>1)Check(place.Width>=previous.Width&&place.Height>=previous.Height,"Plano cresce sem inversão durante zoom");
   previous=place;
  }
 }
 var offscreen=MediaZoomGeometry.PlaneClip(3000,-500,100,100,960,540);
 Check(offscreen.Left==offscreen.Right&&offscreen.Top==offscreen.Bottom,"Plano fora da janela tem recorte vazio");
 Check(MediaZoomGeometry.PlaneClip(0,0,1920,1080,640,360)==(0,0,640,360),"Redimensionar recalcula recorte mesmo sem mover plano");
 foreach(var anchor in new[]{(-300d,100d),(210d,-170d),(0d,0d)})
 {
  double fromScale=.8,x=45,y=-17,nextScale=1.7;
  var dest=MediaZoomGeometry.AnchorTarget(fromScale,x,y,nextScale,anchor.Item1,anchor.Item2);
  for(int f=0;f<=20;f++)
  {
   double t=f/20d,scale=fromScale+(nextScale-fromScale)*t;
   double px=x+(dest.X-x)*t,py=y+(dest.Y-y)*t;
   Check(Math.Abs((anchor.Item1-px)/scale-(anchor.Item1-x)/fromScale)<1e-7&&Math.Abs((anchor.Item2-py)/scale-(anchor.Item2-y)/fromScale)<1e-7,"Mover cursor durante zoom preserva nova âncora em cada quadro");
  }
 }
 // The new damped zoom accelerates from rest and preserves the cursor anchor.
 var zoomFirst=MediaZoomGeometry.Damped(1,0,1.1,1d/120);
 var zoomSecond=MediaZoomGeometry.Damped(zoomFirst.Value,zoomFirst.Velocity,1.1,1d/120);
 Check(zoomFirst.Value>1&&zoomSecond.Value-zoomFirst.Value>zoomFirst.Value-1,"Zoom acelera gradualmente a partir do repouso");
 foreach(int fps in new[]{30,60,120,144})
 {
  double z=.8,zv=0,x=45,xv=0,y=-17,yv=0;
  var destination=MediaZoomGeometry.AnchorTarget(z,x,y,1.7,210,-170);
  for(int i=0;i<fps;i++)
  {
   (z,zv)=MediaZoomGeometry.Damped(z,zv,1.7,1d/fps);
   (x,xv)=MediaZoomGeometry.Damped(x,xv,destination.X,1d/fps);
   (y,yv)=MediaZoomGeometry.Damped(y,yv,destination.Y,1d/fps);
   Check(z>=.8&&z<=1.7,"Zoom amortecido sem ultrapassar destino");
   Check(Math.Abs((210-x)/z-(210-45)/.8)<1e-7&&Math.Abs((-170-y)/z-(-170+17)/.8)<1e-7,"Âncora estável no zoom amortecido");
  }
  Check(Math.Abs(z-1.7)<1e-9&&Math.Abs(zv)<1e-7,"Zoom amortecido converge em diferentes frequências");
 }
 var noTime=MediaZoomGeometry.Damped(1,.25,2,0);Check(noTime==(1d,.25),"Quadro sem tempo não muda valor/velocidade");
 // Native host and plane can round differently by a pixel at fractional DPI.
 Check(MediaZoomGeometry.CoverHost(0,0,527,936,528,937)==(0,0,528,937),"Fecha fresta clara de um pixel à direita e embaixo");
 Check(MediaZoomGeometry.CoverHost(1,1,528,937,528,937)==(0,0,528,937),"Origem arredondada não deixa borda superior/esquerda");
 Check(MediaZoomGeometry.CoverHost(-480,-270,1920,1080,960,540)==(-480,-270,1920,1080),"Cobertura não muda plano ampliado que já preenche o host");
 foreach(double dpi in new[]{1d,1.25,1.5,2d})foreach(var dimensions in new[]{(720u,1280u),(1920u,1080u)})foreach(double scale in new[]{.333,.731,1d,1.777})foreach(double pan in new[]{-53.3,0d,91.7})
 {
  var view=MediaZoomGeometry.Visible(dimensions.Item1,dimensions.Item2,960,540,scale,pan,pan/2);
  if(!view.Visible)continue;
  var plane=MediaZoomGeometry.NativePlane(dimensions.Item1,dimensions.Item2,960,540,scale,pan,pan/2,dpi,dpi);
  foreach(int rounding in new[]{-1,0,1})
  {
   int hw=Math.Max(1,(int)Math.Round(view.Width*dpi)+rounding),hh=Math.Max(1,(int)Math.Round(view.Height*dpi)+rounding);
   var covered=MediaZoomGeometry.CoverHost(plane.X,plane.Y,plane.Width,plane.Height,hw,hh);
   Check(covered.X<=0&&covered.Y<=0&&covered.X+covered.Width>=hw&&covered.Y+covered.Height>=hh,"Plano cobre os quatro lados do host em DPI/zoom fracionário");
  }
 }
 foreach(var dimensions in new[]{(720d,1280d),(1920d,1080d),(1000d,1000d),(3000d,500d)})foreach(var viewport in new[]{(640d,480d),(1280d,720d),(1920d,1080d)})foreach(int angle in new[]{0,90,180,270})
 {
  var rotated=ImageGeometry.RotatedSize(dimensions.Item1,dimensions.Item2,angle);
  double scale=ImageGeometry.FitScale(dimensions.Item1,dimensions.Item2,viewport.Item1,viewport.Item2,angle);
  double y=ImageGeometry.TopOffset(rotated.Height,scale,viewport.Item2);
  Check(Math.Abs(viewport.Item2/2+y-rotated.Height*scale/2)<1e-9,"Ajuste inicial sem espaço superior em proporções e rotações diferentes");
  Check(rotated.Height*scale<=viewport.Item2+.000001&&rotated.Width*scale<=viewport.Item1+.000001,"Alinhar ao topo preserva todo o conteúdo e proporção");
 }
 // Zoom integration: cursor anchoring, convergence, reversal and frame-rate independence.
 foreach(int fps in new[]{30,60,144})
 {
  var motion=new VideoZoomMotion();double z=.6,x=12,y=-25;
  motion.Wheel(z,x,y,360,210,-170,4);
  double sourceX=(210-x)/z,sourceY=(-170-y)/z,previous=z;
  for(int i=0;i<fps;i++)
  {
   (z,x,y)=motion.Step(1d/fps);
   Check(z>=previous-1e-10&&z<=.6*Math.Pow(1.1,3)+1e-10,"Zoom progride sem ultrapassar destino");
   Check(Math.Abs(sourceX*z+x-210)<1e-8&&Math.Abs(sourceY*z+y+170)<1e-8,"Zoom mantém cursor ancorado em cada quadro");
   previous=z;
  }
  Check(!motion.Active&&Math.Abs(z-.6*Math.Pow(1.1,3))<1e-8,"Zoom converge em 30/60/144 Hz");
  motion.Wheel(z,x,y,120,210,-170,4);(z,x,y)=motion.Step(1d/fps);
  double before=z;
  motion.Wheel(z,x,y,-120,-100,50,4);(z,x,y)=motion.Step(1d/fps);
  Check(z<before,"Inverter roda responde a partir do quadro exibido");
  motion.Stop();Check(!motion.Active,"Iniciar arraste pode interromper zoom sem animação residual");
 }
 // A video drag must never steal the release of a floating caption button.
 var gesture=new VideoDragState();gesture.Start(42);
 var movieMove=gesture.Route(0x0200,true,true);
 Check(movieMove.Kind==VideoDragState.Action.Move&&!movieMove.Consume&&gesture.Owner==42,"Arraste de vídeo mantém roteamento de movimento");
 var closeRelease=gesture.Route(0x0202,true,false);
 Check(closeRelease.Kind==VideoDragState.Action.Cancel&&!closeRelease.Consume&&gesture.Owner==0,"Soltar sobre X de janela flutuante é encaminhado ao botão");
 Check(!gesture.Route(0x0202,true,false).Consume,"Clique seguinte no X não encontra arraste preso");
 gesture.Start(42);
 for(int i=0;i<20;i++)Check(gesture.Route(0x0200,true,true).Kind==VideoDragState.Action.Move&&gesture.Owner==42,"Arraste interceptado permanece ativo até evento de soltura");
 gesture.Start(42);var release=gesture.Route(0x0202,true,true);
 Check(release.Kind==VideoDragState.Action.End&&release.Consume&&gesture.Owner==0,"Soltar dentro do vídeo encerra somente o gesto do vídeo");
 gesture.Start(42);Check(gesture.Route(0x0200,false,true).Kind==VideoDragState.Action.Cancel,"Janela desativada cancela arraste");
 gesture.Start(42);Check(gesture.Route(0x0201,true,true).Kind==VideoDragState.Action.Cancel&&gesture.Owner==0,"Novo clique não herda captura anterior");
 // A sequence of frames must converge without overshoot and preserve the anchor.
 double animated=1,ax=0,ay=0;
 var goal=MediaZoomGeometry.At(1,0,0,200,-100,480);
 for(int frame=0;frame<120;frame++)
 {
  double f=MediaZoomGeometry.SmoothFraction(1d/60);
  animated+=(goal.Scale-animated)*f;ax+=(goal.X-ax)*f;ay+=(goal.Y-ay)*f;
  Check(animated>=1&&animated<=goal.Scale,"Zoom suave sem ultrapassar destino");
  Check(Math.Abs((200-ax)/animated-200)<1e-7&&Math.Abs((-100-ay)/animated+100)<1e-7,"Âncora preservada durante animação");
 }
 Check(Math.Abs(animated-goal.Scale)<1e-9,"Zoom suave converge");
 double remain30=Math.Pow(1-MediaZoomGeometry.SmoothFraction(1d/30),30);
 double remain144=Math.Pow(1-MediaZoomGeometry.SmoothFraction(1d/144),144);
 Check(Math.Abs(remain30-remain144)<1e-12,"Suavização independente da frequência");
 Check(MediaZoomGeometry.SmoothFraction(0)==0,"Sem tempo decorrido não há salto");
 var forward=MediaZoomGeometry.At(1,0,0,0,0,120);
 Check(Math.Abs(MediaZoomGeometry.At(forward.Scale,forward.X,forward.Y,0,0,-120).Scale-1)<1e-9,"Zoom reversível");
 Check(MediaZoomGeometry.At(.01,0,0,0,0,-120).Scale==.01&&MediaZoomGeometry.At(30,0,0,0,0,120).Scale==30,"Limites de zoom iguais aos das imagens");
 // The decoded point under the cursor must be invariant, not merely the displayed percentage.
 foreach(var old in new[]{.01,.5,1d,5d,30d})foreach(var delta in new[]{-120,-15,15,120})
 {
  var next=MediaZoomGeometry.At(old,70,-25,200,-100,delta);
  Check(Math.Abs((200-next.X)/next.Scale-(200-70)/old)<1e-7&&Math.Abs((-100-next.Y)/next.Scale-(-100+25)/old)<1e-7,"Zoom mantém o pixel sob o cursor: "+old+" / "+delta);
  Check(next.Scale>=.01&&next.Scale<=30,"Zoom respeita os mesmos limites das imagens");
 }
 Check(MediaZoomGeometry.DisplaySize(1920,1080,1,1,5)==(1080u,1920u),"Vídeo de celular girado usa dimensões de exibição");
 Check(MediaZoomGeometry.DisplaySize(720,576,16,15,0)==(768u,576u),"Proporção de pixel SAR é considerada");
 foreach(var dims in new[]{(720u,1280u),(1920u,1080u),(3840u,2160u)})foreach(var dpi in new[]{1d,1.25,1.5,2d})
 {
  var max=MediaZoomGeometry.MaximumVideoScale(dims.Item1,dims.Item2,dpi,dpi);
  var limited=MediaZoomGeometry.At(1,0,0,150,100,12000,max);
  var pos=MediaZoomGeometry.NativePlane(dims.Item1,dims.Item2,960,540,limited.Scale,limited.X,limited.Y,dpi,dpi);
  Check(pos.Width<=8192&&pos.Height<=8192,"Plano de vídeo limitado em pixels físicos: "+dims+" / "+dpi);
  Check(Math.Abs((150-limited.X)/limited.Scale-150)<1e-7,"Limite de zoom não desloca o ponto sob o cursor");
  double viewportX=(960-dims.Item1*limited.Scale)/2+limited.X;
  var visible=MediaZoomGeometry.Visible(dims.Item1,dims.Item2,960,540,limited.Scale,limited.X,limited.Y);
  Check(Math.Abs((visible.Left+pos.X/dpi)-viewportX)<=1/dpi,"Janela filha mantém a posição do quadro completo ao limitar");
 }
 var nativePlane=MediaZoomGeometry.NativePlane(1920,1080,960,540,1,0,0,1,1);
 Check(nativePlane==(-480,-270,1920,1080),"Zoom 100% move o quadro inteiro e não altera recorte no decodificador");
 var movedPlane=MediaZoomGeometry.NativePlane(1920,1080,960,540,1,100,50,1,1);
 Check(movedPlane.Width==nativePlane.Width&&movedPlane.Height==nativePlane.Height&&movedPlane.X-nativePlane.X==100&&movedPlane.Y-nativePlane.Y==50,"Arraste altera somente posição, mantendo tamanho do vídeo");
 var fitVideo=MediaZoomGeometry.Visible(1920,1080,960,540,.5,0,0);
 Check(fitVideo.Visible&&fitVideo.Crop==null&&fitVideo.Left==0&&fitVideo.Top==0&&fitVideo.Width==960&&fitVideo.Height==540,"Ajustar mostra o quadro inteiro sem recorte");
 var originalVideo=MediaZoomGeometry.Visible(1920,1080,960,540,1,0,0);
 Check(originalVideo.Crop=="960x540+480+270","100% mostra pixels originais e recorta somente o excedente");
 var smallVideo=MediaZoomGeometry.Visible(1920,1080,960,540,.1,0,0);
 Check(smallVideo.Crop==null&&smallVideo.Width==192&&smallVideo.Left==384,"Reduzir abaixo do ajuste deixa margens pretas como nas imagens");
 Check(!MediaZoomGeometry.Visible(1920,1080,960,540,1,5000,0).Visible,"Arraste fora da área não desenha HWND sobre os controles");
 var movedVideo=MediaZoomGeometry.Visible(1920,1080,960,540,1,480,270);
 Check(movedVideo.Crop=="960x540+0+0","Arrastar para baixo/direita revela o canto superior esquerdo");
 Check(!MediaZoomGeometry.Visible(0,1080,960,540,1,0,0).Visible,"Sem dimensões de vídeo não gera geometria inválida");
 foreach(var factor in new[]{.01,.1,.5,1d,4d,30d})foreach(var pan in new[]{-5000d,-300d,0d,300d,5000d})
 {
  var v=MediaZoomGeometry.Visible(1920,1080,960,540,factor,pan,pan/2);
  Check(!v.Visible||(v.Left>=0&&v.Top>=0&&v.Left+v.Width<=960.00001&&v.Top+v.Height<=540.00001),"Janela nativa fica contida no viewport: "+factor+" / "+pan);
 }
 Check(PlaybackControls.WheelDelta(0x00780000)==120&&PlaybackControls.WheelDelta(0xff880000)==-120,"Delta nativo da roda preserva sinal");
 Check(PlaybackControls.WheelDelta(0x000f0000)==15,"Roda de alta resolução preserva delta parcial");
 Check(PlaybackControls.WheelInside(-1800,-900,-1920,-1080,0,0),"Vídeo em monitor com coordenadas negativas");
 Check(!PlaybackControls.WheelInside(0,-900,-1920,-1080,0,0)&&!PlaybackControls.WheelInside(-1800,0,-1920,-1080,0,0),"Bordas externas e controles fora do vídeo não capturam a roda");
 Check(!MediaZoomGeometry.Visible(1920,1080,960,540,double.NaN,0,0).Visible,"Escala inválida não produz geometria nativa");
 foreach(var dimensions in new[]{(1920u,1080u),(1080u,1920u),(3840u,2160u),(641u,481u),(1u,1u)})
 {
  for(int z=11;z<=40;z++)
  {
   var v=MediaZoomGeometry.Visible(dimensions.Item1,dimensions.Item2,640,360,z/10d,51,-17);
   var geometry=v.Crop??$"{dimensions.Item1}x{dimensions.Item2}+0+0";
   var parts=geometry.Split(new[]{'x','+'}).Select(uint.Parse).ToArray();
   Check(parts[0]>0&&parts[1]>0&&parts[0]+parts[2]<=dimensions.Item1&&parts[1]+parts[3]<=dimensions.Item2,"Recorte permanece no quadro: "+dimensions+" / "+z);
  }
 }
 double smallWheel=1;for(int i=0;i<8;i++)smallWheel=MediaZoomGeometry.At(smallWheel,0,0,0,0,15).Scale;
 Check(Math.Abs(smallWheel-MediaZoomGeometry.At(1,0,0,0,0,120).Scale)<1e-9,"Oito deltas parciais equivalem a um passo da roda");
 var image=Path.Combine(root,"Árvore e coração.PNG");File.WriteAllText(image,"fixture para navegação");
 var second=Path.Combine(root,"Foto.jpg");File.WriteAllText(second,"fixture");
 File.WriteAllText(Path.Combine(root,"Relatório.pdf"),"fixture");File.WriteAllText(Path.Combine(root,"Planilha.xlsx"),"fixture");File.WriteAllText(Path.Combine(root,"ignorado.exe"),"fixture");
 var all=FileNavigation.ReadFolder(root,false,CancellationToken.None);Check(all.Length==4,"Lista apenas formatos suportados, incluindo nomes acentuados");
 var images=FileNavigation.ReadFolder(root,true,CancellationToken.None);Check(images.Length==2&&images.Contains(image),"Navegação de imagens não inclui documentos");
 Check(FileNavigation.Neighbor(images[0],images,1)==images[1],"Próxima imagem");
 Check(FileNavigation.Neighbor(images[0],images,-1)==images[^1],"Anterior retorna ao final da pasta");
 Check(FileNavigation.Neighbor(image,new[]{image},1)==null,"Um arquivo não é recarregado em loop");
 var audio=Path.Combine(root,"Música.MP3");var video=Path.Combine(root,"Clipe.mp4");File.WriteAllText(audio,"áudio");File.WriteAllText(video,"vídeo");
 var audioOnlySequence=FileNavigation.ReadAudioFolder(root,CancellationToken.None);Check(audioOnlySequence.Contains(audio)&&!audioOnlySequence.Contains(video),"Abertura e navegação de músicas permanecem disponíveis em sequência própria");
 var media=FileNavigation.ReadMediaFolder(root,CancellationToken.None);
 Check(FileKinds.Kind(audio)=="Áudios"&&!media.Contains(audio)&&media.Contains(video)&&media.Contains(image)&&!media.Any(p=>p.EndsWith(".pdf",StringComparison.OrdinalIgnoreCase)),"Imagens e vídeos compartilham a sequência visual sem áudio ou PDFs");
 using var canceled=new CancellationTokenSource();canceled.Cancel();bool didCancel=false;try{FileNavigation.ReadFolder(root,false,canceled.Token);}catch(OperationCanceledException){didCancel=true;}Check(didCancel,"Cancelamento da leitura de pasta");
 var key=LibraryStore.Key(image);File.AppendAllText(image," alterado");Check(key!=LibraryStore.Key(image),"Cache é invalidado quando arquivo muda");
 Check(File.ReadAllText(image)=="fixture para navegação alterado","Navegação e cache preservam o conteúdo original");
 Check(WorkAreaBounds.FromRectangles(0,0,0,0,1920,1040)==new WorkAreaBounds(0,0,1920,1040),"Maximização reserva barra inferior de 40 pixels");
 Check(WorkAreaBounds.FromRectangles(-1920,0,-1880,0,0,1080)==new WorkAreaBounds(40,0,1880,1080),"Monitor secundário negativo com barra à esquerda");
 Check(WorkAreaBounds.FromRectangles(0,-1440,0,-1400,2560,0)==new WorkAreaBounds(0,40,2560,1400),"Monitor acima do principal com barra no topo");
 Check(WorkAreaBounds.FromRectangles(0,0,0,0,3840,2100)==new WorkAreaBounds(0,0,3840,2100),"Área útil é calculada em pixels físicos, sem escala DPI duplicada");
 var settingsDirectory=Path.Combine(root,"settings");Directory.CreateDirectory(settingsDirectory);
 var preferences=Path.Combine(settingsDirectory,"preferences.json");
 File.WriteAllText(preferences,"{\"Recent\":null,\"Positions\":null,\"LibreOffice\":null,\"CacheLimitMb\":-1}");
 var nulls=new LibraryStore(settingsDirectory);
 Check(nulls.Settings.Recent.Count==0&&nulls.Settings.Positions.Count==0&&nulls.Settings.CacheLimitMb==16,"Campos nulos e limite negativo não impedem a inicialização");
 File.WriteAllText(preferences,"{\"Recent\":[null,\"\",\"Foto.JPG\",\"foto.jpg\"],\"Positions\":{\"Video.mp4\":1000,\"video.mp4\":2000,\"negativo.mp4\":-10}}");
 var duplicates=new LibraryStore(settingsDirectory);
 Check(duplicates.Settings.Recent.SequenceEqual(new[]{"Foto.JPG"})&&duplicates.Settings.Positions.Count==1&&duplicates.Settings.Positions["VIDEO.MP4"]==2000,"Histórico inválido é filtrado; posições com caixa duplicada são preservadas sem exceção");
 File.WriteAllText(preferences,"{JSON inválido");
 Check(new LibraryStore(settingsDirectory).Settings.Recent.Count==0,"JSON corrompido usa preferências padrão");
 var a=new LibraryStore(settingsDirectory);var b=new LibraryStore(settingsDirectory);
 a.Settings.VideoVolume=30;b.Settings.VideoVolume=70;
 var saves=await Task.WhenAll(Task.Run(()=>Enumerable.Range(0,30).All(_=>a.Save())),Task.Run(()=>Enumerable.Range(0,30).All(_=>b.Save())));
 var saved=System.Text.Json.JsonDocument.Parse(File.ReadAllText(preferences));
 Check(saves.All(v=>v)&&new[]{30d,70d}.Contains(saved.RootElement.GetProperty("VideoVolume").GetDouble()),"Duas instâncias salvam sem colidir no arquivo temporário nem corromper JSON");saved.Dispose();
 File.WriteAllText(preferences,"[]");Check(new LibraryStore(settingsDirectory).Save(),"Preferências JSON com tipo incorreto são recuperadas ao salvar");
 var first=new LibraryStore(settingsDirectory);var other=new LibraryStore(settingsDirectory);
 first.Settings.VideoVolume=7;first.Settings.Recent.Add("Árvore.jpg");first.Settings.Positions["a.mp4"]=123;Check(first.Save(),"Primeira janela salva alterações próprias");
 other.Settings.TextFontSize=20;other.Settings.Recent.Add("B.docx");other.Settings.Positions["b.mp4"]=456;Check(other.Save(),"Segunda janela salva a partir de preferências antigas");
 var merged=new LibraryStore(settingsDirectory);
 Check(merged.Settings.VideoVolume==7&&merged.Settings.TextFontSize==20,"Alterações independentes de duas janelas são mescladas");
 Check(merged.Settings.Positions["a.mp4"]==123&&merged.Settings.Positions["b.mp4"]==456,"Posições de arquivos diferentes sobrevivem à concorrência");
 Check(merged.Settings.Recent.Contains("Árvore.jpg")&&merged.Settings.Recent.Contains("B.docx"),"Recentes das duas janelas são preservados");
 var legacyPrefix="startup-"+Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(AppContext.BaseDirectory)))[..12]+"-";
 var legacyMarker=Path.Combine(Path.GetTempPath(),"RPMViewer",legacyPrefix+"legacy-test-"+Guid.NewGuid().ToString("N")+".pending");Directory.CreateDirectory(Path.GetDirectoryName(legacyMarker)!);File.WriteAllText(legacyMarker,"99999999");
 StartupRecovery.Begin();
 Check(!StartupRecovery.SafeMode,"Falha de versão anterior não desativa efeitos da versão corrigida");File.Delete(legacyMarker);
 var prefix=legacyPrefix+typeof(StartupRecovery).Assembly.GetName().Version+"-";
 var own=Path.Combine(Path.GetTempPath(),"RPMViewer",prefix+Environment.ProcessId+".pending");
 Check(File.Exists(own),"Marcador de inicialização pertence ao próprio processo");
 var sibling=Path.Combine(Path.GetDirectoryName(own)!,prefix+"sibling.pending");File.WriteAllText(sibling,Environment.ProcessId.ToString());StartupRecovery.Complete();
 Check(!File.Exists(own)&&File.Exists(sibling),"Fechar uma janela não apaga marcador de outra janela");File.Delete(sibling);
 var unwritable=Path.Combine(root,"write-failure");var blockedStore=new LibraryStore(unwritable);Directory.Delete(unwritable,true);File.WriteAllText(unwritable,"preservar");
 Check(!blockedStore.Save()&&!string.IsNullOrEmpty(blockedStore.LastSaveError)&&File.ReadAllText(unwritable)=="preservar","Falha de gravação não derruba a aplicação nem altera o obstáculo existente");
 var blockedApplication=Path.Combine(root,"blocked-app");File.WriteAllText(blockedApplication,"preservar");
 var fallback=DataDirectory.Select(blockedApplication,true);
 try{Check(fallback!=Path.Combine(blockedApplication,"Dados")&&Directory.Exists(Path.Combine(fallback,"Cache")),"Pasta portátil inacessível seleciona alternativa gravável");}
 finally{Directory.Delete(fallback,true);}
 var fits=new[]{(4000d,6000d,1280d,720d,0),(6000d,4000d,1280d,720d,0),(4000d,6000d,720d,1280d,90),(12000d,1000d,1920d,1080d,0),(1000d,12000d,1920d,1080d,270),(640d,480d,1920d,1080d,180)};
 foreach(var fit in fits)
 {
  double scale=ImageGeometry.FitScale(fit.Item1,fit.Item2,fit.Item3,fit.Item4,fit.Item5);
  var bounds=ImageGeometry.RotatedSize(fit.Item1,fit.Item2,fit.Item5);
  Check(bounds.Width*scale<=fit.Item3+.0001&&bounds.Height*scale<=fit.Item4+.0001,$"Imagem inteira cabe no viewport: {fit.Item1}×{fit.Item2}, rotação {fit.Item5}°");
 }
 var fill=ImageGeometry.FitScale(4000,6000,1280,720,0,true);
 Check(fill>ImageGeometry.FitScale(4000,6000,1280,720,0),"Preencher é explícito e distinto de Ajustar sem corte");
 Check(ImageGeometry.FitScale(4000,6000,0,0,0)==1,"Viewport ainda sem layout não produz escala inválida");
 var pePath=Path.Combine(root,"native-fixture.dll");var peBytes=new byte[1024];using(var memory=new MemoryStream(peBytes))using(var writer=new BinaryWriter(memory)){writer.Write((ushort)0x5A4D);memory.Position=60;writer.Write((uint)128);memory.Position=128;writer.Write((uint)0x4550);writer.Write((ushort)0x8664);writer.Write((ushort)1);memory.Position=148;writer.Write((ushort)0);memory.Position=168;writer.Write((uint)512);writer.Write((uint)512);}File.WriteAllBytes(pePath,peBytes);PeFile.Validate(pePath);Check(true,"Verificador aceita PE com seções completas");using(var truncated=new FileStream(pePath,FileMode.Open,FileAccess.Write))truncated.SetLength(800);bool rejected=false;try{PeFile.Validate(pePath);}catch(InvalidDataException){rejected=true;}Check(rejected,"Verificador rejeita DLL truncada antes de iniciar o motor");
 var thumbText=Path.Combine(root,"Prévia çãõ.txt");File.WriteAllText(thumbText,"ação\r\ncoração\tvalor",new System.Text.UTF8Encoding(true));var originalThumb=File.ReadAllBytes(thumbText);
 Check(ThumbnailText.Read(thumbText)=="ação\ncoração\tvalor","Miniatura lê acentos e normaliza CRLF sem perder conteúdo");
 Check(File.ReadAllBytes(thumbText).SequenceEqual(originalThumb),"Prévia de texto não modifica o original");
 File.WriteAllText(thumbText,"Olá\nInformação",System.Text.Encoding.Unicode);Check(ThumbnailText.Read(thumbText)=="Olá\nInformação","Miniatura detecta BOM UTF-16");
 System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);File.WriteAllText(thumbText,"Coração e ação",System.Text.Encoding.GetEncoding(1252));Check(ThumbnailText.Read(thumbText)=="Coração e ação","Miniatura usa Windows-1252 quando UTF-8 é inválido");
 File.WriteAllText(thumbText,string.Join("\n",Enumerable.Repeat(new string('a',200),1000)));var limitedPreview=ThumbnailText.Read(thumbText);Check(limitedPreview.Split('\n').Length==32&&limitedPreview.Split('\n').All(l=>l.Length==100),"Miniatura de texto limita leitura e quantidade de linhas/caracteres exibidos");
 File.WriteAllBytes(thumbText,new byte[]{0,1,2,3,4,5,6});bool thumbnailBinaryRejected=false;try{ThumbnailText.Read(thumbText);}catch(InvalidDataException){thumbnailBinaryRejected=true;}Check(thumbnailBinaryRejected,"Miniatura não trata binário como código-fonte");
 File.WriteAllText(thumbText,"<script>não executar</script>");Check(ThumbnailText.Read(thumbText)=="<script>não executar</script>","HTML na miniatura é texto literal, preservando as marcações");
 Check(ContentSearch.Next("ação texto AÇÃO","ação",0)==0,"Pesquisa encontra conteúdo acentuado");
 Check(ContentSearch.Next("ação texto AÇÃO","ação",4)==11,"Pesquisa continua após a seleção sem distinguir maiúsculas");
 Check(ContentSearch.Next("um dois um","um",10)==0,"Pesquisa retorna ao início após a última ocorrência");
 Check(ContentSearch.Next("arquivo","ausente",0)==-1,"Pesquisa informa ausência sem inventar resultado");
 Check(ContentSearch.Next("arquivo","",0)==-1,"Consulta vazia não gera seleção infinita");
 Check(ContentSearch.Next("arquivo","ar",-100)==0,"Pesquisa limita posição inicial inválida");
 Check(OnlinePlayback.IsDirect(new Uri("https://exemplo.test/LIVE.M3U8?token=abc")),"HLS com assinatura e extensão maiúscula é mídia direta");
 Check(OnlinePlayback.IsDirect(new Uri("https://exemplo.test/live.mpd")),"DASH é encaminhado ao player direto");
 Check(!OnlinePlayback.IsDirect(new Uri("https://www.twitch.tv/canal")),"Página de canal é encaminhada ao navegador de plataforma");
 Check(!OnlinePlayback.IsDirect(new Uri("https://exemplo.test/assistir?video=live.m3u8")),"Extensão em query não transforma página em stream");
 Check(OnlinePlayback.IsAdvertising(new Uri("https://securepubads.g.doubleclick.net/ads")),"Filtro reconhece subdomínio de publicidade");
 Check(OnlinePlayback.IsAdvertising(new Uri("https://googlesyndication.com/ads")),"Filtro reconhece domínio publicitário exato");
 Check(!OnlinePlayback.IsAdvertising(new Uri("https://doubleclick.net.outro.test/video")),"Filtro não bloqueia domínio com sufixo diferente");
 Check(!OnlinePlayback.IsAdvertising(new Uri("https://cdn.googlevideo.com/playback")),"Filtro não bloqueia o domínio de conteúdo do vídeo");
 TextDocumentChecks.Run(root,Check);
 WorkbookChecks.Run(root,Check);
 AlbumArtChecks.Run(root,Check);
 XamlResourcesChecks.Run(Check);
 Console.WriteLine($"{checks} verificações passaram.");
}finally{Directory.Delete(root,true);}
