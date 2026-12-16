# Validação 0.10.9

Compilação Release Windows x64 concluída. Os 16 testes existentes de imagens no navegador passaram, e 805 executáveis/DLLs tiveram a estrutura PE validada. Dependências e runtimes do atualizador conferidos com a base completa 0.10.1. Binários internos do instalador comparados ao publish.

Removidos: desenho de borda no visualizador de imagens, Border VideoFrame e suas atualizações, outline e ajuste de espessura no HTML de imagens/GIFs.

Sem execução gráfica em Windows. Para conferência, abrir JPG/PNG/WebP/GIF e vídeo após atualizar, ampliar/mover e confirmar ausência de moldura decorativa no conteúdo. Bordas que façam parte dos pixels originais não são alteradas.
