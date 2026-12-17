# RPM Viewer 0.10.19 — sem espaço superior na mídia

O usuário esclareceu que a borda indicada era o espaço acima das imagens/vídeos. Removida a linha reservada de 24 unidades do cabeçalho durante mídia. O ajuste inicial de fotos e vídeos agora alinha o conteúdo pelo topo sem esticar nem recortar. O leitor alternativo de imagens/GIFs também recebe esse alinhamento. Zoom manual e preenchimento continuam disponíveis.

Para preservar os controles sobre o vídeo nativo, o cabeçalho existente é reutilizado em uma janela transparente pertencente à principal, sem item na barra de tarefas e sem Topmost global. Ela acompanha posição/tamanho, fica oculta junto da janela minimizada e volta na restauração; em documentos/Início o cabeçalho retorna ao layout anterior. Minimizar, maximizar/restaurar e fechar permanecem acessíveis sobre a mídia, inclusive em F11. Cliques nessa camada não são capturados pelo arraste do vídeo. Diálogos de arquivo usam explicitamente a janela principal como proprietária.

Mantém fundo lateral com desfoque, proporção, navegação, controle de volume corrigido e fontes originais. Conteúdo mais largo pode deixar espaço abaixo, pois a proporção é preservada. Centro/Ctrl+0 restaura o novo ajuste inicial pelo topo.

Feche o programa antes de atualizar uma base completa 0.10.0 a 0.10.18. Sem validação gráfica/instalação no Windows neste ambiente. Uma prévia gerada por IA pode ilustrar a alteração, mas não é captura real nem comprovação do aplicativo.
