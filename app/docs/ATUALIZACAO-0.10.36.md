# Atualização 0.10.36 — fundo sem desfoque

Correção preparada após relato de fundo totalmente preto na 0.10.35.

- Substitui a alteração tardia de WS_EX_LAYERED/SetLayeredWindowAttributes na janela WPF por superfície transparente do compositor, com extensão da área cliente e tintura nativa no modo TransparentGradient (estado 2). Não solicita os estados de blur 3/4.
- Retira os dois preenchimentos opacos de carvão da janela e do quadro no modo novo: a tintura passa a existir somente na composição nativa.
- Reduz o padrão de escurecimento de 85% para 60%. Migra apenas o perfil antigo padrão; preserva intensidades personalizadas, efeito desativado, volume e arquivos pessoais.
- Ao sair do modo, restaura a superfície opaca para documentos. Falhas nativas têm diagnóstico em ⋯ → Informações sobre o fundo e no log, sem habilitar desfoque como alternativa.
- Miniaturas retráteis, fonte pixelada e controles da 0.10.35 mantidos.

## Instalação

Feche o RPM Viewer e execute o atualizador x64. Requer base completa 0.10.0 a 0.10.35. Não é instalador completo nem instala dependências.

## Limites

A API de Accent é uma interface de compatibilidade do Windows; retorno positivo não comprova pixels transparentes. A correção foi compilada e verificada estruturalmente em Linux, sem execução gráfica Windows. Conferir imagem/vídeo sobre outra janela, DPI, troca de conteúdo e instalação no computador do usuário. Não há captura real desta versão.

Referências técnicas: documentação Microsoft de Window.AllowsTransparency, SetLayeredWindowAttributes e DwmExtendFrameIntoClientArea. A Microsoft documenta a interação restrita entre SetLayeredWindowAttributes e UpdateLayeredWindow; isso orientou a remoção do caminho anterior, sem provar a causa exata no computador afetado.

- https://learn.microsoft.com/dotnet/api/system.windows.window.allowstransparency
- https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-setlayeredwindowattributes
- https://learn.microsoft.com/windows/win32/api/dwmapi/nf-dwmapi-dwmextendframeintoclientarea
