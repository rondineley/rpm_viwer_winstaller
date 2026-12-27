# Atualização 0.10.31 — fundo mais nítido e transparente

- Adiciona modo **Nítido · mais transparente**, padrão também em preferências anteriores que não possuem MediaClearBackdrop. Solicita Accent transparent gradient (estado 2), sem aplicar o desfoque forte/fixo do Desktop Acrylic. Não é um controle graduável de raio: este modo solicita ausência de desfoque nativo, para mostrar melhor o que está atrás da janela.
- Em ⋯ → Efeito do fundo, é possível voltar a **Acrílico · desfoque do Windows**. Ambas as escolhas ficam salvas. Se a chamada de transparência nítida falhar, tenta Acrylic e depois Accent de compatibilidade; diagnóstico informa o mecanismo solicitado.
- Padrão de transparência extra passa a 98% para preferências sem valor. Valores já salvos são respeitados: para tornar uma instalação existente mais transparente, escolha ⋯ → Transparência do fundo → Máxima · 98%.
- Os percentuais representam a camada escura do RPM, não a opacidade final medida do Windows. Máxima adiciona apenas 2% de escurecimento no modo nítido, além da tintura mínima do mecanismo nativo. Imagens, vídeos e controles não recebem redução de opacidade.
- Não usa captura da tela, cópia ampliada da mídia ou mudanças globais no Windows. Volume, brilho, histórico e originais preservados.

## Limitações e validação pendente

O modo nítido usa a API Accent de compatibilidade, sem contrato público de estabilidade. Sucesso da chamada não comprova transparência visual. Políticas, drivers e versões do compositor podem alterar o resultado; é possível voltar ao Acrylic pelo menu. Alto contraste, transparência desativada e modo de recuperação mantêm a alternativa sólida. Não há promessa de raio de desfoque ajustável no DWM.

Referência do material nativo: https://learn.microsoft.com/windows/win32/api/dwmapi/ne-dwmapi-dwm_systembackdrop_type

Requer base completa 0.10.0 a 0.10.30. Feche o aplicativo antes de atualizar. Validação visual e instalação no Windows ainda pendentes neste ambiente Linux.
