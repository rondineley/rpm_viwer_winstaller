# Testes — 0.10.24

## Compilação e verificações

- Release autossuficiente Windows x64 compilado.
- 10.096 verificações do núcleo passaram, incluindo 32 verificações novas de posicionamento do painel e das informações em 640/800/1280/1920 px e diferentes alturas: limites da janela, canto direito e ausência de sobreposição.
- Revisão: sem linha Auto reservada abaixo do vídeo; painel fora da árvore de layout da mídia; janela auxiliar sem Topmost; metadados em camada passiva; ocultação na minimização e descarte dos eventos/camadas; percentual de volume/brilho com fontes de binding explícitas.
- Extração do atualizador e comparação do executável, DLL e manifests com a publicação.

## Pendente no Windows

Este ambiente Linux não executou WPF/LibVLC com interface gráfica ou instalação. Testes de geometria não comprovam desfoque nem composição sobre a saída nativa.

Conferir no Windows: painel acima de vídeo reproduzindo/pausado/ampliado; clique nos sliders e botões sem mover o vídeo; teclado e Alt+F4; resolução/duração e posição na pasta corretas; imagens, GIF e link direto; minimização/restauração; arraste entre monitores com DPI diferente; janela de 640 px; troca de arquivo repetida sem janelas auxiliares residuais; alto contraste/transparência desativada com alternativa escura; nenhuma faixa de altura reservada abaixo do vídeo.
