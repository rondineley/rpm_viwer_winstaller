# Correção 0.10.12

Zoom de vídeo com host WPF fixo. A versão anterior redimensionava o host no layout WPF e posicionava o filho nativo em outra etapa, criando possibilidade de deslocamento/recorte intermediário. O novo cálculo usa coordenadas absolutas da área estável; apenas o plano nativo e sua região visível mudam. O recorte é recalculado quando a janela muda de tamanho, mesmo com o mesmo plano. Ao redimensionar, a animação pendente é cancelada. Preserva fundo externo, Ctrl+roda, arraste, botão Centralizar e Ctrl+0.

Feche o RPM Viewer e instale sobre uma base completa 0.10.0 até 0.10.11. Preferências e originais preservados.

Sem execução gráfica no Windows neste ambiente. Testes de geometria, DPI, recorte e convergência não substituem validação visual do vídeo nativo.
