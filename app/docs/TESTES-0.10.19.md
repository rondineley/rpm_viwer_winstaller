# Validação 0.10.19

## Compilação e testes

Compilação Release self-contained Windows x64 concluída sem erros. 9552 verificações do núcleo passaram, incluindo ajuste ao topo para proporções, tamanhos de janela e rotações diferentes sem recorte ou distorção. Mais 24 verificações do script real do leitor alternativo de imagens passaram em ambiente Node com DOM simulado (proporções/rotação/ajuste/preenchimento). Esse teste não usa um navegador real e não valida a renderização WebView2.

## Revisão da camada superior

A linha reservada do cabeçalho é zero no modo de mídia; fotos/vídeos em ajuste inicial usam deslocamento vertical que alinha a borda superior a zero. O cabeçalho real é hospedado numa janela transparente pertencente à principal, sem Topmost global, sem item na barra de tarefas, reposicionada ao mover/redimensionar/restaurar. Em documentos/Início retorna ao painel original. O hook de mouse ignora janelas pertencentes separadas (incluindo o cabeçalho) ao iniciar gesto, para preservar cliques nos botões de janela. Diálogos comuns de arquivo/pasta recebem a janela principal como proprietária.

## Pendências no Windows

Sem execução gráfica ou instalação no Windows. Validar abrir JPG/GIF/WebP e MP4 vertical/horizontal, Ctrl+0, rotação, zoom/arraste, botões de janela, minimizar/restaurar, F11/Esc, mover entre monitores/DPI, Alt+Tab, diálogo de abrir arquivo e alternância mídia/documento/Início. A prévia gerada por IA não é captura do aplicativo nem prova de funcionamento. Conferir também ordem de janelas e foco do cabeçalho flutuante.
