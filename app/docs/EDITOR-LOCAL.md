# Edição local de Office, código e texto

Esta atualização foi compilada como RPM Viewer 0.9.1 e empacotada em instalador Windows x64.
A versão portátil anterior não recebe estas mudanças automaticamente.

## Office: modalidade escolhida, somente no computador

Visualização de DOC/DOCX/ODT/RTF, XLS/XLSX/ODS/CSV e PPT/PPTX/ODP,
com os mecanismos anteriores do RPM Viewer. O botão **Editar no LibreOffice**
abre Writer, Calc ou Impress em janela própria, com seus menus de edição,
fórmulas, páginas, slides e impressão. Não requer Microsoft Office nem servidor.
Instale o LibreOffice oficial, ou configure uma distribuição portátil completa
no menu **Configurar LibreOffice**. O LibreOffice não acompanha esta atualização.

Depois de salvar no LibreOffice, use **⋯ → Recarregar arquivo** no RPM Viewer.
A grade XLSX interna continua somente leitura, mostrando os resultados armazenados.
O recálculo e a edição de planilhas são feitos pelo Calc; compatibilidade com
fórmulas, fontes, gráficos, animações e objetos do Microsoft Office não é perfeita.

Isso **não é um Google Docs integrado**: não há coedição, comentários compartilhados,
histórico na nuvem ou editor Office incorporado. Uma solução desse tipo exigiria
outro mecanismo e infraestrutura, como ONLYOFFICE Docs/Collabora Online.
Não existe promessa de editar todos os formatos Office e seus recursos sem perdas.
Os formatos listados acima são os encaminhados nesta versão; formatos protegidos,
documentos inválidos e recursos incompatíveis podem falhar. Modelos e outros
formatos não listados não foram adicionados como se tivessem suporte completo.

O editor usa perfil separado OfficeEditor-v2, com segurança de macros elevada
e atualização de links de Writer/Calc desativada. Não é uma sandbox. Alterar e salvar
no LibreOffice modifica o original; use Salvar como quando quiser preservar uma cópia.

## Editor interno de código e texto

Abra pelo botão **Código e texto**, Ctrl+O, arrastando o arquivo ou **Abrir com**.
Suporte textual para JS/TS/JSX/TSX, Python, C/C++, C#, Java, PHP, Ruby, Go,
Rust, Swift, R, Julia, HTML, CSS, SCSS/SASS, Less, XML, Markdown, JSON,
YAML, TOML, INI, shell/PowerShell, TXT, LOG e outras extensões na tabela FileKinds.
Dockerfile, Dockerfile.dev, Makefile e alguns arquivos de configuração sem extensão
também são reconhecidos. HTML, Markdown e scripts abrem como texto; não são executados.

- Salvar (Ctrl+S), salvar cópia (Ctrl+Shift+S), desfazer/refazer e menu de contexto.
- Busca sem diferenciar maiúsculas, substituição da ocorrência selecionada,
  seleção/cópia, tabulação, quebra de linha e zoom da fonte com Ctrl+roda.
- Linha/coluna, codificação e indicação de alterações não salvas na barra do editor.
- Impressão de texto pelo diálogo do Windows (Ctrl+P).
- Fonte e quebra de linha são lembradas ao fechar o editor normalmente.
- Aviso Salvar/Descartar/Cancelar antes de fechar ou substituir um texto alterado.
- No CSV, a abertura normal continua tabular. Use **⋯ → Editar CSV como texto**,
  ou escolha-o pelo botão Código e texto. A edição textual não recalcula fórmulas.

É um editor de texto, **não uma IDE**: não inclui execução, compilador, depurador,
autocomplete, realce de sintaxe ou validação específica de cada linguagem.

## Codificação e segurança de gravação

Limite de 20 MB; arquivos maiores são recusados antes da alocação principal.
UTF-8 com/sem BOM e UTF-16/UTF-32 com BOM são detectados. UTF-8 inválido gera
mensagem, sem substituir caracteres silenciosamente; textos antigos podem ser
reabertos explicitamente como Windows-1252. Conteúdo binário é recusado.
UTF-16 sem BOM e outras codificações não são detectados automaticamente.

A codificação e o BOM são preservados. Ao salvar, quebras de linha são uniformizadas
conforme a convenção encontrada: CRLF, LF ou CR; arquivos mistos são normalizados.
A gravação usa temporário na mesma pasta, flush e substituição do original.
Se o conteúdo original mudou em outro programa, Salvar recusa a sobrescrita.
Use Salvar como para criar uma nova cópia: o comando exige um nome ainda inexistente.
Não há salvamento automático nem recuperação de texto não salvo após falha do sistema.

## Validação desta atualização

- 53 verificações executadas em .NET: gravação real, acentos, BOM, LF/CRLF,
  conflito externo, cópia, binário, codificação inválida, Windows-1252, limite,
  cancelamento, temporários e roteamento dos formatos/nomes especiais.
- Quatro verificações do registro de associações passaram, sem mudar os padrões
  atuais do usuário. A versão portátil usa o Abrir com manual do Windows.
- TextEditorViewer e suas dependências foram compilados contra as referências WPF
  do .NET 8.0.33, usando o compilador C# do SDK 8.0.427.
- A compilação integral e a publicação self-contained foram concluídas em 2/11/2026,
  com SDK .NET 8.0.427, sem avisos nem erros. Passaram 61 testes do CoreChecks e a
  verificação estrutural de 802 executáveis/DLLs da publicação.
- O instalador inclui .NET, LibVLC e o instalador offline x64 oficial do WebView2.
  O próprio RPM Viewer não possui assinatura digital de editor.
- Não houve execução da interface WPF, diálogo de impressão ou LibreOffice no Windows.
  Ainda é necessário testar digitação, busca, diálogos de confirmação, arrastar/soltar,
  atalhos, abertura pelo Explorador e salvar/recarregar documentos Office no Windows.

No Windows com SDK .NET 8, execute:

```powershell
dotnet run --project tests-editor/EditorChecks.csproj -c Release
dotnet run --project tests/CoreChecks.csproj -c Release
dotnet build src/RPMViewer/RPMViewer.csproj -c Release
```

Para gerar uma pasta portátil que utilize o WebView2 instalado no Windows, abra
**Compilar-Editor-Portatil.cmd**. O SDK é necessário somente para compilar.
Para incluir um WebView2 Fixed Version oficial no pacote, use build-portable.ps1
conforme a documentação anterior. Mantenha todas as DLLs e pastas do resultado.

Referências da estratégia: https://help.libreoffice.org/latest/pt/text/shared/guide/start_parameters.html
e https://www.onlyoffice.com/docs . Nenhum componente novo de terceiros foi incorporado.
