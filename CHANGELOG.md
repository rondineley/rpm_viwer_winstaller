# Histórico de atualizações

As versões abaixo foram preparadas neste atendimento. A aparência e a instalação no Windows não foram verificadas neste ambiente Linux.

| Versão | Alterações | Validação registrada |
| --- | --- | --- |
| 0.10.38 | Janela sempre maximizada por padrão, botão restaurar oculto nesse modo e opção persistente para desativar; remove maximização forçada ao abrir arquivo no modo normal | Build e 10195 verificações; comportamento/instalação Windows pendentes |
| 0.10.37 | Transparência WPF por pixel desde a criação; remove fundo Accent/vidro nativo; separa leitores HWND e adapta redimensionamento | Build e 10192 verificações; visual, foco/DPI e instalação Windows pendentes |
| 0.10.36 | Remove caminho layered tardio do WPF e preenchimentos opacos; tintura única do compositor sem blur, padrão 60% e diagnóstico | 10185 verificações; build/pacote; transparência real e instalação Windows pendentes |
| 0.10.35 | Miniaturas recolhem após 5 s e retornam por hover; fundo carvão sem blur, fonte pixelada bold incorporada e controles mais grossos | Build e 10180 verificações; visual e instalação Windows pendentes |
| 0.10.34 | Faixa virtualizada de miniaturas, lista mista atualizada, leitura da ordem do Explorador com alternativa e fundo escurecido translúcido sem blur | Compilação e 10171 verificações; Shell, miniaturas/visual e instalação Windows pendentes |
| 0.10.33 | Inclui ImageViewer na política de vidro, separa desenho da foto da camada nativa e recorta margens do leitor alternativo | Compilação e 10152 verificações; visual Windows e redução adicional do desfoque pendentes |
| 0.10.32 | Retira modo Accent que ficou preto; HostBackdropBrush no Windows 11, tintura direta e controles em camadas transparentes | Compilação e 10135 verificações; compositor/visual e instalação Windows pendentes |
| 0.10.31 | Modo nítido sem desfoque forte do Acrylic, escolha salva de efeito e padrão extra de transparência 98% | Compilação e 10132 verificações; visual/instalação Windows pendentes |
| 0.10.30 | Reduz camada escura do fundo, padrão de transparência 90% e opções até 98% com preferência salva | Compilação e 10126 verificações; desfoque/visual e instalação Windows pendentes |
| 0.10.29 | Remove recurso ToolTip duplicado que bloqueava abertura, verifica XAML reais e isola recuperação por versão | Compilação e 10122 verificações; WPF/visual e instalação Windows pendentes |
| 0.10.28 | Interface verde #1ED760; nova mídia sem mudo no último nível audível; repetição local pelo input para evitar Stop/Play por ciclo | Compilação e 10114 verificações; visual/áudio/loop e instalação Windows pendentes |
| 0.10.27 | Controles sem faixa de fundo com contraste individual; restaura último volume entre aberturas e corrige gravação de preferências em vídeos de rede | Compilação e 10107 verificações; visual/áudio e instalação Windows pendentes |
| 0.10.26 | Prioriza Desktop Acrylic no Windows 11, reduz tintura duplicada, reaplica mudanças do compositor e separa diagnóstico por janela | Compilação e 10103 verificações; efeito visual/migração e instalação Windows pendentes |
| 0.10.25 | Painel em uma linha de 48 px, reprodução em destaque, tintura mais escura e recorte nativo arredondado | Compilação e 10096 verificações; aparência/desfoque e instalação Windows pendentes |
| 0.10.24 | Painel flutuante no canto direito sem faixa reservada, desfoque nativo com alternativa escura e informações de mídia à esquerda | Compilação e 10096 verificações; composição/visual e instalação Windows pendentes |
| 0.10.23 | Brilho de vídeo 0–200%, ícone restaura 100%, ajuste fino e preferência salva; filtro nativo preserva originais | Compilação e 10064 verificações; brilho visual e instalação Windows pendentes |
| 0.10.22 | Arraste por sequência de eventos sem consulta assíncrona de botão; zoom com escala logarítmica animada e posição derivada da âncora | Compilação e 10055 verificações; arraste/suavidade e instalação Windows pendentes |
| 0.10.21 | Botões de janela arredondados, clique preservado sem ativar cabeçalho flutuante e proteção contra hit-test de redimensionamento | Compilação e 9559 verificações de regressão; foco/clique e instalação Windows pendentes |
| 0.10.20 | Corrige hit-test dos botões, libera clique do cabeçalho após arraste e vincula encerramento à janela principal | Compilação e 9559 verificações; clique/instalação Windows pendentes |
| 0.10.19 | Remove faixa superior de mídia, alinha conteúdo ao topo e move cabeçalho para camada transparente pertencente à janela | Compilação, 9552 verificações do núcleo e 24 do script; visual/instalação Windows pendentes |
| 0.10.18 | Fecha possíveis frestas de um pixel entre host e plano nativo em zoom/DPI fracionário, sem recorte da fonte | Compilação e 9456 verificações; visual Windows pendente |
| 0.10.17 | Corrige atenuação interna do equalizador ignorada no ganho anterior; dispensa filtro em níveis inteiros até 100% e exibe percentual | Compilação e 9165 verificações com modelo corrigido; audição Windows pendente |
| 0.10.16 | Volume de vídeos/músicas 0–200%, amplificação real, níveis rápidos e preferência salva | Compilação e 9164 verificações automatizadas; áudio/instalação Windows pendentes |
| 0.10.15 | Host nativo limitado ao vídeo, zoom criticamente amortecido e botões de janela visíveis em F11 | Compilação Release e 8160 verificações automatizadas; visual e instalação Windows pendentes |
| 0.10.14 | Interface de mídia inspirada nas referências do Telegram Desktop; ações de imagens nos cantos e vídeo com painel compacto de duas linhas | Compilação Release e conferência dos arquivos do pacote; visual pendente |
| 0.10.13 | Removido fundo preto WPF; recorte nativo conferido contra a região real do Windows | Compilação e 7446 verificações automatizadas; visual pendente |
| 0.10.12 | Host WPF fixo; recorte/posicionamento nativo e âncora de zoom revisados | Compilação e 7446 verificações automatizadas; visual pendente |
| 0.10.11 | Zoom ligado aos quadros da interface; transição mais gradual e inversão da roda | Compilação e 1629 verificações automatizadas; visual pendente |
| 0.10.10 | Zoom progressivo; buffer local 50 ms e descoberta automática de legendas desativada | Compilação e 1629 verificações automatizadas; ganho de velocidade não medido |

Os testes automatizados incluem regressões e verificações de geometria; não demonstram ausência de falhas de apresentação do LibVLC/driver. Os relatos posteriores do usuário de zoom e fundo incorretos motivaram as correções seguintes.

Detalhes e limitações de cada versão: [documentação](app/docs/). Regra de publicação: [AGENTS.md](AGENTS.md).
