# Abrir arquivos no Explorador — 0.3.1

O instalador registra o RPM Viewer como candidato para imagens, vídeos, PDF, Word, Excel, PowerPoint, OpenDocument e texto. O comando passa o caminho completo entre aspas para o aplicativo, que abre o arquivo recebido na primeira carga da janela.

## Escolher como padrão

1. Instale a versão 0.3.1 ou mais recente.
2. Clique com o botão direito num arquivo e selecione **Abrir com → Escolher outro aplicativo → RPM Viewer**.
3. Marque **Sempre usar este aplicativo** (Windows 10) ou escolha **Sempre** (Windows 11).
4. Repita para cada extensão desejada. JPG e PNG, por exemplo, são escolhas separadas.

Alternativa: **Configurações → Aplicativos → Aplicativos padrão → RPM Viewer**, então escolha os formatos. O menu `⋯` do RPM também contém **Definir como aplicativo padrão…**, que abre essa tela.

Depois disso, ao abrir um arquivo no Explorador, o RPM Viewer recebe o arquivo diretamente, sem precisar usar o diálogo interno. Normalmente é um duplo clique; se seu Explorador já está configurado para abrir com um clique, essa configuração também se aplica.

A seleção final do aplicativo padrão é feita pelo usuário no Windows. O instalador não substitui programas padrão nem modifica UserChoice. Ele registra Capabilities, ProgIDs, OpenWithProgids, SupportedTypes e App Paths por usuário, e notifica o Shell. A desinstalação remove apenas os registros próprios do RPM, preservando as associações de outros programas.

Word e PowerPoint continuam precisando do LibreOffice local. A associação de uma extensão não remove requisitos nem limitações de renderização.

## Verificação

A compilação do aplicativo/instalador e as verificações estáticas dos registros passaram no Linux. Abertura real pelo Explorador, presença na lista Aplicativos padrão e limpeza na desinstalação **ainda precisam de teste no Windows**, incluindo caminhos com espaços, acentos e arquivos protegidos.

Referências Microsoft:

- https://learn.microsoft.com/en-us/windows/win32/shell/default-programs
- https://support.microsoft.com/pt-br/windows/apps/change-default-apps-in-windows
