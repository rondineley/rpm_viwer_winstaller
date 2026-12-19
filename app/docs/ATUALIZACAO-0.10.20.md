# RPM Viewer 0.10.20 — clique no X

Relato: às vezes clicar no X não fechava o programa. Identificados dois riscos no caminho de entrada: a janela flutuante tinha fundo com alpha zero, deixando regiões transparentes passarem cliques à janela nativa abaixo; e um arraste de vídeo ativo podia consumir MouseUp sobre controles de outra janela.

Correção: área de hit-test do cabeçalho e dos três botões usa alpha mínimo não nulo, visualmente quase transparente. Assim, o retângulo do botão é clicável, não somente os pixels do ícone. O gesto de vídeo agora cancela ao entrar em outra janela, ao perder a ativação ou ao detectar botão já solto; o evento destinado ao cabeçalho é encaminhado, não consumido. Um novo clique não herda um arraste incompleto. A aplicação usa OnMainWindowClose para encerrar quando a janela principal efetivamente fecha, mesmo existindo a janela auxiliar do cabeçalho.

Pedidos repetidos de fechamento são ignorados enquanto uma confirmação está aberta, evitando reentrância. As confirmações de alterações não salvas continuam funcionando: Cancelar mantém o documento aberto. Não há encerramento forçado nem alterações em outras instâncias. Mantém mídia alinhada ao topo, volume e demais configurações.

Referência primária sobre alpha zero em layered windows: https://learn.microsoft.com/en-us/windows/win32/winmsg/window-features#layered-windows . A revisão do código identifica os caminhos de falha, mas não substitui reprodução visual no Windows.

Feche o programa antes de atualizar uma instalação completa 0.10.0 a 0.10.19. Sem execução gráfica/instalação no Windows neste ambiente; conferir a área inteira do X, arrastar/soltar sobre ele, F11, minimizar/restaurar, documentos não salvos e múltiplas instâncias.
