# Validação 0.10.17

## Compilação

Release Windows x64 self-contained concluída sem erros. Sem novas dependências; utiliza o mesmo LibVLC 3.0.21.

## Investigação e testes

9165 verificações passaram. A série de ganho 0–200% em passos de 0,1% agora inclui explicitamente EQZ_IN_FACTOR=0.25 do filtro equalizer.c do VLC 3.0.21. A tolerância numérica considera a precisão float32 do pré-amplificador (erro de até 0,00002 ponto em níveis altos). A regressão demonstra que o pré-amplificador anterior de +6,02 dB, com a atenuação 0.25, produzia cerca de 50% no estágio do filtro, apesar da indicação de 200%.

Também validados ganho unitário compensado, silêncio, limites, entradas inválidas, persistência e demais verificações existentes. Níveis inteiros até 100% usam UnsetEqualizer; frações/boost usam pré-amplificação compensada em passagem única. A API do VLC aplica equalizer-preamp diretamente, sem essa compensação automática, conforme lib/media_player.c da mesma versão.

## Pacote e pendências

Executável e DLL extraídos do atualizador comparados ao publish. Não houve audição, instalação ou execução gráfica no Windows; o modelo do filtro não testa saída física, mixer do Windows, dispositivo ou qualidade sonora. Conferir MP4/MP3/FLAC, 0/0,1/25/100/100,1/150/200%, silenciar/reativar, troca de arquivo, reabertura e percentual ao lado do controle. Após instalar, começar em 100%, pois o ganho corrigido pode ser significativamente maior que antes.
