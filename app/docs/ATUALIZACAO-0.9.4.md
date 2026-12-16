# RPM Viewer 0.9.4 — edição Office e várias janelas

## O que mudou

- Aberturas não são mais encaminhadas para um processo existente: cada execução abre uma janela independente. Menu Nova janela e Ctrl+N.
- Marcador de recuperação individual por processo; finalizar uma janela não apaga o marcador de outra.
- Gravação das preferências com trava entre processos e mesclagem por alterações: volume, histórico e posições de arquivos diferentes não são apagados por uma janela que iniciou com estado antigo. Para o mesmo campo/arquivo, prevalece a última alteração salva.
- Conversões simultâneas aproveitam a primeira entrada de cache completa em vez de substituir um PDF já aberto.
- Área Office clara com identificação do tipo, menus arredondados, barra compacta, seletores de fonte/tamanho e controles que se redistribuem em janelas menores. O conteúdo e os comandos continuam reais, via LibreOffice.
- Em vez de apenas informar a falta da ponte UNO/COM, a tela oferece preparação do componente, nova tentativa, alternativa de leitura e detalhes técnicos.

## Preparação do Office

**Preparar editor Office…** baixa LibreOffice 26.2.6 x64 (373252096 bytes / 356 MiB), confere tamanho e SHA-256 antes de executar e abre o MSI oficial interativo. Não instala nada silenciosamente ao abrir um documento. Não envia documentos ao servidor. Download cancelável, arquivos parciais removidos, exclusão mútua entre preparações, retorno de cancelamento/erro/reinício tratado. Uma vez iniciado o MSI, o cancelamento é feito na janela oficial, sem matar o instalador ou processos Office existentes.

SHA-256 fixado: `f9877032fd908beb9c0ddf06df4af5c2e85f419c42e14876c4cce5aae5fb2660`.
Metadados oficiais conferidos em 02/11/2026:
https://download.documentfoundation.org/libreoffice/stable/26.2.6/win/x86_64/LibreOffice_26.2.6_Win_x86-64.msi.meta4

Download:
https://download.documentfoundation.org/libreoffice/stable/26.2.6/win/x86_64/LibreOffice_26.2.6_Win_x86-64.msi

A preparação precisa de internet, espaço livre (~2 GB) e possivelmente administrador. Não acompanha uma cópia offline do LibreOffice. A edição posterior é local/offline. A instalação existente pode ser atualizada/reparada pelo MSI; o usuário decide na interface oficial. Se a ponte não aparecer depois de instalar, reinicie o RPM Viewer; se solicitado pelo MSI, reinicie o Windows.

## Compatibilidade e limites

Writer: DOC/DOCX/DOCM/DOT/DOTX/DOTM/ODT/OTT/FODT/RTF.
Calc: XLS/XLSX/XLSM/XLSB/XLT/XLTX/XLTM/ODS/OTS/FODS/CSV.
Impress: PPT/PPTX/PPTM/PPS/PPSX/PPSM/POT/POTX/POTM/ODP/OTP/FODP.
São filtros do LibreOffice: documentos individuais podem falhar ou perder recursos ao converter. Nem todos os formatos de entrada podem ser usados como saída. Fórmulas são calculadas pelo Calc, sem promessa de paridade com Excel. Fontes, macros, animações, transições, vínculos e objetos incorporados têm limitações. Macros são bloqueadas na abertura integrada. Access, Outlook, Project, Publisher e OneNote não são suportados.

Não é Google Docs/Sheets/Slides; não inclui compartilhamento, conta ou edição colaborativa. A interface do conteúdo, menus de contexto e diálogos nativos permanecem do LibreOffice. Arquivos já abertos no LibreOffice são recusados no modo integrado para não assumir controle nem fechar documentos de outra janela; use outro arquivo ou feche o documento antes. Não há limite de janelas RPM, mas memória e recursos do Windows são finitos.

## Validação

129 verificações automatizadas passaram: 82 do núcleo, 28 de mídia, 15 do visualizador web de imagem e 4 das associações do instalador. XML do tema verificado. Compilação Release sem avisos nem erros. Testes de mesclagem de preferências, marcadores individuais, rejeição de pacotes ausentes/truncados, regressão dos visualizadores e compilação/publicação Windows x64. Os testes não executam o LibreOffice nem comprovam a instalação no Windows. Não foi possível validar nesta sessão a GUI Windows, UAC/MSI, incorporação UNO, impressão ou várias janelas reais. Esses pontos continuam experimentais e exigem teste em Windows sem ferramentas de desenvolvimento.
