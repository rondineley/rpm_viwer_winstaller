# Versão atual 0.10.0

Os editores Office básicos são implementação própria GPL-3.0-or-later em C#/WPF/XML/ZIP. Não há dependência nova de LibreOffice, Microsoft Office, Google Docs, servidor remoto ou componente pago. O pacote não inclui o MSI Office. O Open XML SDK (MIT) é usado somente nos testes de validação, via NuGet, e não é uma dependência de execução do aplicativo. Fonte/licença: https://github.com/dotnet/Open-XML-SDK . .NET, LibVLC, WebView2 e demais componentes mantêm suas licenças e avisos em licenses.

As seções abaixo descrevem o histórico de componentes; LibreOffice e o iniciador em partes não são usados nesta versão.

---

# Componentes, licenças e fontes

O código original de RPM Viewer é disponibilizado sob GPL-3.0-or-later. Não há dependência paga nem assinatura obrigatória. O instalador e o código não concedem direitos sobre documentos do usuário. Marcas Microsoft, VideoLAN e LibreOffice pertencem aos respectivos titulares e não significam endosso.

| Componente | Versão fixada | Licença/aviso |
|---|---|---|
| .NET / WPF | runtime 8.0.33 na publicação | MIT e avisos de terceiros; arquivos `dotnet-*` e `WPF-*` |
| Microsoft.Web.WebView2 SDK | 1.0.2903.40 | Termos Microsoft e NOTICE incluídos; não é MIT |
| WebView2 Evergreen Runtime x64 | instalador oficial obtido em 25/10/2026 | Termos Microsoft do runtime/instalador; componente proprietário gratuito redistribuível nos termos oficiais |
| LibVLCSharp / LibVLCSharp.WPF | 3.9.0 | LGPL-2.1-or-later; texto incluído |
| VideoLAN.LibVLC.Windows | 3.0.21 | Pacote LGPL-2.1-or-later (não foi selecionado o pacote `.GPL`) |
| ExcelDataReader | 3.7.0 | MIT; copyright e licença incluídos |
| Markdig | 0.37.0 | BSD-2-Clause; copyright e licença incluídos |
| System.Text.Encoding.CodePages | 8.0.0 | MIT/.NET, avisos aplicáveis incluídos |
| NSIS | ferramenta de construção 3.09 | zlib/libpng para stubs; licença incluída em `NSIS-LICENSE.txt` |
| LibreOffice | instalação opcional externa | MPL-2.0 e componentes com outras licenças; não incluído nesta distribuição |

As bibliotecas são usadas sem modificações e carregadas como DLLs separadas. É permitido substituir bibliotecas LGPL por versões compatíveis e realizar engenharia reversa necessária para depurar essas alterações, conforme a LGPL. Preserve as licenças ao redistribuir e disponibilize o código correspondente. Os arquivos de fonte de terceiros incluídos em `third-party-sources` acompanham o pacote de fontes; há mais detalhes/regras de dependências nas distribuições originais.

Fontes primárias e acesso ao código:

- LibVLC 3.0.21 e contrib/build scripts: https://downloads.videolan.org/pub/videolan/vlc/3.0.21/ e https://code.videolan.org/videolan/vlc/-/tree/3.0.21 . A árvore inclui scripts para obter contribs sob suas licenças próprias. Pacote NuGet/build: https://code.videolan.org/videolan/libvlc-nuget .
- LibVLCSharp 3.9.0: https://code.videolan.org/videolan/LibVLCSharp/-/tree/3.9.0 .
- ExcelDataReader 3.7.0: https://github.com/ExcelDataReader/ExcelDataReader/tree/v3.7.0 .
- Markdig 0.37.0: https://github.com/xoofx/markdig/tree/0.37.0 .
- .NET runtime 8.0.32: https://github.com/dotnet/runtime/tree/v8.0.32 ; WPF: https://github.com/dotnet/wpf/tree/v8.0.32 .
- Distribuição do WebView2 e instalador offline: https://learn.microsoft.com/en-us/microsoft-edge/webview2/concepts/distribution .
- LibreOffice e licenças: https://pt.libreoffice.org/sobre-nos/licencas/ .
- NSIS: https://nsis.sourceforge.io/License .

