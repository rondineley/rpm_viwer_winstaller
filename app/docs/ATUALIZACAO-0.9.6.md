# RPM Viewer 0.9.6 — pesquisa, rolagem e transmissões

## Pesquisa

- Os dois campos fixos e os botões Localizar/Substituir saíram da barra do editor de texto/código.
- **Ctrl+L** abre uma janela de pesquisa no leitor ativo quando há suporte. No editor, Enter localiza a próxima ocorrência, retorna ao início e destaca o trecho sem fechar a janela. Esc fecha. A substituição fica em um painel opcional recolhido, sem edição automática.
- **Ctrl+F** continua como alternativa nos leitores que já ofereciam pesquisa.
- PDFs e planilhas internas também abrem essa janela; PDF avança entre ocorrências e páginas. PDFs sem texto extraível informam a falta de texto/OCR.
- Office integrado encaminha a consulta ao mecanismo LibreOffice por ExecuteSearch. A captura do atalho em controles nativos depende da integração do mecanismo. O botão/menus do leitor continuam disponíveis.
- Para abrir links, o atalho mudou para **Ctrl+Shift+L**, além do botão Abrir link.
- Players e o leitor PDF do navegador não oferecem a nova janela de pesquisa: use Ctrl+F quando a página/mecanismo o oferecer. Não há pesquisa por fala/áudio nem OCR.

## Rolagem

Barras próprias WPF agora usam trilho escuro, indicadores arredondados, sem os botões clássicos brancos, em orientação vertical e horizontal. A rolagem por roda, arraste e clique no trilho foi mantida. O canto dos ScrollViewers acompanha o tema.

WebView2 recebe o estilo FluentOverlay e preferência de cores escuras; páginas recebem CSS de barras compactas escuras. O CSS não altera os arquivos originais. Algumas páginas podem rejeitar ou sobrescrever estilos; conteúdo externo e o leitor PDF interno do navegador dependem do runtime.

No Office incorporado, propriedades por visualização ocultam barras nativas quando o mecanismo oferece essas propriedades. A navegação por roda/teclado permanece a cargo do LibreOffice. Não se altera o tema global do Windows nem as preferências globais do LibreOffice. **Não é possível garantir o mesmo visual em todos os controles nativos de terceiros ou nos diálogos Abrir/Salvar/Imprimir do Windows.** Esses controles podem manter o tema do sistema/mecanismo.

## Lives e páginas de plataformas

Abrir link oferece três modos:

1. **Automático:** links conhecidos de mídia (HLS .m3u8, DASH .mpd e extensões comuns) seguem para LibVLC; links YouTube/Vimeo de vídeo usam player incorporado; outras páginas seguem para WebView2.
2. **Mídia direta / live:** usar para um endereço de mídia autorizado, inclusive endpoints sem extensão que o modo automático não reconheça.
3. **Página da plataforma:** abre a página dentro do programa, inclusive páginas de canais/eventos, sujeita às regras do próprio site. Há opção de abrir no navegador externo.

Suporte adicional de reconhecimento para YouTube @canal/live e Vimeo /event/id. Outros sites como páginas de canais são abertos como páginas web; isso **não certifica compatibilidade com todas as plataformas**. Links expirados, região, codecs, login, pop-ups de autenticação, player incompatível com WebView2, acesso pago e DRM podem impedir a reprodução. O programa não extrai URLs ocultas de plataformas, não remove DRM, não contorna assinatura nem oferece acesso a conteúdo sem autorização.

O modo selecionado é lembrado enquanto o link está aberto para recarregar/reconectar. Transmissões sem duração conhecida mostram “TRANSMISSÃO”; a busca por posição só fica disponível quando o servidor/mídia permite. Não há gravação nem promessa de retomada de um ponto numa live sem DVR.

## Redução de anúncios — limite importante

A opção persistente **Reduzir anúncios de rede (não remove todos)** está ativa por padrão. No player web, bloqueia requisições HTTP/HTTPS de uma lista pequena de domínios publicitários: doubleclick.net, googlesyndication.com, googleadservices.com, adnxs.com, adsrvr.org, advertising.com e ads-twitter.com, incluindo subdomínios. Correspondências verificam limites de domínio para não bloquear nomes parecidos. O mecanismo também impede novas janelas e downloads automáticos.

O filtro pode reduzir anúncios de rede, mas **não torna qualquer plataforma livre de anúncios**. Anúncios entregues pelo mesmo domínio do conteúdo, inseridos no próprio vídeo/áudio ou no sinal HLS/DASH continuam presentes. O filtro não é aplicado ao sinal decodificado pelo LibVLC. Se uma página falhar por depender de um domínio bloqueado, a opção pode ser desativada pelo menu, sem apagar preferências ou arquivos. A lista não se atualiza automaticamente e não usa extensões pagas.

O perfil web usa cache/cookies locais do WebView2. Senhas não são coletadas pelo aplicativo; salvamento automático de senhas e preenchimento automático ficam desativados. A reprodução online precisa de internet e segue as políticas da plataforma.

## Verificação

159 verificações automatizadas passaram: 103 do núcleo (pesquisa, roteamento e limites do filtro), 30 de mídia/links/WebP, 15 do visualizador web, 4 de associações e 7 da integração de miniaturas. Compilação/publicação Release para Windows x64 concluída sem erros/avisos. XML/XAML conferido; os testes de domínio e links são testes de lógica, **não testes de reprodução nem de remoção de anúncios reais**.

Não houve ambiente Windows real disponível nesta sessão. A aparência, atalhos no componente Office, execução de lives/players, filtro em plataformas reais e instalação/desinstalação ainda precisam de validação em Windows. A integração Office e a integração do Explorador continuam experimentais.

Referências:
- https://learn.microsoft.com/en-us/microsoft-edge/webview2/concepts/overview-features-apis
- https://learn.microsoft.com/en-us/microsoft-edge/webview2/reference/winrt/microsoft_web_webview2_core/corewebview2scrollbarstyle
- https://docs.videolan.me/libvlcsharp/docs/how_do_I_do_X.html
