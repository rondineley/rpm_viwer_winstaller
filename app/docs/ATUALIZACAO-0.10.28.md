# Atualização 0.10.28 — verde, áudio inicial e repetição local

- Controles, textos e recursos de interface próprios passam a verde #1ED760: janela principal, informações de mídia, player, menus, dicas, campos e ferramentas dos leitores/editores. Mantém controles sem faixa de fundo e sombras de contraste. Conteúdo formatado de documentos, páginas incorporadas e diálogos nativos do Windows preservam suas próprias cores; impressões não recebem a cor de interface.
- Cada nova mídia abre sem mudo. Preserva o volume positivo salvo; quando ele está zerado, recupera o último nível audível. Preferência LastAudibleVolumePercent é salva ao ajustar o volume. Em instalação sem histórico audível, usa 50%. Silenciar manualmente continua disponível no arquivo atual; pausar/retomar não remove esse silêncio.
- Em arquivos locais com repetição ativa, adiciona input-repeat=65535 ao próprio input do LibVLC. Evita Stop/Play e reconstrução do arquivo pelo aplicativo a cada ciclo, causa identificada da piscada. Após esgotar esse contador, mantém a alternativa de reinício; redes continuam pelo mecanismo anterior quando aplicável. Não promete reprodução perfeitamente contínua para todo codec.
- Alterar Repetir durante a reprodução reconfigura a mídia preservando posição e pausa, pois a opção input-repeat é lida na abertura. Essa alteração manual ou reprodução de fonte incompatível pode exigir reinicialização; a repetição local comum usa o mesmo input.
- Não altera arquivos originais, volume físico do Windows ou cores da fotografia/vídeo. Ajustes anteriores de brilho/zoom e informações à esquerda permanecem.

Mecanismo de repetição conferido no código do VLC 3.0.x:
https://github.com/videolan/vlc/blob/3.0.x/src/input/input.c (MainLoopTryRepeat)
https://github.com/videolan/vlc/blob/3.0.x/src/libvlc-module.c (faixa input-repeat 0–65535)

Atualizador exige base completa 0.10.0 a 0.10.27. Feche o RPM Viewer antes de instalar. Visual, áudio real e ausência de piscada precisam de validação no Windows; este ambiente Linux não executa WPF/LibVLC com interface gráfica.
