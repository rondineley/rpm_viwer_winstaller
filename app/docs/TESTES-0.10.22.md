# Testes — 0.10.22

## Automatizados e compilação

- 10.055 verificações do núcleo passaram.
- Novas sequências de arraste: movimentos sucessivos permanecem ativos até a soltura; soltar sobre o cabeçalho não é consumido; janela desativada e novo clique cancelam o gesto anterior.
- Integração da animação em 30/60/144 Hz: âncora preservada em cada quadro, convergência sem ultrapassar destino, inversão a partir do quadro exibido e interrupção pelo arraste.
- Compilação Release autossuficiente para Windows x64.
- Extração do atualizador e comparação de executável, DLL e manifests com a publicação.

## Limites e verificação pendente

Os testes numéricos validam a trajetória calculada, não a suavidade percebida nem o comportamento físico do mouse. Este ambiente Linux não executou instalação, WPF ou reprodução interativa no Windows.

Conferir no Windows: arrastar antes e depois de ampliar; arraste horizontal/vertical em vídeo pausado e reproduzindo; Ctrl+roda e roda com cursor em várias posições; reversão rápida; monitores/DPI diferentes; Centralizar/Ctrl+0; alternar arquivos; clicar no X após arrastar; controles não afetados; ausência de flashes/bordas durante zoom. A saída nativa pode ter desempenho diferente conforme GPU, codec e taxa de quadros.
