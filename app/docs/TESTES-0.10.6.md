# Validação 0.10.6

- Publish Release Windows x64 .NET SDK 8.0.427: sucesso, sem avisos ou erros.
- 1384 verificações de núcleo: passaram. Novos casos cobrem orientação de celular/SAR, ancoragem no limite de zoom, plano completo em pixels físicos em diferentes DPIs e arraste que altera posição sem redimensionar o quadro. Mantidos os testes existentes de preferências, navegação, volume e geometria.
- Estrutura PE dos 805 executáveis/DLLs validada.
- Dependências e runtimes do atualizador comparados à base completa 0.10.1: mesmos pacotes e .NET/WPF 8.0.33.
- Conteúdo dos instaladores comparado ao publish; WebView2 offline preservado.

## O que não foi validado

O ambiente não executa a interface Windows. Não foi validada a janela filha com um vídeo real, estabilidade visual dos gestos, composição Accent/DWM, transparência, instalação nem reprodução em Windows. Os testes de cálculo não demonstram ausência de saltos ou fundo preto no computador do usuário. O pacote deve ser conferido nas condições em que a falha foi observada.

## Conferência no Windows

1. Fechar todas as janelas antigas. Aplicar o atualizador e reabrir o mesmo vídeo que apresentava salto/corte.
2. Rolar lentamente sobre detalhes no centro e nos cantos; repetir em reprodução e pausa. Arrastar e soltar. Conferir continuidade da posição e do tamanho do quadro.
3. Repetir ao atingir o limite de ampliação, após Ctrl+0, redimensionar e mover entre monitores/DPI. Testar um vídeo de celular com orientação de 90 graus.
4. Com uma janela colorida ou papel de parede detalhado atrás, testar imagem/vídeo vertical em janela e maximizado. O conteúdo principal deve continuar nítido e as margens devem revelar o fundo desfocado quando o Windows permitir.
5. Se permanecer sólido, abrir ⋯ → Informações sobre o fundo. A mensagem distingue transparência desativada, alto contraste, recusa da API e mecanismo solicitado. Sucesso da API não confirma aparência visual.
6. Conferir volume, troca de arquivos, vídeo em ciclo, áudio/capas, arquivos arrastados do Explorador e retorno ao Início/Office/PDF. O efeito de fundo pode ser desativado no menu.
