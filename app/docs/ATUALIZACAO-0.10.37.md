# Atualização 0.10.37 — transparência escura sem blur

Preparada após o relato de fundo branco na 0.10.36.

- A janela principal passa a criar sua superfície WPF com AllowsTransparency=True e WindowStyle=None desde a inicialização. A camada de carvão usa alfa por pixel, com intensidade salva (padrão 60%), e não altera a opacidade da mídia.
- Remove Accent/TransparentGradient, extensão de vidro DWM e alterações tardias de estilo da implementação do fundo. Não captura a tela e não solicita desfoque.
- Remove WindowChrome da janela principal para não reconfigurar essa superfície. Redimensionamento por bordas usa hit-test próprio, preservando os botões superiores, inclusive em DPI ampliado. Maximização continua limitada à área útil.
- WebView2 fora do visualizador de imagens e páginas de vídeo da Internet passam a ter uma janela opaca pertencente à principal, no mesmo espaço de layout, para não hospedar HWND filho na superfície transparente. Teclado, arrastar arquivos, foco, mudança de posição e fechamento são encaminhados; precisam de validação Windows.
- Imagens e vídeo local mantêm as camadas existentes, com miniaturas, fonte e controles preservados. Alto contraste, recuperação e transparência desativada mantêm fundo sólido.
- Menu do fundo foi simplificado: ativação, intensidade e reaplicação. Os modos nativos anteriores de vidro/acrílico deixam de ser oferecidos na janela principal; campos antigos continuam no arquivo de preferências. Volume, intensidade escolhida e histórico são preservados.

## Instalação

Feche o aplicativo e execute o atualizador sobre base completa 0.10.0 a 0.10.36. Não é instalador completo. Não instala fontes no Windows ou componentes Office.

## Validação e limites

Build e 10192 verificações passaram em Linux; pacote conferido por extração. Este ambiente não executa WPF no Windows. Não houve teste visual da transparência, de foco entre janelas, WebView2, DPI ou instalação. O relato do usuário é a evidência da falha anterior; a causa exata no computador não foi medida.

Referências: https://learn.microsoft.com/dotnet/api/system.windows.window.allowstransparency e https://learn.microsoft.com/dotnet/desktop/wpf/advanced/technology-regions-overview . A separação dos leitores HWND evita misturar sua área de desenho com a transparência por pixel do WPF.
