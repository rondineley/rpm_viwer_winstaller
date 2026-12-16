# Validação 0.10.8

- Publish Release Windows x64, SDK .NET 8.0.427: sucesso.
- 1386 verificações de núcleo e 16 de imagens no navegador: passaram.
- Estrutura PE de 805 executáveis/DLLs válida.
- Compilação XAML: controles e eventos resolvidos. Painel de vídeo tem uma única linha com colunas; altura lógica de 40 unidades. Barra superior de 24 unidades.
- Dependências e runtimes do atualizador comparados à base completa 0.10.1: mesmas versões e .NET/WPF 8.0.33.
- Conteúdo dos instaladores comparado ao publish e runtime WebView2 offline preservado.

## Limitação

Sem execução gráfica em Windows, reprodução real ou instalação em máquina limpa. Compilação e testes não demonstram equivalência visual à referência nem ausência de sobreposição em todos os DPIs.

## Conferência no Windows

1. Fechar as janelas antigas, aplicar o atualizador e abrir imagem/vídeo. Conferir faixa superior verde fina e controles inferiores em uma linha.
2. Testar janela de 640×480, maximizada e escalas de 100/125/150/200%. Conferir todos os botões, nomes longos, vídeos longos e duração de transmissões.
3. Reproduzir/pausar, buscar na linha do tempo, ajustar volume por roda/passos de 0,1 e abrir menu de legendas/velocidade.
4. Ampliar/arrastar e clicar no ícone Centralizar (quatro cantos e cruz): restaurar enquadramento sem reiniciar o vídeo. Ctrl+0 deve fazer o mesmo.
5. Testar minimizar, maximizar/restaurar, fechar, arrastar pela faixa superior, F11 e os demais visualizadores.
