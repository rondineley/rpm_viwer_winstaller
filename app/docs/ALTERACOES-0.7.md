# RPM Viewer 0.7.0

## Janela

A maximização agora trata WM_GETMINMAXINFO usando rcWork do monitor atual, em pixels físicos. Isso reserva a área da barra de tarefas e evita usar dimensões do monitor principal em telas secundárias. A dimensão mínima é limitada à área disponível. O botão de expandir e F11 ocultam a moldura do aplicativo, mantendo a área reservada pelo Windows e, em vídeos, a faixa de reprodução. Esc retorna. A opção de ocultação automática da barra de tarefas continua sendo uma preferência do Windows.

## Vídeos

Uma única faixa inferior de 48 pixels, sem o rodapé de ferramentas de imagens. Reproduzir/pausar, tempo decorrido, uma linha do tempo expansível, duração, silenciar, volume fino, menu e expandir. Velocidade, repetir, trilhas, legendas e SRT ficam no menu. Os controles de imagem e impressão não aparecem no cabeçalho de vídeo.

## Abertura

- O arquivo começa a abrir sem aguardar a enumeração da pasta. Falhas ao listar a pasta não impedem a visualização do arquivo escolhido.
- A navegação reutiliza por até três segundos a lista da mesma pasta.
- JPG/JPEG, PNG, BMP e TIFF usam decodificação WIC em segundo plano e exibição WPF nativa. Não iniciam WebView2. Orientação EXIF é aplicada visualmente; TIFF continua restrito à primeira página.
- GIF animado e WEBP continuam no WebView2; PDF e texto também usam o navegador. O ambiente WebView2 é compartilhado.
- O motor LibVLC é inicializado em uma tarefa e reaproveitado durante a sessão. O encerramento dos players antigos ocorre fora da interface.

Não há percentual de melhoria ou tempo prometido: é necessário medir no Windows. Disco, codec, resolução e primeira abertura afetam o resultado. Word/PowerPoint/ODS ainda dependem de LibreOffice e da conversão local.

## Validação

C# e XAML compilados; 12 testes .NET (incluindo quatro cenários da área útil), 12 verificações do script de imagens usado por GIF/WEBP e quatro verificações de associação. São testes de lógica, sem execução WPF ou vídeo no Windows. O ZIP portátil foi conferido. Testar no Windows: barra em diferentes posições/DPI, F11/Esc, arraste da linha do tempo, reprodução/legendas, imagens orientadas, abertura sucessiva e primeira abertura após reiniciar.
