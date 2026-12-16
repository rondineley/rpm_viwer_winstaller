# Validação 0.10.4

- Compilação/publish Release Windows x64 .NET 8.0.427: sucesso.
- 1342 verificações de núcleo: passaram. Incluem ponto do conteúdo preservado sob o cursor, zoom reversível, limites iguais aos das imagens, deltas parciais, redução com margens, arraste até os cantos/fora da área, 150 casos de recorte e contenção do HWND nativo. Mantém testes de volume, preferências e demais serviços existentes.
- 15 verificações de imagens no visualizador de navegador: passaram.
- Estrutura PE de 805 executáveis/DLLs: válida.
- Dependências e runtimes do atualizador comparados à base completa 0.10.1: mesmos pacotes e .NET/WPF 8.0.33.
- Conteúdo dos instaladores comparado aos binários publicados; WebView2 offline preservado.

## Limitação

Não foi executada interface Windows, reprodução real, hook do mouse em sessão Windows ou instalação em máquina limpa. Os testes de geometria não substituem a verificação gráfica/sonora.

## Conferência no Windows

1. Fechar todas as janelas antigas, aplicar atualização e abrir vídeo MP4/MKV.
2. Rolar sobre detalhes nos cantos e no centro: ampliar nesses pontos sem deslocamento inesperado. Testar com/sem Ctrl e com vídeo pausado/reproduzindo.
3. Segurar o botão esquerdo e arrastar em todas as direções, incluindo além da janela. Soltar: o gesto termina.
4. Reduzir abaixo do ajuste: surgem margens pretas. Ctrl+0 ou botão de percentual restaura o quadro. Menu ⋯: original 100% e preencher.
5. Repetir após redimensionar, maximizar, trocar de monitor/DPI e de arquivo. Roda sobre volume/posição não aplica zoom.
6. Arrastar arquivo do Explorador para a janela continua abrindo o arquivo; outra janela ativa não muda o vídeo. Fechar o RPM encerra o encaminhamento de entrada.
