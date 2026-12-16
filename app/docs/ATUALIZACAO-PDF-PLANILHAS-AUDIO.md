# PDF, planilhas e áudio

- PDF usa por padrão o leitor WebView2 incluído, com impressão pelo ícone
  superior ou no menu. O menu também oferece o leitor nativo alternativo.
  A correção para páginas em branco ainda precisa de confirmação no Windows.
- XLSX é visualizado em uma grade somente leitura. O botão e o menu de contexto
  abrem o arquivo original para editar no LibreOffice Calc, que deve ser
  instalado separadamente ou configurado no menu. O Calc executa fórmulas que
  suporta; sua compatibilidade com Excel não é perfeita. Salvar no Calc altera
  o arquivo original. Reabra-o no RPM Viewer depois de editar para atualizar.
  O perfil criado para o Calc configura alta segurança de macros e atualizações
  de vínculos, mas o editor externo é um processo independente.
- MP3, WAV, FLAC, M4A, AAC, OGG, OPUS, WMA e AIFF são encaminhados ao motor
  LibVLC incluído. Suporte real depende do codec e do arquivo; DRM não é suportado.
- O aplicativo não implementa edição ou recálculo de fórmulas na própria grade,
  nem reproduz todos os menus e painéis do Excel.

Compilação cruzada para Windows x64 e testes automatizados de lógica executados
em Linux. A exibição/ impressão de PDF, a execução do Calc e a reprodução de
áudio não foram testadas em Windows nesta compilação.
