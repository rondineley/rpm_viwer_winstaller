# Testes — 0.10.21

## Validação automatizada

- Compilação Release Windows x64 autossuficiente.
- 9.559 verificações do núcleo (regressão de geometria, navegação, volume e cancelamento do arraste).
- Conferência do XAML: face arredondada dentro de área retangular clicável, controles sem foco e interativos na moldura.
- Revisão do hook nativo: somente WM_MOUSEACTIVATE é tratado; retorno 3 (MA_NOACTIVATE), sem ANDEAT e sem interceptar botão pressionado/solto. Remoção do hook ao fechar a janela.
- Extração do atualizador e comparação dos binários com a publicação.

## Pendente no Windows

Este ambiente Linux não executa WPF. Nenhum teste visual, de clique físico ou instalação foi realizado. As verificações do núcleo não validam o comportamento de foco do Windows.

Conferir: clicar uma vez no X ao abrir imagem/vídeo; após pausar e arrastar vídeo ampliado; após alternar de aplicativo; clicar nos cantos dos três botões; DPI 100/125/150/200%; janela normal/maximizada/F11; documentos alterados com Salvar/Cancelar; múltiplas instâncias. Confirmar controles visíveis e ausência de faixa adicional sobre a mídia.
