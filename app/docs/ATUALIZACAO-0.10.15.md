# Correção 0.10.15

Relato: laterais brancas persistiam na 0.10.14, zoom pouco natural e botões de janela sumiam em tela cheia.

Substituído VideoView WPF de viewport completo por VideoSurface próprio (HwndHost), limitado ao retângulo visível do vídeo. O host é reposicionado de maneira síncrona; o layout termina antes de posicionar o plano filho com o quadro completo. Removidos o recorte SetWindowRgn repetido e a janela separada de overlay da integração anterior. Essa mudança evita reservar uma grande área nativa opaca fora do vídeo. Audio/capa e mensagens usam a camada WPF do aplicativo. Mantém o LibVLC, codecs, atalhos, loop e controles existentes.

Zoom com resposta criticamente amortecida: velocidade mantida entre passos da roda, aceleração a partir do repouso e desaceleração até o destino. Mantém âncora do cursor, limites de escala e botão Centralizar. Arrastar, redimensionar e centralizar interrompem o gesto pendente.

Cabeçalho de 24 unidades permanece visível também em tela cheia de mídia; minimizar, maximizar/restaurar e fechar não são ocultados por F11.

Feche o programa antes de executar o atualizador. Exige instalação completa 0.10.0 a 0.10.14. Não modifica documentos ou preferências. O fundo desfocado permanece condicionado ao compositor/transparência do Windows e à opção do aplicativo.

Sem execução gráfica nem instalação no Windows neste ambiente. As correções anteriores não eliminaram o problema no computador do usuário; a nova abordagem também precisa dessa validação real.
