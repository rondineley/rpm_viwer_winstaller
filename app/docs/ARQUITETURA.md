# Arquitetura — 0.6.0

WPF/.NET 8 x64 para janela nativa e integração com arquivos locais. A versão simplificada abre um arquivo por vez, sem galeria, abas de arquivos, indexação recursiva ou biblioteca. `MainWindow` contém a janela com chrome personalizado, dois estados visuais: Início com faixa clara e exibição com cabeçalho escuro compacto (48 px), nome do arquivo centralizado e rodapé escuro (48 px). SetDisplayMode alterna os estados e redefine recursos de cor dentro de ViewerHost, sem trocar a identidade dos controles. A faixa clara fica oculta ao abrir arquivos. A tela Início oferece seis filtros de abertura e recentes locais clicáveis. `FileNavigation` enumera apenas a pasta corrente, filtra formatos e determina o vizinho; a enumeração é assíncrona e cancelável. Ao navegar entre imagens, somente imagens entram na lista.

`BrowserViewer` incorpora o WebView2. Imagens ficam em canvas escuro, com setas dentro do conteúdo (não há sobreposição de controles WPF sobre HWND). O rodapé WPF envia comandos de zoom/ajuste/rotação para o script local. As mensagens retornam resolução e percentual de zoom. GIF é animado; TIFF/BMP são convertidos por WIC para PNG local. Para PDF é usado o leitor do runtime, com sua própria barra. HTML/Markdown tem HTML bruto desabilitado e CSP sem scripts. Navegação externa, permissões, downloads e novas janelas são bloqueados. Eventos de teclado são encaminhados por PreviewKeyDown e, em imagens, pelo script; contexto de foco nativo ainda requer teste no Windows.

`VideoViewer` usa LibVLCSharp + DLLs LibVLC incluídas. Controles ficam fora da superfície nativa: play/pause, seek, ±10 segundos, volume quadrático quantizado em passos do motor, mute, velocidade, repetição, trilhas e SRT. Salva posição local. Ao trocar de arquivo, libera player e superfície.

`SheetViewer` usa ExcelDataReader para XLS/XLSX/CSV. Valores são gravados em spool temporário com offsets por linha; DataGrid virtualiza células/linhas. Não executa macros nem recalcula fórmulas. ODS é convertido a PDF. Excel/CSV não possuem impressão integrada nesta versão.

## Office

DOC/DOCX/ODT/PPT/PPTX/ODP/ODS usam LibreOffice instalado localmente, configurado no menu ou em uma distribuição completa `LibreOffice/program/soffice.exe` ao lado do programa. O instalador do RPM não inclui LibreOffice.

1. Chave SHA-256 do caminho, tamanho, data e versão de cache identifica o PDF derivado.
2. Conversões são serializadas e executadas em segundo plano sobre cópia temporária do documento.
3. Um perfil exclusivo configura segurança alta de macros e atualização de vínculos desativada.
4. `soffice --headless --convert-to pdf` é iniciado por ArgumentList, sem shell.
5. stdout/stderr são lidos em paralelo; cancelamento/timeout de dois minutos mata a árvore do processo.
6. O PDF é validado, movido ao cache e a pasta temporária é limpa quando possível.

O original não é alterado. Fontes ausentes, OLE, campos e layouts complexos podem mudar. Não há fidelidade perfeita, diálogo de senha de Office, sandbox ou auditoria contra documentos hostis. Apresentações tornam-se páginas estáticas.

LibreOffice é MPL-2.0 com componentes sob outras licenças; download costuma ter centenas de MB e instalação pode superar 1 GB conforme versão/idioma. Para empacotar, é necessária distribuição completa e preservação dos avisos/fontes exigidos. Referências: https://pt.libreoffice.org/sobre-nos/licencas/ e https://help.libreoffice.org/latest/en-US/text/shared/guide/start_parameters.html .

## Persistência e requisitos

Preferências, recentes e posições de vídeo: `%LOCALAPPDATA%/RPMViewer/preferences.json`. Derivados: `Cache`; perfil WebView2: `WebView2`; conversões: `Work`. Spools `.rows` são removidos ao fechar planilhas quando possível; encerramento abrupto pode deixar temporários. Cache é limpo pelo menu com arquivo fechado. Não há upload próprio de documentos. O comportamento de serviços dos componentes externos não equivale a isolamento de rede dos processos.

.NET 8 self-contained está incluído. Seu suporte termina em novembro de 2026; antes de produção, migrar para .NET 10 LTS e retestar. Remover/desinstalar o programa não toca arquivos de usuário; o desinstalador usa uma lista explícita dos arquivos instalados e preserva dados locais.

## Refinamento 0.5

O cabeçalho usa geometria vetorial inline em XAML. O rodapé posiciona uma barra central com tamanho fixo 380 × 32 e seletor real de zoom. BrowserViewer expõe ZoomAsync com intervalo de 1% a 3000%; o script setZoom respeita os limites e redefine o pan. RotateLeft reutiliza a rotação de visualização sem gravação. O estado de slideshow atualiza o desenho do botão. Copiar usa DataObject com FileDrop e UnicodeText; pin usa Window.Topmost. Esses caminhos precisam de teste de integração em Windows.

## Portátil e vidro fosco — 0.6

DesktopBackdrop usa DWMWA_SYSTEMBACKDROP_TYPE no Windows 11 e uma API de composição de compatibilidade no Windows 10. O WindowChrome recebe vidro estendido; o HwndSource e o WebView2 têm fundo transparente. Não se ativa AllowsTransparency, para manter suporte a HWNDs nativos. As configurações de transparência/alto contraste são respeitadas e há fallback de cor sólida. APIs de compatibilidade e transparência com WebView2 precisam de teste real no Windows.

LibraryStore detecta portable.flag em AppContext.BaseDirectory antes de definir Root. No modo portátil, Root é Dados ao lado do EXE. WebRuntime escolhe WebView2Runtime/msedgewebview2.exe quando disponível e configura UserDataFolder dentro de Dados. No Windows 10, executa icacls somente na pasta do runtime para os dois SIDs AppContainer indicados pela Microsoft; usa ArgumentList e marcador por caminho. Não escreve associações no Registro durante a execução portátil. LibreOffice também aceita o caminho LibreOfficePortable/App/libreoffice/program/soffice.exe.