Esta lista registra as licenças dos pacotes e avisos recuperados dos fornecedores. Não constitui certificação de todos os codecs, patentes de mídia, componentes transitivos ou regras de redistribuição em todas as jurisdições. Antes de publicar um produto, revisar o conjunto final de plugins e as respectivas obrigações de fonte. Esta entrega de avaliação preserva DLLs originais, avisos e fontes fornecidas pelos projetos.

## Distribuição portátil 0.6

Inclui WebView2 Fixed Version x64 156.0.4314.42, obtido da API oficial Microsoft e extraído sem alterações. Os avisos e licenças do pacote permanecem na pasta WebView2Runtime. Os termos do SDK Microsoft também estão em licenses/WebView2-LICENSE.txt e NOTICE. Runtime fixo não se atualiza automaticamente; atualizações acompanham novas distribuições do aplicativo. A versão do SDK e a do runtime são independentes. Fonte da distribuição: https://developer.microsoft.com/microsoft-edge/api/webview2 .


## SkiaSharp 4.152.3 — adicionado na 0.9.3

Decodificação WebP: pacote SkiaSharp e ativo nativo Win32 x64, licença MIT. Avisos em licenses/SkiaSharp-MIT.txt e licenses/Skia-THIRD-PARTY-NOTICES.txt, incluindo os componentes do Skia. Projeto oficial: https://github.com/mono/SkiaSharp . O pacote de teste Linux.NoDependencies é usado apenas nos testes em Linux e não acompanha a publicação Windows.

## LibreOffice na preparação 0.9.4

Download opcional do MSI oficial 26.2.6 x64, não embutido nem modificado. MPL 2.0 e componentes sob outras licenças; os termos e avisos são apresentados pelo instalador oficial e acompanham sua instalação. Página de licenças: https://www.libreoffice.org/about-us/licenses/ . Fontes correspondentes: https://download.documentfoundation.org/libreoffice/src/26.2.6/ . O RPM Viewer não é afiliado ao LibreOffice nem ao Google. A verificação SHA-256 usa metadados oficiais HTTPS, fixados em OfficePackage.cs e na documentação da atualização.

## Extensão de miniaturas 0.9.5

Código original da DLL C++ sob a mesma GPL-3.0-or-later do aplicativo. Esta entrega foi compilada com MinGW-w64 11.0.1 e GCC 13.2, incluindo runtime estático. Avisos e a GCC Runtime Library Exception estão em licenses/GCC-Runtime-COPYRIGHT.txt e licenses/MinGW-w64-COPYRIGHT.txt. Dependências carregadas da DLL final: componentes do próprio Windows, sem runtime MinGW externo. O build Windows documentado usa MSVC/CRT estático e requer os termos Microsoft aplicáveis às ferramentas/redistribuição do runtime. APIs de Shell, WIC e PDF são componentes do Windows, não cópias distribuídas no programa.

## LibreOffice incluído na 0.9.7

MSI oficial 26.2.6 x64 redistribuído sem alterações; versão de produto 26.2.6.3. Agora acompanha o instalador completo, em vez de ser um download manual obrigatório. O pacote preserva seus avisos/licenças originais e o RPM fornece MPL 2.0 e o aviso com URLs de fonte em licenses. Nenhuma alteração do código LibreOffice foi feita. As opções de instalação são passadas ao MSI oficial; o componente permanece independente do RPM e não é removido automaticamente para preservar outros usos.


O iniciador nativo de distribuição em duas partes também usa o código original GPL-3.0-or-later e os avisos de runtime GCC/MinGW já incluídos. Não requer instalação de runtime de desenvolvimento no computador do usuário; suas importações são APIs do Windows (CNG, Shell/COM, controles e diálogos).
