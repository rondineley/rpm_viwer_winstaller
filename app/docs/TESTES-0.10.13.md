# Validação 0.10.13

Compilação Release Windows x64 concluída. As 7446 verificações automatizadas de regressão passaram. Os testes cobrem geometria/recorte/DPI e outros serviços; não validam a composição gráfica Windows ou a aparência do fundo.

Revisão: VideoView usa Background Transparent; região nativa inicialmente vazia; região real consultada com GetWindowRgn/EqualRgn e reaplicada se alterada externamente; a conferência continua no render mesmo sem gesto. Regiões temporárias liberadas em finally. Preferência de desfoque existente mantida.

Pendentes em Windows: abrir vídeo vertical e horizontal; Ctrl+roda nos dois sentidos; pausar e ampliar; Ctrl+0; arrastar; redimensionar; alternar tela cheia; verificar ausência de preenchimento branco/preto fora do vídeo e preservação do desfoque. Não houve execução gráfica no Windows neste ambiente.
