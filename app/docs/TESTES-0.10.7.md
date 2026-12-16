# Validação 0.10.7

- Publish Release Windows x64, SDK .NET 8.0.427: sucesso.
- 1386 verificações de núcleo: passaram, incluindo intensidade inicial do fundo e persistência da escolha, além de navegação, volume, preferências e geometria existentes.
- 16 verificações de imagens no navegador: passaram. O novo caso aplica zoom/deslocamento e verifica que Ctrl+0 ajusta à janela, centraliza e encerra o arraste.
- XAML de janela/visualizador validado, respeitando os namescopes de templates.
- Estrutura PE de 805 executáveis/DLLs: válida.
- Dependências e runtimes do atualizador comparados à base completa 0.10.1: mesmas versões e .NET/WPF 8.0.33.
- Binários do instalador conferidos com o publish e runtime WebView2 offline preservado.

## Limitação

Não houve execução gráfica em Windows, teste do compositor, reprodução real nem instalação em máquina limpa. A referência fornecida é apenas orientação visual; os testes de cálculo e compilação não confirmam equivalência visual.

## Conferência no Windows

1. Fechar janelas antigas, atualizar e abrir imagem/vídeo vertical sobre outra janela. Conferir fundo desfocado/escurecido, contorno fino e controles abaixo do conteúdo.
2. Ampliar no cursor e arrastar. Clicar Centralizar: voltar ao ajuste da abertura, sem reiniciar o vídeo. Testar Ctrl+0 também em GIF.
3. Repetir em janela mínima (640×480), normal, maximizada, F11 e monitores com DPI diferentes. Centralizar deve continuar acessível em imagens/vídeos.
4. Menu ⋯ → Escurecimento do fundo: alternar presets, reabrir o programa e conferir persistência. Desativar vidro deve voltar ao fundo sólido.
5. Verificar volume, única linha de duração, legendas, troca de arquivos, PDF/Office e impressão de imagens, que não deve incluir a nova moldura visual.
