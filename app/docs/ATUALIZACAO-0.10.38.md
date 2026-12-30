# Atualização 0.10.38 — janela sempre maximizada

Data: 30/12/2026.

- Nova preferência **Manter janela sempre maximizada**, ativada por padrão quando ainda não existe configuração salva.
- Programa inicia maximizado e mantém esse estado ao abrir/fechar arquivos e ao retornar de minimização. A área útil do monitor continua sendo usada, preservando a barra de tarefas.
- Botão de maximizar/restaurar fica oculto nos dois cabeçalhos enquanto a opção estiver ativa. Minimizar e fechar continuam disponíveis. Arraste, duplo clique do título e redimensionamento pelas bordas não restauram a janela nesse modo.
- Em **⋯ → Manter janela sempre maximizada**, desmarcar restaura imediatamente o tamanho normal, permite movimentar/redimensionar e mostra novamente o botão de maximizar/restaurar. A escolha é persistida entre aberturas.
- Remove a maximização automática antiga que ocorria ao abrir um arquivo mesmo quando o usuário desejava uma janela normal. F11 continua disponível; sair desse modo respeita a opção de maximização.
- Preserva o fundo, os visualizadores e as demais preferências, incluindo volume e histórico. Não modifica arquivos pessoais.

## Instalação

Feche o RPM Viewer e execute o atualizador x64 sobre base completa 0.10.0 a 0.10.37. Não é instalador completo. Para voltar ao tamanho normal, desmarque a opção no menu ⋯.

## Validação

Compilação Release e 10195 verificações automatizadas passaram em Linux. Testes de persistência incluem padrão ativado, desativação salva com preservação de volume e reativação persistida. Pacote extraído e comparado à publicação.

Não foram executados testes gráficos ou instalação no Windows. Conferir restauração após minimizar, área útil, atalhos do Windows, foco, múltiplos monitores/DPI, F11 e o cancelamento do fechamento com alterações não salvas.
