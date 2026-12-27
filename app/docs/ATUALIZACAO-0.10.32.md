# Atualização 0.10.32 — vidro do compositor em vez do modo preto

## Problema corrigido no código

A versão 0.10.31 passou a solicitar Accent transparent gradient (estado 2). A captura enviada pelo proprietário mostrou fundo preto, embora a chamada tivesse retornado sucesso. Esse modo foi retirado; não é tratado como transparência funcional.

## Nova implementação

- **⋯ → Efeito do fundo → Vidro suave · Windows 11** usa Windows.UI.Composition.CreateHostBackdropBrush e habilita explicitamente DWMWA_USE_HOSTBACKDROPBRUSH (atributo 17), necessário para janelas desktop. Não usa Accent estado 2.
- O pincel obtém o fundo atrás da janela pelo compositor. Não adiciona o grafo forte de GaussianBlur/Acrylic, saturação, luminosidade ou textura de ruído. Isso solicita o vidro básico do sistema com pouca tintura extra, sem prometer um raio de desfoque exato: o Windows controla o material.
- A superfície de Composition tem tamanho atualizado em redimensionamento/DPI e é liberada ao sair da mídia, trocar o efeito, fechar a janela ou falhar durante a criação. Fila de despacho WinRT inicializada na thread da interface, mantida durante sua vida.
- Controle de transparência passa a atualizar também a tintura da superfície de Composition. Para o mínimo de escurecimento, use Máxima · 98% (apenas 2% de camada extra do aplicativo). Valores salvos e mídia original preservados.
- Navegação, ferramentas de imagem e mensagens de vídeo ficam em janelas transparentes pertencentes ao visualizador, para não serem cobertas pela camada nativa. Não reserva uma faixa inferior para ferramentas de imagem; mantém botões da janela existentes.
- Em Windows 10, ou se a criação do host backdrop falhar, tenta os mecanismos anteriores de desfoque. Acrylic continua no menu como alternativa. O diagnóstico informa o mecanismo solicitado, não uma confirmação de pixels.
- Pacote inclui WinRT.Runtime.dll e Microsoft.Windows.SDK.NET.dll para evitar depender da presença dessas projeções em bases antigas. Avisos de licença já existentes preservados. Não exige SDK .NET no computador do usuário.

## Limites

A captura recebida comprova a regressão anterior; o novo resultado ainda não foi visto no Windows. Este ambiente Linux não executa WPF/DWM/WebView2/VLC Windows. Sucesso de API, compilação e testes de política não provam transparência, suavidade ou ausência de conflitos gráficos. Preferências do sistema, alto contraste, economia de energia, RDP e drivers podem impedir o efeito; permanece alternativa sólida. Não há controle graduável de raio nesta versão.

Sem captura ou gravação da área de trabalho, alteração global do Windows ou envio de arquivos pessoais. Compatível com base completa 0.10.0 a 0.10.31; feche o aplicativo antes de atualizar.

## Referências do mecanismo

- https://learn.microsoft.com/windows/win32/api/dwmapi/ne-dwmapi-dwmwindowattribute
- https://learn.microsoft.com/uwp/api/windows.ui.composition.compositor.createhostbackdropbrush
- https://learn.microsoft.com/windows/apps/desktop/modernize/using-the-visual-layer-with-wpf
