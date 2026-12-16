# RPM Viewer 0.9.3 — WebP, links e acabamento da interface

## WebP

WebP agora é decodificado pelo SkiaSharp 4.152.3, incluído no pacote. Não depende
do codec WIC do Windows nem do WebView2 para esse caminho principal. Imagens estáticas,
transparência e quadros animados usam a superfície WPF com ajuste, zoom, rotação e arraste.
O original é aberto somente para leitura.

A prévia e as animações são reduzidas para até 2048 pixels no maior lado para limitar
memória; imagens estáticas podem carregar mais detalhes ao ampliar. Animações mantêm
essa resolução de prévia. Os limites são 256 MB de arquivo, 100 megapixels de origem,
32 megapixels por raster decodificado e 10.000 quadros. A composição de quadros é feita
pelo codec, com apenas um quadro atual, sem expandir toda a animação em memória.
Não se promete cobertura de todos os metadados/variações de cor ou orientação EXIF WebP.

O menu ⋯ mantém **Leitor alternativo de WebP**, pelo WebView2. Esse leitor e os GIFs
passaram a carregar uma página com origem local explícita e recurso interceptado,
em vez de depender apenas de NavigateToString. Os controles são ativados depois
do carregamento da imagem. Zoom manual e modo Preencher são preservados ao redimensionar.

## Vídeos da Internet

Arraste um link de vídeo para a janela ou use **Abrir link** / **Ctrl+L**.
São aceitos texto, links HTML de navegador, formatos de URL do Windows e atalhos .url.
Arrastar arquivos e pastas continua disponível. Texto comum dentro do editor não é
tratado como vídeo e continua com seu comportamento de edição.

| Tipo de link | Mecanismo | Limites |
| --- | --- | --- |
| Mídia HTTP/HTTPS direta: MP4, WEBM, áudio, HLS/M3U8, DASH/MPD e outros formatos compatíveis | LibVLC incluído | O servidor, o codec e a transmissão precisam ser compatíveis. Reproduzir uma extensão não garante reprodução de qualquer arquivo |
| Vídeo público YouTube, youtu.be e Shorts | Player incorporado do YouTube, com WebView2 | Pode ser bloqueado por região, idade, permissões de incorporação, política de autoplay ou exigência de login |
| Vídeo público Vimeo com link numérico comum | Player incorporado do Vimeo, com WebView2 | Depende das permissões do provedor; links privados/especiais podem não funcionar |
| Página genérica, playlist de site, conteúdo autenticado ou protegido por DRM | Sem extrator de páginas/DRM | Não há garantia de reprodução. Solicite o link direto para a mídia ou use o navegador |

Não há yt-dlp, extração de cookies de outro navegador, login automático ou tentativa
de contornar bloqueios. O botão **Abrir no navegador** está disponível nos players
incorporados. Links HTTP/HTTPS que não sejam desses provedores são tentados como mídia
direta: uma página HTML comum normalmente falha com mensagem explicativa.

O player direto mostra carregamento/buffer e falha de conexão. Se uma transmissão
não iniciar, há limite inicial de espera e opção **⋯ → Reabrir link**. Busca por posição
só funciona quando o servidor fornece duração e suporte a seek; transmissões ao vivo
podem não permitir avançar/retroceder. A repetição usa a preferência normal do player.
Os controles de YouTube/Vimeo pertencem ao player do próprio provedor.

Os links não entram nos recentes nem no armazenamento de posições de arquivos locais.
Parâmetros de URL não são mostrados no título. O perfil WebView2 de Internet é separado
do perfil dos documentos locais; o provedor recebe as conexões necessárias à reprodução
e pode armazenar cookies/cache nesse perfil. Isso não faz upload de documentos locais.

Sobre superfícies nativas (Office/WebView2/VLC), o arraste pode ser capturado pelo
próprio componente dependendo da versão do Windows. Nesse caso, solte na barra da
janela/tela inicial, ou use Abrir link. A integração de arrastar ainda precisa de
validação de ponta a ponta no Windows.

## Interface e correções

- Botão de início acessível durante a visualização e comandos compactos no cabeçalho.
- Recentes com nome, pasta e formato separados, truncamento e caminho completo no tooltip.
- Opção para limpar o histórico sem remover os arquivos.
- Erros com rolagem e ações de tentar novamente, abrir outro arquivo e voltar ao início.
- Espaço reservado às setas de pasta em PDFs, sem cobrir a área do leitor.
- Escape deixa os menus fecharem normalmente quando não há tela cheia/apresentação ativa.
- Atalhos de seta do player incorporado não são tomados pela navegação de arquivos.
- Cancelamento/fechamento impede atualizações tardias de imagens e de tela cheia.

Office integrado mantém o status **experimental**, os requisitos e limites da 0.9.2.
Não houve mudança para um mecanismo Office universal nem validação dele em Windows.

## Verificações realizadas

- Compilação integral C#/XAML e publicação self-contained Windows x64.
- 72 verificações CoreChecks: arquivos, preferências, salvamento, planilhas, capas e outros.
- 28 verificações MediaChecks: decodificação real de WebP estático com alfa, animação real,
  quadros distintos, reinício, nome acentuado, original preservado, arquivo inválido,
  limite, cancelamento e análise de URLs/HTML.
- 15 verificações do script de imagem e redimensionamento do leitor alternativo.
- Quatro verificações de associações do instalador.
- Verificação de integridade estrutural dos 804 executáveis/DLLs da publicação.

Os testes WebP executaram o codec nativo em Linux. **Não houve execução WPF ou instalação
real em Windows, nem reprodução online de ponta a ponta nesta sessão.** Ainda precisam
ser testados o arraste a partir de Chrome/Edge/Firefox, apresentação de WebP, áudio/vídeo
online, bloqueios dos provedores, reconexão, tela cheia, foco e DPI múltiplo no Windows.
Testes de parsing de links não são apresentados como comprovação de reprodução online.

Para executar os testes de mídia no ambiente de desenvolvimento:

```powershell
dotnet run --project tests-media/MediaChecks.csproj -c Release
```

Os pequenos WebPs em tests-media/fixtures são imagens geradas para testes; não são
arquivos pessoais. O aplicativo não exige ImageMagick, ferramentas de desenvolvimento
ou SDK para uso final. SkiaSharp usa licença MIT; os avisos do Skia estão em licenses/.
