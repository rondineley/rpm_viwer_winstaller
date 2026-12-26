# Testes — 0.10.25

## Verificações realizadas

- Compilação Release autossuficiente Windows x64.
- 10.096 verificações de regressão do núcleo passaram, incluindo posicionamento do painel/informações em diferentes tamanhos de janela, limites de brilho/volume e gestos.
- Revisão do XAML: todos os controles em uma linha de 32 px, dentro de painel com 48 px e espaçamento de 8 px; colunas de duração automáticas para vídeos longos; comandos anteriores preservados; valores disponíveis nas dicas.
- Revisão da região nativa: aplica somente ao painel interativo, cache por tamanho/DPI, não apaga região transferida ao sistema; metadados continuam passivos e não recebem recorte.
- Extração do atualizador e comparação do executável, DLL e manifests com a publicação.

## Pendente no Windows

Nenhuma validação visual ou de instalação foi feita neste ambiente Linux. Os testes de geometria não validam estética ou desfoque.

Conferir: cenas claras/escuras, cantos sem retângulo por trás, brilho/volume 0–200%, reset pelo sol, seek e tempos longos, transmissão AO VIVO, mouse/teclado, 640 px, DPI 100/125/150/200%, mover entre monitores, minimizar/restaurar, trocar mídia e fechar sem janelas residuais.
