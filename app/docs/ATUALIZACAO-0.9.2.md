# RPM Viewer 0.9.2 — Office integrado experimental, salvar e redimensionar

## Interface Office

Esta versão adiciona uma superfície nativa de edição dentro do RPM Viewer, com
menus compactos, barra de formatação e tema claro inspirado na referência fornecida.
O conteúdo é renderizado pelo LibreOffice local, não por um editor HTML simplificado.
Não é uma cópia exata do Google Docs e não inclui nuvem, conta, compartilhamento ou
coedição. O tema AMOLED continua nos visualizadores de mídia/código e na janela externa.

**O modo integrado é experimental e não foi executado em Windows nesta entrega.**
É necessário instalar o LibreOffice x64 oficial, com sua ponte de automação UNO/COM.
Somente indicar uma pasta portátil de soffice.exe não registra essa ponte. O instalador
do RPM Viewer não inclui o LibreOffice; a opção anterior de edição em janela própria
permanece disponível para distribuições portáteis ou instalações sem a ponte.

Ao abrir um documento Office, o modo integrado é tentado por padrão. Se não estiver
disponível, a mensagem explica o requisito e oferece **Abrir visualização alternativa**.
O menu ⋯ permite desativar **Office integrado (experimental)**; a escolha é persistida.
Não há fallback disfarçado como edição completa.

O frame pertence apenas ao documento aberto pelo RPM Viewer. Documentos já abertos no
LibreOffice são recusados pelo modo integrado, para não assumir o controle de outra
janela. Fechar o RPM Viewer não encerra o desktop inteiro do LibreOffice.

### Comandos implementados

- Salvar, salvar como em formatos da mesma família, exportar PDF e imprimir.
- Desfazer/refazer, recortar/copiar/colar, selecionar tudo e localizar/substituir.
- Aplicar fonte/tamanho à seleção, negrito, itálico e sublinhado.
- Zoom, navegador e painel de propriedades via comandos nativos do LibreOffice.
- Comandos específicos para Writer, Calc e Impress. Comandos indisponíveis para o
  documento geram mensagem em vez de serem apresentados como executados.
- Indicação de alterações e atualização do nome após salvar como; confirmação de
  alterações antes de substituir/fechar o arquivo pelo RPM Viewer.

Os campos de fonte/tamanho são comandos de aplicação à seleção: não refletem todos
os estados da seleção do mecanismo. Parte dos comandos abre diálogos nativos do
LibreOffice. Rulers, páginas, abas de planilhas e painéis dependem da versão dele.
Atalhos dentro da superfície nativa são tratados pelo próprio LibreOffice; atalhos
na barra WPF são tratados pelo RPM Viewer. Isso precisa de validação de foco no Windows.

### Formatos e limites reais

| Família | Extensões encaminhadas | Estado |
| --- | --- | --- |
| Word e Writer | DOC, DOCX, DOCM, DOT, DOTX, DOTM, ODT, OTT, FODT, RTF | Dependente do LibreOffice; importação/edição/fidelidade variam; integração Windows não validada |
| Excel e Calc | XLS, XLSX, XLSM, XLSB, XLT, XLTX, XLTM, ODS, OTS, FODS, CSV | Dependente do LibreOffice; fórmulas e recursos proprietários podem diferir; integração Windows não validada |
| PowerPoint e Impress | PPT, PPTX, PPTM, PPS, PPSX, PPSM, POT, POTX, POTM, ODP, OTP, FODP | Dependente do LibreOffice; animações, mídia, fontes e modelos podem diferir; integração Windows não validada |
| Access, Outlook, Project, Publisher, OneNote | ACCDB/MDB, PST/OST/MSG, MPP, PUB, ONE/ONEPKG | Não suportados como editores; mensagem específica ao tentar abrir |

Reconhecer e encaminhar uma extensão **não comprova renderização nem compatibilidade
com todos os documentos daquele formato**. Não existe suporte universal a qualquer
arquivo do pacote Office nesta versão. Arquivos inválidos, protegidos, com recursos
específicos ou modelos incompatíveis podem não abrir.

