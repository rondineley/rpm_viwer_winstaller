# Atualização 0.10.5 — fundo de vidro nas mídias

As margens ao redor de imagens e vídeos locais usam transparência e desfoque nativo do conteúdo atrás da janela (Desktop Acrylic). O conteúdo continua nítido; nenhuma captura da área de trabalho nem filtro é aplicado ao arquivo. As barras de controles continuam escuras para leitura.

Ativo por padrão. Em ⋯ → Fundo transparente com desfoque é possível voltar ao fundo preto; a preferência é salva. PDFs, Office, código e Início mantêm seu fundo sólido. Links diretos no reprodutor nativo podem usar o vidro; páginas de plataformas no navegador incorporado controlam o próprio fundo.

Requer Windows 11 22H2/build 22621 ou superior, efeitos de transparência ativados no Windows e composição compatível. Em Windows 10/11 anterior, alto contraste, modo de recuperação ou quando o efeito não está disponível, usa fundo preto. O Windows pode reduzir/desativar o efeito em economia de energia ou sessões remotas; a intensidade final é controlada pelo sistema.

Implementação: DWMWA_SYSTEMBACKDROP_TYPE=DWMSBT_TRANSIENTWINDOW, moldura estendida e superfície WPF transparente; removidas as camadas pretas do canvas externo. O HWND do vídeo permanece opaco e limitado ao quadro visível, preservando reprodução/zoom/arraste e aceleração. Não usa AllowsTransparency=true.

Referência Microsoft: https://learn.microsoft.com/windows/win32/api/dwmapi/ne-dwmapi-dwm_systembackdrop_type

Feche o RPM Viewer e execute a atualização sobre uma instalação completa 0.10.0–0.10.5. Documentos originais e preferências anteriores são preservados. Consulte TESTES-0.10.5.md.
