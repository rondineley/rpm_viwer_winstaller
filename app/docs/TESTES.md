# RPM Viewer 0.10.1 — validação desta entrega

217 verificações automatizadas concluídas: 101 núcleo/regressão, 60 editor Office offline, 30 mídia/WebP/links, 15 comportamento de imagens em JavaScript, 4 associações de arquivo e 7 verificações estáticas da integração de miniaturas. Esses números não representam testes de interface Windows.

Os testes Office cobrem leitura e edição DOCX/XLSX/PPTX, salvar e reabrir cópias, acentos, quebras e tabs, fonte/alinhamento, inserção de parágrafo, fórmulas sem recálculo, shared strings, abas ocultas, células mescladas, referências de estilo, invalidação de caches, ordem dos slides, preservação de partes/mídias e bytes do original, destinos existentes, assinatura, DTD/entidades, profundidade XML, tamanho de fonte não finito, fontes com URI e cancelamento. Três arquivos editados também passaram pela validação estrutural do Open XML SDK 3.3.0, dependência apenas de testes. Foram corrigidos problemas de ordenação XML detectados durante essa validação. Não se trata de prova de compatibilidade com todo arquivo Office.

Compilação/publicação C#/WPF para Windows x64 self-contained: .NET SDK 8.0.427. Os 805 executáveis/DLLs publicados foram verificados quanto à integridade estrutural PE. O provedor nativo do Explorador foi reutilizado sem alterações a partir do pacote anterior verificado. O novo worker Office não inicia nenhum conversor/processo Office.

O instalador NSIS inclui o runtime offline oficial WebView2, verificado por SHA-256, e não contém o MSI LibreOffice. Sua aplicação e o runtime são extraídos e comparados com os arquivos de origem. Não exige ferramentas de desenvolvimento nem internet para o uso básico após a instalação.

17 cenários adicionais de geometria verificam conversão ponto/EMU para slides de tamanhos físicos diferentes, normAutofit numérico/percentual, largura/altura, deslocamento negativo, ancoragem, grupos, rotação, recorte srcRect, placeholders, ajuste em três viewports e preservação do XML. OfficeDark.xaml foi compilado como recurso WPF; isso valida a sintaxe do recurso, não sua aparência real.

A captura ObrigaHISTÓRIA.pptx foi usada como referência do bug, mas o arquivo PPTX não estava disponível. Não há validação visual desse arquivo exato.

## Pendências reais

Não houve execução em Windows real nesta sessão. Permanecem pendentes: instalação limpa/sem internet em máquina sem ferramentas, WebView2 presente/ausente, UAC/reboot, aparência WPF e redimensionamento, edição por teclado/mouse, salvar/imprimir pelos diálogos Windows, impressão paginada, arraste, associações e miniaturas no Explorador. Não há screenshots reais desta versão executando em Windows. Não foi prometido editor completo equivalente a Google Docs/Excel/PowerPoint; o suporte é básico e experimental conforme OFFICE-OFFLINE.md.