Salvar como oferece DOCX/ODT/DOC/RTF para Writer, XLSX/ODS/XLS para Calc e
PPTX/ODP/PPT para Impress. Exportar PDF preserva o caminho do documento aberto.
Converter arquivos habilitados para macro ou modelos pode perder macros e recursos;
o aviso de compatibilidade aparece antes da conversão. Não se promete preservação
de VBA. Para arquivos sem suporte de exportação no formato original, use Salvar como.

A abertura integrada solicita MacroExecMode.NEVER_EXECUTE=0 e UpdateDocMode.NO_UPDATE=0.
Não é uma sandbox: o próprio LibreOffice continua sendo um programa completo, com
suas funções nativas. Não há execução de código pelo editor textual do RPM Viewer.

## Salvar texto e código

A versão anterior confirmava a substituição no diálogo do Windows e depois recusava
todos os arquivos existentes. Agora a substituição confirmada é permitida, protegida
por verificação do conteúdo e troca atômica. Se o destino mudar depois da seleção,
o salvamento é recusado para não sobrescrever a nova versão.

Salvar como tem janela própria com proprietário definido, altura ajustada ao conteúdo,
rolagem e botões acessíveis. Oferece:

- Preservar codificação, UTF-8 com/sem BOM, UTF-16 com BOM ou Windows-1252.
- Preservar convenção de quebras de linha, ou selecionar CRLF/LF/CR.
- Backup opcional antes de substituir, com nome único .rpm-backup-….bak ao lado do destino.
- Escolha de pasta, nome e extensão no diálogo nativo do Windows.

A alteração de extensão em arquivos de texto não os transforma em Office. Caracteres
que não cabem na codificação escolhida geram erro sem alterar o original.

## Redimensionamento

O nome do arquivo agora ocupa somente a coluna central da barra superior: não fica
desenhado por cima dos comandos e dos botões de janela. A largura mínima passou a
640 DIP. A tela inicial muda de seis para três colunas em janelas menores, o texto
auxiliar do cabeçalho é recolhido e o rodapé usa colunas Auto/*/Auto.
Menus e ferramentas Office/texto quebram linha ou oferecem rolagem. A grade alternativa
de planilhas também reorganiza a barra, e a janela de importação CSV ajusta a altura.
A superfície Office é redimensionada em pixels reais, com atualização agrupada.

## Verificações e o que falta testar

- Compilação integral C#/XAML e publicação .NET self-contained para Windows x64.
- 72 verificações de lógica passaram, incluindo substituição com backup, conflito de
  destino, codificação, quebras de linha e limites das famílias Office.
- Quatro verificações das associações passaram, sem tomar o programa padrão atual.
- Não houve execução WPF, COM/UNO, LibreOffice ou instalador em Windows.
  Não foram medidas velocidade, fidelidade ou fluidez da interface.
- Ainda é necessário testar em Windows 10/11: abertura real das famílias Office,
  salvar/reabrir, senha, impressão, modelo/VBA, fechamento por atalhos nativos,
  alternância de foco, DPI 100/125/150/200%, múltiplos monitores e redimensionamento
  entre 640×480 e tela maximizada. O rótulo experimental só deve sair depois disso.

Referências técnicas oficiais:

- https://api.libreoffice.org/docs/idl/ref/interfacecom_1_1sun_1_1star_1_1awt_1_1XSystemChildFactory.html
- https://api.libreoffice.org/docs/idl/ref/interfacecom_1_1sun_1_1star_1_1frame_1_1XComponentLoader.html
- https://api.libreoffice.org/docs/idl/ref/namespacecom_1_1sun_1_1star_1_1frame_1_1FrameSearchFlag.html
- https://api.libreoffice.org/docs/idl/ref/namespacecom_1_1sun_1_1star_1_1document_1_1MacroExecMode.html
- https://api.libreoffice.org/docs/idl/ref/namespacecom_1_1sun_1_1star_1_1document_1_1UpdateDocMode.html

Não foram incorporados novos componentes de terceiros ao pacote; a automação usa a
instalação separada do LibreOffice. As licenças anteriores continuam em licenses/.
