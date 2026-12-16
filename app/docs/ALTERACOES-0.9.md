# RPM Viewer 0.9.0

## Barra e botões

Cabeçalho de exibição com 32 pixels (antes, 44). Botões de legenda planos, com áreas de 44×32 e glifos de 10 pixels: minimizar, maximizar/restaurar e fechar. Fechar ganha realce vermelho no hover. Tema AMOLED mantido.

## Causa concreta do erro 0xc000007b

A msedge.dll do pacote anterior estava truncada: 190.382.080 bytes, enquanto a tabela PE exigia seções até o byte 355.147.264. O ZIP era válido porque o arquivo já havia entrado incompleto no pacote. Foi falha de empacotamento.

O CAB oficial 156.0.4314.42 x64 foi baixado novamente. SHA-256:
cb4612ce79a62a0be094301a72f73cf91bb250f5e83dc51886f66a083fc0694f

A msedge.dll corrigida tem 355.157.320 bytes; SHA-256:
e30fdd5b7778300b363d9f4fa994a7970a5929a1eadf40c576f0cf3861b1a06b

A extração foi concluída antes de copiar o componente. A estrutura PE dos 841 executáveis/DLLs da pasta portátil foi validada. O build Windows agora verifica assinatura Microsoft de msedgewebview2.exe E msedge.dll e valida a estrutura de todas as DLLs/EXEs antes de compactar. O programa também recusa um runtime local truncado antes de iniciá-lo. O WebView2 instalado tem preferência para leitores opcionais.

## PDF nativo

PDFs e documentos Office convertidos abrem, por padrão, com Windows.Data.Pdf, componente do próprio Windows. Esse caminho não inicia msedgewebview2.exe nem carrega msedge.dll.

Inclui páginas com rolagem e virtualização, página por número, ajuste à largura/zoom, solicitação de senha, restauração da página, extração/pesquisa de texto com PdfPig e painel de texto selecionável para cópia. Não há OCR. A impressão usa páginas rasterizadas. Texto pode ter ordem/extração diferente da página original. Não há seleção diretamente sobre a imagem da página, miniaturas, sumário, rotação interativa ou modo de duas páginas nesse leitor nativo.

O menu oferece **Leitor PDF completo (WebView2)** para usar os recursos do leitor do navegador quando desejado; o runtime do pacote foi corrigido. Os recursos desse modo continuam dependendo do runtime.

## Vídeos

Pré-carregamento em segundo plano na tela inicial; motor único por sessão. É gerado plugins.dat uma vez por versão de LibVLC quando a pasta é gravável, com --reset-plugins-cache e descarte da instância geradora para descarregar o banco. Nas aberturas seguintes, um cache válido permite --no-plugins-scan. O media player usa buffer local de 100 ms.

A primeira preparação ainda pode demorar e a geração do cache pode ser impedida por permissões. Não há benchmark no Windows nem promessa de tempo fixo. Os logs registram a duração de preparação do motor; não representam tempo até o primeiro frame. A fonte do procedimento de cache é a documentação oficial de boas práticas do LibVLCSharp.

## Planilhas

XLSX ganha grade branca semelhante à área de células do Excel, cabeçalhos de linhas/colunas, seleção verde, abas e barra de fórmulas somente leitura. O parser preserva fonte de célula, tamanho, negrito/itálico, cores sólidas, bordas, alinhamento, quebra de texto, alturas, larguras, linhas/colunas ocultas, mesclagens e formatos numéricos usuais/customizados. Fórmulas são mostradas com valores armazenados: não há recálculo no leitor XLSX.

A grade desenha apenas as células do viewport e mantém dados em arquivo temporário, com cache de linhas. Suporta pesquisa e cópia de intervalos (até 100 mil células por cópia). Os arquivos originais não são alterados, e nenhum link, fórmula ou macro é executado pelo leitor.

**Não é uma reprodução idêntica do Excel.** Gráficos/imagens, formatação condicional, temas especiais, rotação de texto, painéis congelados, overflow de texto, rich text com estilos por trecho e alguns formatos/locales podem diferir ou não aparecer. Fontes ausentes são substituídas pelo Windows. Medidas de coluna são aproximadas à métrica usual do Excel.

XLS: com LibreOffice, converte em segundo plano para XLSX no cache e usa a nova grade; a conversão pode recalcular fórmulas e alterar a fidelidade. Sem LibreOffice, mantém o leitor anterior de valores, sem estilos completos. CSV continua com a grade de valores e escolha de separador/codificação. ODS continua como PDF convertido.

O menu **Visualização de impressão (LibreOffice)** oferece outra forma de conferir páginas/objetos das planilhas. Usa áreas de impressão do documento e não garante equivalência perfeita. Depois é possível voltar à grade.

## Verificação e requisitos

C# e XAML publicados para Windows x64; 39 verificações .NET passaram (incluindo fixtures XLSX com estilos, fórmulas e mesclagens; PDF com texto real; PE truncado). As 12 verificações de GIF/WEBP e quatro de associações também passaram. Integridade do ZIP e presença dos componentes verificadas.

Windows 10 1809+ / Windows 11 x64. .NET, LibVLC, projeções WinRT e WebView2 incluídos. LibreOffice continua externo/opcional. Novas bibliotecas: ExcelNumberFormat (MIT) e PdfPig (Apache-2.0); avisos em licenses/.

Não houve execução WPF no Windows. Renderização nativa PDF, impressão, aparência real das células, controles de janela, geração/reuso de plugins.dat e desempenho precisam de validação real. O erro de componente truncado foi reproduzido estruturalmente e corrigido nos bytes do pacote; isso não equivale a um teste completo da aplicação no computador do usuário.
