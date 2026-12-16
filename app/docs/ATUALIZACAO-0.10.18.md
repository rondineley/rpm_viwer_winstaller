# RPM Viewer 0.10.18 — linha clara na borda de vídeos

Relato do usuário: alguns vídeos exibem uma linha clara na lateral direita. Identificada no código a possibilidade de WPF e plano nativo arredondarem dimensões separadamente, deixando um pixel do fundo STATIC do host exposto, especialmente com zoom/DPI fracionário. A captura isolada não comprova que esta seja a origem de todas as linhas.

Correção: a cada posicionamento, o player lê o tamanho real em pixels do cliente nativo e garante cobertura dos quatro lados. Mantém a origem não positiva e amplia somente a medida necessária para cobrir o host. Planos que já o cobrem não são alterados. Remove a cópia de pixels antigos ao redimensionar o filho nativo. Não adiciona contorno, recorte de fonte ou moldura. Não altera pixels/arquivo original. Linhas que já façam parte do vídeo codificado não são removidas.

Mantém zoom, fundo desfocado, áudio corrigido e botões superiores. Feche o programa e atualize uma instalação completa 0.10.0 a 0.10.17.

Sem execução gráfica no Windows neste ambiente. Validação visual pendente com o mesmo vídeo da captura em ajuste à janela, 100%, zoom fracionário e DPI 100/125/150/200%.
