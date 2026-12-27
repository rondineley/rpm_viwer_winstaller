# Atualização 0.10.30 — fundo mais transparente

- Nova preferência MediaTransparencyPercent, com padrão 90 também para instalações anteriores. Reduz a camada escura extra do RPM de 64% para 10% no método de compatibilidade; no Desktop Acrylic do Windows 11, a camada extra passa de cerca de 22,4% para 3,5%.
- Menu ⋯ → Transparência do fundo: Máxima · 98%, Muito transparente · 90%, Equilibrado · 75% e Mais escuro · 40%. Escolha salva localmente.
- O percentual controla a camada do aplicativo, não mede a translucidez final do material do Windows. Em Máxima, o escurecimento extra é 2% (0,7% quando combinado com acrílico do sistema). O material nativo continua sujeito às políticas e tintura próprias do Windows.
- No método Accent de compatibilidade, também reduz a tintura solicitada de alfa 48 para 16. Mantém o mecanismo de desfoque e a prioridade DWM no Windows 11.
- Não reduz a opacidade da imagem/vídeo nem dos controles: somente o fundo ao redor da mídia fica mais leve. Texto verde e sombras de contraste preservados.
- Mantém campo legado de intensidade para compatibilidade com versões antigas; volume, brilho, histórico e arquivos originais não são alterados.

Exige base completa 0.10.0 a 0.10.29. Feche o aplicativo antes de atualizar. Para o maior efeito, selecione Máxima · 98% no menu.

A aparência ainda precisa ser conferida no Windows; este ambiente Linux não executa WPF/DWM. Efeitos de transparência desativados, alto contraste e limitações do compositor podem manter a alternativa sólida.
