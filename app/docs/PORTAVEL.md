# Portatil 0.9.0

Extraia em uma pasta nova para substituir a versao com DLL incompleta. Windows 10 1809+ / 11 x64. PDF usa Windows.Data.Pdf; WebView2 corrigido permanece para leitores opcionais. Veja ALTERACOES-0.9.md e LEIA-ME-PORTATIL.txt.

## Historico

# Portátil 0.8.0

A interface atual usa AMOLED opaco. Veja ALTERACOES-0.8.md e LEIA-ME-PORTATIL.txt.

## Histórico de empacotamento

# Portátil — 0.7.1

Extraia todo o ZIP para uma pasta local gravável e abra RPMViewer.exe. Não há instalação nem exigência de ferramentas de desenvolvimento. .NET, LibVLC e o WebView2 Fixed Version estão incluídos. Preferências/cache/recentes ficam em Dados quando portable.flag está ao lado do EXE.

No Windows 10, o Fixed Version 120+ requer que seus arquivos sejam legíveis para AppContainer. A aplicação concede os dois SIDs de leitura/execução apenas a WebView2Runtime na primeira abertura, como orientado pela Microsoft. Use pasta local em disco NTFS. O runtime fixo não funciona por caminho de rede/UNC. No Windows 11 esse ajuste de permissões não é exigido pela documentação.

Word, PowerPoint e ODS dependem de LibreOffice. São aceitos: caminho configurado, LibreOffice/program/soffice.exe ou LibreOfficePortable/App/libreoffice/program/soffice.exe ao lado da aplicação. Não basta copiar só soffice.exe; é necessário o conjunto completo. LibreOffice não está incluído neste ZIP. Excel/CSV usam leitor próprio sem recálculo ou formatação completa.

A execução portátil não registra associações automaticamente. Para abrir pelo Explorador, selecione manualmente RPMViewer.exe em Abrir com e escolha Sempre para a extensão. Mover a pasta muda o caminho do executável e pode exigir repetir essa escolha.

## Compilar

1. Instale SDK .NET 8 x64 para desenvolvimento.
2. Baixe WebView2 Fixed Version x64 do site oficial Microsoft.
3. Extraia o CAB com expand.exe, preservando toda a árvore.
4. Execute `./build-portable.ps1 -RuntimeFolder 'C:\caminho\Microsoft.WebView2.FixedVersionRuntime.versao.x64'`.

O ZIP final contém uma pasta RPMViewer-Portable com EXE, DLLs, WebView2Runtime, licenças e portable.flag. A arquitetura é Windows x64.

A compilação e os testes de lógica/empacotamento foram executados no Linux. Execução, efeito de vidro fosco, permissões do runtime e uso sem componentes pré-instalados ainda precisam de validação em Windows real.

Referências primárias:

- https://learn.microsoft.com/en-us/microsoft-edge/webview2/concepts/distribution
- https://learn.microsoft.com/en-us/windows/win32/api/dwmapi/ne-dwmapi-dwm_systembackdrop_type

## Correções 0.7.1

Consulte CORRECOES-0.7.1.md. Esta versão usa fundo sólido no Windows 10. Se a pasta portátil não for gravável, os dados usam um diretório no perfil local (ou TEMP), em vez de impedir a inicialização. O registro de inicialização fica em TEMP.
