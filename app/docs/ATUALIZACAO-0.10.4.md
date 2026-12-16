# Atualização 0.10.4 — zoom dos vídeos como nas imagens

- Roda sobre a área do vídeo amplia/reduz, sem precisar segurar Ctrl. Ctrl+roda também funciona. Volume/linha do tempo mantêm suas funções fora dessa área.
- O ponto sob o cursor permanece ancorado durante o zoom. O mesmo cálculo é compartilhado entre imagens e vídeos; passos de cerca de 10%, com deltas parciais de rodas de alta resolução.
- Botão esquerdo + arrastar move o quadro, inclusive pelas bordas. O gesto termina ao soltar ou trocar de janela.
- Ajustar à janela: Ctrl+0 ou clique no indicador. Menu ⋯ inclui tamanho original 100% e preencher. O percentual representa pixels do conteúdo em relação à interface, como no visualizador de imagens; ao ajustar pode aparecer menos de 100%. Limites manuais: 1% a 3000%.
- O vídeo continua reproduzindo e o arquivo original não é alterado.

A região visível é calculada em coordenadas do conteúdo; o HWND nativo fica contido na área do vídeo, sem cobrir controles. Eventos de movimento são agrupados e desenhados no máximo uma vez por tick de 16 ms, sem promessa de 60 fps em todo hardware/codec. O encaminhamento nativo trata somente a área do vídeo e é encerrado ao fechar/trocar o arquivo.

Feche o RPM Viewer e execute o atualizador sobre uma instalação completa 0.10.0–0.10.4. Não requer instalar as atualizações intermediárias. Não altera documentos nem preferências. Requer validação da interação real no Windows, conforme TESTES-0.10.4.md.
