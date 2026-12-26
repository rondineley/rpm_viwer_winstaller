# Atualização 0.10.24 — controles sobre a mídia e informações no canto

- Painel de reprodução no canto inferior direito, sobre o vídeo. Removida a linha reservada pelo painel: o vídeo passa a usar toda a altura do visualizador.
- Painel em janela auxiliar pertencente à instância principal, acima da superfície nativa de vídeo, sem ficar acima de outros aplicativos. Solicita desfoque nativo do Windows com baixa opacidade; mantém alternativa escura quando a composição/transparência não está disponível ou é desativada.
- Volume, brilho com reset, reprodução, posição, centralizar, opções e tela cheia mantidos. Ligações dos percentuais reconstruídas ao mover o painel para a camada flutuante.
- Informações no canto inferior esquerdo para imagens e vídeos locais: nome do arquivo, posição na pasta, pasta, tamanho, data e resolução/duração quando o visualizador as disponibiliza. Não inventa autor/origem de redes sociais. Links diretos mostram o host e dados disponíveis.
- As informações não interceptam o mouse: o arraste/zoom continua passando à mídia. Os controles têm janela própria e não são capturados pelo gancho de arraste do vídeo.
- Em janela estreita, informações acima do painel para evitar sobreposição. Camadas acompanham movimento, redimensionamento, minimização e restauração; são ocultadas/descartadas ao sair do visualizador ou fechar a instância. Atalhos de janela/mídia encaminhados à janela principal, preservando o contexto dos sliders.
- Nas imagens, os controles existentes permanecem à direita e os dados duplicados do rodapé antigo são ocultados.

Desfoque depende do compositor do Windows, driver e preferências de transparência. A camada usa o mecanismo DesktopBackdrop já existente, com alternativa sólida. Não foi verificado visualmente neste ambiente Linux; não há promessa de aparência idêntica em todas as versões do Windows.

Atualizador exige base completa 0.10.0 a 0.10.23. Feche o programa antes de instalar. Nenhum arquivo original é alterado.
