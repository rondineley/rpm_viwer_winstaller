# RPM Viewer 0.10.17 — correção do áudio baixo

A investigação encontrou um erro no ganho das versões anteriores. O equalizador do LibVLC 3.0.21 aplica EQZ_IN_FACTOR=0.25, mesmo com bandas planas. O código do aplicativo e os testes anteriores ignoravam essa atenuação. Assim, +6,02 dB de pré-amplificação em 200% resultava em cerca de 50% no estágio do filtro, não nos 200% pretendidos. A alegação anterior de ganho real não considerava esse fator.

Correção: níveis inteiros de 0 a 100% removem o equalizador; frações e níveis acima de 100% compensam a atenuação de entrada (+12,04 dB) antes de aplicar o ganho pedido. Em 200%, o pré-amplificador recebe aproximadamente +18,06 dB, que combinado com o fator 0.25 equivale a ganho de amplitude 2× no filtro. Configurada passagem única do equalizador. Mantém a faixa 0–200%, preferências e ajuste fino. O percentual agora aparece ao lado do controle.

Referência primária: https://github.com/videolan/vlc/blob/3.0.21/modules/audio_filter/equalizer.c (EQZ_IN_FACTOR, EqzFilter e PreampCallback). A referência descreve o filtro, não garante intensidade sonora de caixas, mixer ou dispositivo.

Feche o aplicativo antes de atualizar uma instalação completa 0.10.0 a 0.10.16. O som pode ficar significativamente mais forte após a correção; comece em 100% e ajuste. Arquivos já altos podem distorcer acima de 100%. Não altera volume global do Windows nem originais. Páginas com player incorporado mantêm seus próprios controles.

Sem audição/instalação no Windows neste ambiente. Testes anteriores só validavam uma fórmula incompleta; novos testes incluem explicitamente o fator de entrada do filtro.
