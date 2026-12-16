# Atualização 0.10.6 — correção de zoom e fundo

## Vídeo

O zoom deixa de alterar CropGeometry durante a reprodução. O LibVLC desenha o quadro completo em uma janela filha; o Windows limita sua visibilidade à área da janela pai. Arrastar desloca essa janela filha, preservando o ponto sob o cursor. O posicionamento espera o layout WPF para evitar aplicar coordenadas novas sobre uma área antiga. Escalas são convertidas para pixels físicos uma única vez.

Leitura de orientação e proporção de pixel (SAR) evita usar dimensões horizontais para vídeo de celular com rotação. O plano nativo é limitado a 8192 pixels por dimensão para evitar superfícies enormes; o limite de ampliação varia conforme resolução e DPI. A limitação é aplicada antes de calcular o ponto de ancoragem. Imagens mantêm seus limites anteriores.

## Transparência com desfoque

A tentativa anterior de Desktop Acrylic podia permanecer visualmente opaca. Agora a composição usa AccentPolicy com pouca opacidade e modo compatível com janela maximizada; o host WPF não recebe uma camada adicional escura. O efeito é reaplicado ao ativar/maximizar/restaurar a janela. Não captura nem simula o conteúdo atrás da janela.

SetWindowCompositionAttribute existe no Windows, mas os estados de WCA_ACCENT_POLICY são uma interface de compatibilidade sem contrato público completo; podem mudar em versões futuras. Usa estado 4 em Windows 11 22H2+, estado 3 no Windows 10 e tem Desktop Acrylic documentado como alternativa. APIs recusadas, transparência desativada, alto contraste e recuperação mantêm fundo sólido. O retorno de sucesso da API não confirma o resultado visual.

Em ⋯ → Informações sobre o fundo é mostrado o mecanismo solicitado ou a razão do fundo sólido. O programa não altera configurações do Windows. A preferência continua em ⋯ → Fundo transparente com desfoque. PDFs/Office/código mantêm fundo sólido.

Feche todas as janelas e aplique a atualização sobre uma instalação completa 0.10.0–0.10.6; não exige atualizações intermediárias. A compilação e os cálculos podem ser verificados neste ambiente, mas o compositor e a reprodução precisam ser conferidos em Windows, conforme TESTES-0.10.6.md.

Referências: https://learn.microsoft.com/windows/win32/gdi/child-window-update-region e https://learn.microsoft.com/windows/win32/dwm/setwindowcompositionattribute
