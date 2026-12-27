# Testes — 0.10.32

## Executados neste ambiente Linux

- 10135 verificações do CoreChecks: prioridade HostBrush no Windows 11, versão mínima 22000, caminho Windows 10 sem invocar HostBrush, alternativas em falha, rejeição total, preferências e regressões de zoom/áudio/arquivos/recursos XAML.
- Publicação Release self-contained win-x64 com .NET SDK 8.0.427 concluída.
- Pacote NSIS gerado, extraído e seis arquivos principais comparados byte a byte com a publicação, incluindo as projeções WinRT/Windows SDK.
- Revisão do fluxo: remoção de Accent estado 2, habilitação explícita do host backdrop, liberação das interfaces nativas em finally, descarte em falha/fechamento, redimensionamento/DPI e camada de ferramentas separada.

## Pendentes no Windows 11

1. Atualizar a partir de 0.10.31 e abrir imagem/vídeo com outra janela visível atrás. Conferir transparência e intensidade real do desfoque em Vidro suave e Acrylic, sem áreas pretas/brancas.
2. Ajustar 98%, 90%, 75%, 40%, reiniciar e conferir persistência e mudança real de tintura. Testar Efeitos de transparência desligado, alto contraste e recuperação.
3. Testar ferramentas de imagem, botões anterior/próximo, mensagem de vídeo abrindo/erro, atalhos, zoom/arraste, F11, minimizar/restaurar, várias janelas e fechamento por X.
4. Testar redimensionamento e DPI 100%/150% entre monitores; conferir ausência de sobreposição da camada de fundo sobre a mídia e os controles.
5. Validar instalação em computador sem ferramentas de desenvolvimento, projeções incluídas e desinstalação. Conferir Windows 10 com alternativa anterior.

Nenhuma destas etapas Windows foi executada aqui. Os testes automatizados não instanciam Compositor/DesktopWindowTarget nem demonstram aparência. Uma compilação intermediária encontrou ambiguidade de nome ContainerVisual, corrigida antes da publicação final.
