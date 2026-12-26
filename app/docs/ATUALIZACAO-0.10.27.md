# Atualização 0.10.27 — controles sem fundo e último volume

- Remove faixa, material acrílico, contorno e círculo preenchido do painel de reprodução. Os controles continuam sobre o vídeo, no canto direito, em uma linha.
- A janela dos controles usa composição por pixel com fundo transparente. Uma superfície de interação com alfa mínimo evita perder cliques nas áreas dos controles sem desenhar uma faixa perceptível. O efeito de fundo da janela principal permanece independente.
- Ícones/tempos claros com sombra preta localizada; marcadores brancos contornados e trilha secundária mais clara com contorno. Feedback de botão por opacidade, sem bloco preenchido.
- Volume relido antes de criar o visualizador, incluindo o último nível salvo por outra instância e estado de silêncio. Uma alteração local ainda não gravada tem prioridade e não é descartada pela releitura.
- Ao terminar arraste, clique ou ajuste por teclado do volume, grava a preferência. Ao trocar/fechar mídia, também grava as preferências para vídeos da Internet: o caminho anterior retornava antes de gravar esses ajustes quando a fila de salvamento ainda estava pendente.
- Mantém aplicação do nível antes de Play e no evento Playing. A persistência se refere ao controle do aplicativo, na escala 0–200%, e não normaliza o volume entre gravações diferentes.
- Preserva brilho 0–200%, reset pelo sol, seek, centralizar, atalhos e dados à esquerda. Originais não são alterados.

Exige base completa 0.10.0 a 0.10.26. Feche o programa antes de atualizar. A composição por pixel sobre a saída nativa e a reprodução sonora precisam ser verificadas no Windows; este ambiente Linux não executa WPF/LibVLC com interface gráfica.
