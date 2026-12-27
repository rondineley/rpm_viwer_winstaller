# Testes — 0.10.29

## Verificações realizadas

- Teste novo, antes da correção: detectou App.xaml [type:ToolTip], a mesma chave exibida na mensagem do usuário. Trata-se de inspeção estrutural, não execução WPF.
- Após correção: 10.122 verificações passaram.
- XAML reais copiados para a saída de testes: App.xaml, MainWindow.xaml, OfficeDark.xaml, VideoViewer.xaml; nenhum recurso duplicado nos dicionários examinados. Amostras distinguem estilo nomeado e implícito.
- Recuperação: marcador legado não desativa efeitos da versão atual; marcador próprio removido sem apagar marcador de outra janela.
- Compilação Release autossuficiente Windows x64.
- Extração do atualizador e comparação de executável, DLL e manifests com a publicação.

## Pendente no Windows

Não foi executado WPF, instalação, áudio/loop ou efeito de transparência neste ambiente Linux. A inspeção de chaves não substitui a abertura real.

Conferir: atualizar a versão que falhou, abrir pelo atalho/Explorer, ausência do erro ToolTip, dicas verdes, fundo de vidro sem modo de recuperação herdado, minimizar/restaurar, controles e arquivos compatíveis, última configuração de volume e repetição. Se o Windows desativar transparência/alto contraste, o fundo sólido permanece comportamento previsto.
