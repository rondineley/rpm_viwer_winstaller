# Validação 0.10.18

Compilação Release self-contained Windows x64 concluída sem erros. 9456 verificações automatizadas passaram.

Novos testes: fresta de um pixel à direita/embaixo; origem arredondada um pixel à direita/embaixo; plano já ampliado permanece inalterado; cobertura dos quatro lados do cliente em vídeos verticais/horizontais com escalas 0,333/0,731/1/1,777, pan e DPI 100/125/150/200%, simulando diferença de arredondamento de -1/0/+1 pixel no host. O código de produção usa a mesma função após GetClientRect, antes do cache de posicionamento.

Executável e DLL extraídos do atualizador comparados ao publish. Não houve execução gráfica ou instalação no Windows. Os testes confirmam a cobertura geométrica; não verificam se a linha na captura está no quadro codificado, se vem do driver ou de outra camada. Conferir com o mesmo vídeo, pausado/em reprodução, Centralizar, 100%, zoom, redimensionamento e troca de DPI. Linhas existentes no vídeo original não são removidas.
