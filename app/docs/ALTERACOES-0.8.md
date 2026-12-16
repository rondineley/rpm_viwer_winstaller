# RPM Viewer 0.8.0 — AMOLED e enquadramento

## Imagens inteiras ao abrir

O leitor nativo deixou de usar um controle Image com largura/altura originais e RenderTransform posterior. Esse modelo podia sofrer recorte durante o layout antes da redução. O conteúdo agora é desenhado diretamente no viewport com DrawingContext, centralizado e calculado pela área efetivamente disponível. A rotação EXIF continua sendo respeitada.

A abertura usa sempre **Ajustar**, preservando toda a foto. **Preencher — permite recorte** é uma escolha explícita em ⋯ > Exibição da imagem. Tamanho original e zoom podem ultrapassar a área disponível; nesse caso, arraste para navegar. Redimensionar a janela recalcula o ajuste; zoom manual permanece manual.

## Tema AMOLED

Fundo preto opaco (#000000), painéis discretos, acento violeta e ferramentas de 44 pixels. Tela inicial, imagens, vídeo, texto e grade de Excel/CSV usam o tema. Menus contextuais, submenus, zoom, opções de vídeo, tooltips e seletores receberam templates compactos e escuros. A tela inicial mostra Abrir arquivo/Abrir pasta e atalhos por formato. Os controles de imagem ficam ocultos para outros tipos de conteúdo.

O tema atual não usa acrílico: ele privilegia preto sólido. Páginas de PDF/Office mantêm o conteúdo original. Diálogos nativos de arquivos/impressão e mensagens do Windows podem seguir o tema do sistema, não o do aplicativo.

## Otimizações implementadas

- Prévia nativa decodificada com dimensão máxima de 2048 ou 4096 pixels, conforme o viewport/DPI, antes de solicitar resolução integral no zoom. A primeira imagem pode começar com resolução reduzida; os pixels originais são carregados em segundo plano quando necessários.
- Cache de imagens decodificadas por sessão: até oito entradas e orçamento aproximado de 128 MiB de pixels. Arquivo, tamanho e data invalidam a entrada. Limpar cache também esvazia esse armazenamento em memória.
- Até duas decodificações simultâneas, fora da interface, com cancelamento da espera. O codec nativo em execução nem sempre pode ser interrompido.
- Uma nova abertura pelo Explorador tenta encaminhar o caminho para a janela existente, evitando reiniciar os motores e mantendo o cache. Comunicação local por pipe restrito ao usuário atual; se indisponível, abre uma janela independente. É preciso associar a extensão ao EXE desta versão.
- Mantidos o motor LibVLC compartilhado, ambiente WebView2 compartilhado, listagem da pasta em segundo plano e cache de conversão Office.

Não há tempo de abertura prometido nem percentual medido. Primeira inicialização, disco/USB, antivírus, codec e tamanho do arquivo influenciam o resultado. Word/PowerPoint/ODS continuam dependendo da conversão LibreOffice; GIF/WEBP/PDF continuam usando WebView2.

## Validação

- C# e XAML compilados para Windows x64.
- 26 verificações .NET de lógica passaram, incluindo seis geometrias (vertical, horizontal, panorâmica, rotações), distinção Ajustar/Preencher e viewport ainda sem tamanho.
- 12 verificações JS do leitor de GIF/WEBP e quatro de associações passaram.
- Teste de IPC entre dois processos incluído em integration/InstanceChecks. A execução Linux teve bloqueio de sockets pelo ambiente: verificado fallback sem exceção, mas encaminhamento real não validado. No Windows o teste exige o recebimento correto; não é pulado.
- Integridade ZIP conferida.

Não houve execução do WPF no Windows. Ainda validar desenho das imagens/EXIF/DPI, menus por mouse/teclado, encaminhamento de arquivos, consumo real do cache, reprodução e desempenho com arquivos reais. Os testes de geometria não são testes de renderização.
