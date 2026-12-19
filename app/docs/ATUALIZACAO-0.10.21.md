# Atualização 0.10.21 — botões arredondados e primeiro clique

- Minimizar, maximizar/restaurar e fechar recebem uma face com cantos de 7 px, fundo discreto e ícones com traços arredondados. Permanecem compactos (34 × 24) e sempre disponíveis no cabeçalho da mídia.
- A área retangular de clique foi preservada: o arredondamento visual não deixa os cantos sem resposta.
- O cabeçalho flutuante trata WM_MOUSEACTIVATE com MA_NOACTIVATE, sem descartar o clique, para evitar mudanças de foco entre o vídeo e o cabeçalho durante a pressão/soltura. ShowActivated=false sozinho só controlava a exibição inicial.
- Os botões não tomam foco do teclado e são marcados como controles interativos na moldura WPF, evitando conflito com a área de redimensionamento.
- Mantém o clique normal ao soltar, confirmações de salvar/cancelar e encerramento independente de outras instâncias. Não usa encerramento forçado.

Referência técnica: https://learn.microsoft.com/en-us/windows/win32/inputdev/wm-mouseactivate

O relato de duplo clique não foi reproduzido em Windows neste ambiente; esta versão trata as causas de ativação/hit-test identificadas por revisão. A validação gráfica permanece pendente.

Atualizador para base completa 0.10.0 a 0.10.20. Feche o aplicativo antes de instalar. Preferências, originais e versões anteriores são preservados.
