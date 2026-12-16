# Correções 0.7.1

## Falhas reproduzidas e corrigidas

O armazenamento da versão 0.7 foi executado com preferências de teste. Foram reproduzidos ArgumentNullException para Positions=null, ArgumentException para chaves repetidas com caixa diferente e NullReferenceException para Recent=null. A 0.7.1 normaliza esses dados, preserva posições válidas e trata JSON inválido. Os testes não demonstram que essas eram as causas no computador do usuário.

Falhas ao gravar preferências deixam de interromper a abertura de um arquivo. Arquivos temporários de gravação agora têm nome único para evitar colisões entre duas instâncias. Se Dados, junto ao programa, não for gravável, é usada uma pasta alternativa no perfil local; se necessário, em TEMP. Por isso, em pastas sem permissão a execução não é estritamente portátil. Os originais visualizados não são modificados.

## Inicialização e recuperação

A entrada principal captura erros desde InitializeComponent, antes da criação da janela, e usa uma mensagem nativa do Windows caso WPF falhe. A exibição da janela também fica protegida. Um registro local é escrito em %TEMP%\RPMViewer\Inicializacao.log (máximo aproximado de 256 KB, com uma cópia anterior). Não há envio pela rede.

Se a execução anterior terminou antes de mostrar a janela, a próxima tenta modo de recuperação: renderização por software, moldura padrão e sem efeito de vidro. O marcador é removido quando a janela aparece. Não recupera falhas do carregador .NET anteriores à entrada gerenciada nem bloqueios de execução pelo Windows.

Foi removido o uso da API não documentada SetWindowCompositionAttribute. O Windows 10 fica com fundo sólido; o Windows 11 build 22621+ continua usando DWM quando disponível. Falhas no efeito e no cálculo da área útil não devem impedir a abertura.

## Arquivos e visualizadores

- A preparação da abertura e a liberação do visualizador estão protegidas contra exceções.
- Fechar um arquivo no modo expandido restaura as barras da tela inicial.
- Cancelamento também é verificado antes de anexar o novo visualizador.
- LibVLC usa o caminho absoluto de suas DLLs incluídas, sem depender da pasta atual do processo.
- Eventos de vídeo são ignorados depois do descarte ou do encerramento da interface.
- Se o WebView2 incluído falhar ao inicializar, tenta o runtime já instalado, quando houver. O runtime incluído permanece no ZIP.
- Erros de navegação e encerramento do processo WebView2 passam a mostrar uma mensagem no conteúdo, em vez de deixar somente uma área vazia.

## Verificação

18 testes de lógica .NET, incluindo seis de armazenamento, passaram. A compilação C#/XAML e a publicação Windows x64 foram verificadas; o pacote ZIP também. O script GIF/WEBP e as regras de associação têm verificações próprias. Não houve execução WPF em Windows. Inicialização real, renderização, codecs, DPI e desempenho ainda precisam de validação nesse sistema. A ausência de logs do computador do usuário impede confirmar a causa exata da falha relatada.
