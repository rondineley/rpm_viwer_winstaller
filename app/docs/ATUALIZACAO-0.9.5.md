# RPM Viewer 0.9.5 — miniaturas no Explorador

## Uso

1. Feche o RPM Viewer anterior e execute o novo instalador x64.
2. No Explorador, escolha Exibir > Ícones médios, grandes ou extragrandes.
3. Em Opções de Pasta > Modo de Exibição, desmarque **Sempre mostrar ícones, nunca miniaturas**. Habilite **Exibir ícone de arquivo nas miniaturas** para o símbolo pequeno.
4. Defina o RPM Viewer como padrão das extensões desejadas pelo Windows/Abrir com. O instalador não modifica UserChoice nem impõe novos padrões.
5. Reabra a pasta ou pressione F5. O cache do Windows pode atrasar a atualização de miniaturas já existentes.

O ícone pequeno é a sobreposição TypeOverlay administrada pelo Windows, e não uma marca desenhada na imagem. Seu tamanho depende da escala e da exibição do Windows. Sem miniatura disponível, permanece o ícone normal. A barra de tarefas e o atalho do programa não foram reduzidos.

## Conteúdo gerado

| Família | Miniatura | Condições e limites |
|---|---|---|
| JPG/JPEG/PNG/WEBP/BMP/GIF/TIFF | Imagem, mantendo proporção e transparência | WebP usa Skia incluído; outros usam WIC/WPF. GIF e WebP animados exibem o primeiro quadro. Limite de 100 MP e limites específicos do decodificador. |
| MP4/MKV/MOV/AVI/WEBM | Quadro real do vídeo, em torno do primeiro segundo | LibVLC incluído, sem áudio durante geração. Depende de codec/faixas válidas e do limite de tempo. |
| PDF | Primeira página | Renderizador local do Windows. Protegidos por senha não solicitam senha no Explorador: ficam com ícone. |
| Word/PowerPoint/OpenDocument e variantes compatíveis | Prévia incorporada, quando existente; caso contrário, primeira página/slide após conversão | Sem prévia incorporada, precisa do LibreOffice. Não instala o componente ao explorar uma pasta. Documentos até 256 MiB para miniaturas; fidelidade depende do mecanismo. |
| Excel e variantes | Prévia incorporada ou primeira página convertida | Sem LibreOffice, tenta uma prévia simplificada dos valores armazenados nas primeiras linhas/colunas de XLS/XLSX/XLSB e variantes reconhecidas pelo ExcelDataReader. Não recalcula fórmulas nessa alternativa. ODS/FODS sem prévia precisam de LibreOffice. |
| Música | Capa embutida MP3/FLAC, capa próxima ao arquivo ou forma de onda real do início | Sem capa extraível, decodifica até os três primeiros segundos. A forma de onda não representa toda a faixa. Arquivos incompatíveis ficam com ícone. |
| Código, texto, Markdown, HTML, configurações, CSV | Primeiras linhas como texto | Até 16.384 caracteres lidos, 32 linhas exibidas e 100 caracteres por linha; detecta BOM e tenta Windows-1252 se UTF-8 for inválido. HTML/scripts não são executados. CSV não é mostrado como uma planilha formatada. |

São registradas 120 extensões já aceitas pelo aplicativo. Isso não significa suporte perfeito a todos os conteúdos dessas extensões. Nomes sem extensão como Dockerfile e Makefile não recebem um registro individual por nome no Shell. Links da Internet, arquivos virtuais especiais e pastas não recebem miniaturas próprias nesta versão. Miniatura de arquivos cujo conteúdo muda durante a leitura pode ficar desatualizada até o Windows invalidar o cache.

## Integração e desempenho

- DLL C++ x64 pequena, IThumbnailProvider + IInitializeWithStream, sem desativar o isolamento do Shell.
- Processamento pesado no RPMViewer.exe em modo privado sem janela; não abre uma janela do programa para cada arquivo.
- Registros próprios em HKCU, provedores por extensão apenas quando não há provedor direto registrado e provedor nos ProgIDs do RPM. Provedores diretos existentes não são substituídos. Se o provedor de outro aplicativo falhar, esta versão não o substitui automaticamente.
- Imagem final até 512 px, duas solicitações simultâneas por sessão e espera curta quando ocupado. Em pastas grandes, as miniaturas aparecem gradualmente.
- Processos filhos próprios limitados por Job Object a 768 MiB e até 18 segundos, além do cancelamento de 14 segundos do worker. Encerramento não atinge o RPM Viewer aberto pelo usuário nem seu LibreOffice existente: a conversão usa perfil único.
- Usa o caminho local do IStream somente após conferir tamanho e prefixo. Se não houver caminho utilizável, materializa uma cópia do stream até 64 MiB. Streams maiores sem caminho podem não produzir prévia. Caminhos UNC não são encaminhados diretamente ao worker.
- Temporários em LocalLow/RPMViewer/ThumbnailWork, removidos ao concluir. Resíduos de falhas com mais de duas horas são removidos gradualmente em solicitações posteriores. O Windows mantém seu próprio cache de miniaturas; o botão de cache do aplicativo não limpa o cache global do Windows.
- Conversão Office sobre cópia, com macros desativadas, links sem atualização automática e perfil separado. Nada é enviado a servidor. PDFs digitalizados são renderizados como imagem, sem OCR.
- Desinstalação remove apenas registros próprios e notifica o Shell. DLL em uso pode exigir reinício para ser removida. A versão portátil não faz registros persistentes no Windows.

## Verificação desta entrega

Compilação Release .NET para Windows x64 sem erros/avisos; DLL nativa e cliente de teste compilados para x64. 143 verificações automatizadas passaram: 89 núcleo (incluindo prévias textuais), 28 mídia, 15 visualizador web de imagem, 4 associações e 7 catálogos/registros/limites da nova integração. Os testes de registros são estáticos, não são prova de execução no Explorador.

805 executáveis/DLLs publicados tiveram a estrutura PE validada. Exportações DllGetClassObject/DllCanUnloadNow e dependências Windows da DLL conferidas. Cliente nativo de teste incluído no código-fonte; o build Windows o executa com WebP estático/animado, texto acentuado, HTML e PDF antes de criar o instalador.

**Não houve Windows real disponível nesta sessão. Não foram executados o cliente nativo, o COM no dllhost, o Explorador, a instalação/desinstalação, a conversão Office nem os callbacks de vídeo/áudio no Windows.** Essa integração deve ser tratada como experimental até validação desses pontos em Windows 10/11 x64. Arquivos protegidos, corrompidos, permissões insuficientes e políticas do sistema podem impedir miniaturas sem impedir a abertura manual do arquivo.

## Referências técnicas

- https://learn.microsoft.com/en-us/windows/win32/shell/thumbnail-providers
- https://learn.microsoft.com/en-us/windows/win32/shell/building-thumbnail-providers
- https://learn.microsoft.com/en-us/windows/win32/api/thumbcache/nn-thumbcache-ithumbnailprovider
