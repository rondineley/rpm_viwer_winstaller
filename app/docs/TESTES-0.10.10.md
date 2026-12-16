# Validação 0.10.10

- Compilação Release para Windows x64, self-contained .NET 8: concluída sem erros.
- 1629 verificações automatizadas passaram, incluindo convergência do zoom, ausência de overshoot, preservação do ponto sob o cursor durante a transição e resposta independente da frequência de quadros.
- A suavização é cancelada ao arrastar, centralizar, escolher 100%, preencher a janela ou desmontar o visualizador.
- Alteração de buffer aplicada somente a arquivos locais (50 ms); transmissões mantêm 1200 ms. Legendas SRT podem ser carregadas manualmente; descoberta automática em pasta foi desativada.

Não foi possível executar a interface ou instalar no Windows neste ambiente Linux. A suavidade visual, hardware de vídeo e tempo real até o primeiro quadro ainda precisam de validação no computador Windows. Não foi medido ganho de velocidade.
