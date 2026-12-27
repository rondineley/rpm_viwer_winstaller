# Testes — 0.10.33

## Executados

- 10152 verificações do CoreChecks passaram. Novas regressões: imagem nativa e imagem via navegador ativam o fundo; vídeo/link preservados; PDF/áudio/ausência de leitor não ativam o fundo de mídia.
- Geometria do recorte do navegador: retrato/paisagem, DPI 150%, imagem ampliada, arraste fora do viewport, distinção entre foto e margem, mensagens não finitas/inválidas rejeitadas.
- Regressões anteriores de recursos XAML sem duplicação, preferências, arquivos, áudio e geometria mantidas.
- Sintaxe do JavaScript da página de imagem conferida com node --check; Node é ferramenta de desenvolvimento opcional e não requisito de execução do aplicativo.
- Publicação Release self-contained win-x64 concluída, SDK .NET 8.0.427.
- Atualizador NSIS extraído; seis arquivos principais comparados byte a byte com a publicação final.

## Não executados — Windows necessário

- Abrir JPG/PNG/BMP/TIFF/WEBP e GIF sobre outra janela; conferir que as margens mostram o fundo, que a foto permanece opaca e que não há regiões pretas/brancas.
- Conferir PNG com alpha e GIF/WEBP animados; GIF no navegador pode conservar limitações de alpha dentro da região da imagem.
- Zoom na foto e nas margens, arraste, rotação, centralizar, impressão, anteriores/próximos, atalhos e preservação de foco.
- Botões de janela e painéis sempre acima da imagem, minimizar/restaurar, F11, várias instâncias, fechamento por X e arquivos inválidos.
- DPI 100%/150% e monitores mistos; verificar alinhamento da janela transparente e da região do navegador durante movimentos rápidos.
- Instalação sobre 0.10.32 e execução sem ferramentas de desenvolvimento; desinstalação e dados preservados.

A redução adicional do desfoque nativo permanece pendente, sem teste visual que sustente tal melhoria. Os testes de política e geometria não demonstram transparência real. Uma compilação inicial dos testes detectou conflito de nome de variável local, corrigido antes da execução final.
