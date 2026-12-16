# Validação 0.10.15

## Compilação

Release self-contained Windows x64 concluída sem erros. O compilador validou o novo VideoSurface (HwndHost), XAML e integração do player. Não foram adicionadas dependências.

## Testes automatizados

8160 verificações passaram. Novos casos: aceleração inicial do zoom amortecido, convergência e ausência de ultrapassagem em 30/60/120/144 quadros por segundo, preservação da âncora durante a transição e quadro com tempo zero. As verificações existentes de geometria, recorte, DPI, biblioteca e preferências também passaram.

## Revisão técnica

Host nativo limitado à área visível do vídeo, sem HWND de viewport completo nem SetWindowRgn repetido. Posicionamento do host síncrono e atualização do layout antes do plano filho. Cabeçalho permanece visível em F11; altura de 24 unidades reservada durante mídia. Minimizador/maximizador/fechar conservam seus handlers.

## Limitação e validação pendente

Não houve execução gráfica, instalação ou medição de fluidez em Windows. Os testes matemáticos não verificam airspace/composição, piscadas ou o driver. As capturas do usuário demonstram que as versões anteriores não resolveram as laterais brancas; isso motivou a substituição da superfície, mas não comprova o resultado desta versão.

Checklist Windows: abrir MP4 vertical/horizontal e áudio/capa; Ctrl+roda rápido e alternando direção; arrastar; Centralizar; trocar arquivo durante zoom; redimensionar e passar entre DPI 100/125/150/200%; F11 mantendo os três botões superiores clicáveis; sair por Esc; verificar ausência de área branca/preta fora dos pixels do vídeo e preservação do fundo de vidro quando habilitado.
