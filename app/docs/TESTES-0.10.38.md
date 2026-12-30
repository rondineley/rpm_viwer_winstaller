# Testes — 0.10.38

## Executados em Linux

- 10195 verificações CoreChecks passaram. Novos casos: preferência ausente usa modo maximizado; desativação persiste entre instâncias sem alterar volume 137; reativação também fica salva.
- Regressões de geometria das bordas e proteção dos botões, área útil, preferências, zoom, miniaturas, sequência e recursos XAML reais mantidas.
- Publicação Release self-contained win-x64 com .NET SDK 8.0.427.
- Atualizador NSIS extraído e seis arquivos principais comparados byte a byte com a publicação final; licenças preservadas.

## Pendentes no Windows — não executados

1. Abrir por atalho e por associação, com/sem arquivo: confirmar modo maximizado inicial, taskbar visível, somente minimizar/fechar no cabeçalho e ausência de mudança ao navegar ou voltar ao início.
2. Minimizar e restaurar pelo ícone da barra de tarefas; testar duplo clique, arraste do título, bordas, Win+setas e menu de sistema. Confirmar permanência maximizada quando a opção estiver ativa.
3. Desmarcar a opção em ⋯: conferir janela normal imediata, retorno do botão, arraste e redimensionamento. Abrir/fechar arquivos sem maximização forçada; reabrir programa e confirmar preferência.
4. Reativar a opção, testar F11/Escape, múltiplas instâncias, DPI/monitores diferentes e modo de recuperação. Conferir alinhamento das camadas e controles.
5. Fechar normalmente e com documento alterado: conferir salvamento/cancelamento, ausência de janelas órfãs e instalação sobre base completa preservando dados.

Testes de persistência e compilação não comprovam comportamento de janelas em execução. Não há captura real desta versão.
