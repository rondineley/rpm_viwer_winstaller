# Atualização 0.10.29 — falha de inicialização do tema

## Correção

A versão 0.10.28 continha dois estilos implícitos para System.Windows.Controls.ToolTip no App.xaml. Ambos usam a mesma chave de recurso e o carregamento da aplicação falhava com “Item has already been added”. A compilação não detectava esse erro de carregamento do dicionário.

- Remove o estilo duplicado e mantém um único ToolTip com texto verde e fundo escuro.
- Verificação de regressão lê os XAML reais, procura chaves duplicadas por dicionário e inclui uma amostra com a duplicação ToolTip. Antes da correção, falhou em App.xaml [type:ToolTip]; após a correção, passou em App/MainWindow/OfficeDark/VideoViewer.
- Marcador de recuperação passa a incluir a versão da aplicação. Falha da versão anterior não força o novo pacote a desativar os efeitos de vidro na primeira abertura.
- Erros gerenciados de inicialização tratados limpam o marcador da tentativa; o log informa a versão real. Recuperação após falha abrupta continua disponível na mesma versão.
- Mantém as configurações do fundo transparente do Windows 11, os controles sem faixa, o verde e as correções de áudio/loop anteriores. Esta imagem de erro não permite concluir que o compositor de transparência falhou: a aplicação não chegava a criar a janela.

Feche o RPM Viewer e instale o atualizador. Preferências e arquivos originais não são apagados. Exige base completa 0.10.0 a 0.10.28.

Ainda é necessário validar a abertura e o efeito visual no Windows; os testes de XAML são estruturais e não executam o carregador WPF nem DWM.
