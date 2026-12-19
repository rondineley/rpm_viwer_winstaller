# Atualização 0.10.22 — arraste e zoom de vídeos

## Correções

- O arraste interceptado não consulta mais GetAsyncKeyState para decidir se o botão continua pressionado. A consulta podia resultar em cancelamento logo após o clique interceptado. O gesto passa a seguir a sequência observada de pressionar, mover e soltar; mudança de janela, controles sobrepostos ou novo clique continuam cancelando o gesto anterior.
- Mantém o encaminhamento de cliques ao cabeçalho e aos botões: soltar sobre outra janela não é consumido pelo arraste.
- O zoom anima uma única escala logarítmica. A posição é derivada da âncora do cursor em cada quadro, eliminando três animações de eixos independentes. Amortecimento ajustado para uma transição mais gradual, sem alterar a fonte ou reiniciar a reprodução.
- Inverter a roda parte do quadro visível, sem esperar terminar o movimento anterior. Arrastar interrompe a animação no enquadramento atual; Centralizar/Ctrl+0 continua restaurando o ajuste inicial.
- Mantém botões arredondados e as correções de fechamento da versão anterior.

Use a roda (também com Ctrl) para ampliar/reduzir. Segure o botão esquerdo sobre o vídeo e arraste para reposicionar. Os controles de reprodução e janela não são áreas de arraste.

Referência sobre interceptação de eventos: https://learn.microsoft.com/en-us/windows/win32/winmsg/lowlevelmouseproc

Atualizador para uma instalação completa 0.10.0 a 0.10.21. Feche o RPM Viewer antes de atualizar. Preferências e arquivos originais são preservados. A suavidade real e o arraste precisam ser conferidos no Windows; este ambiente não executa WPF/LibVLC com interface gráfica.
