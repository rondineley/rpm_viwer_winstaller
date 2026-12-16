# Validação 0.10.16

## Compilação

Release self-contained para Windows x64 concluída sem erros. Sem novas dependências.

## Testes automatizados

9164 verificações passaram. Ganho calculado de 0 a 200% em passos de 0,1%, zero silencioso, limites/entradas inválidas, ganho normal a 100%, ganho de amplitude 2× a 200% (+6,02 dB), persistência de 175,5% ao reabrir e migração das preferências antigas. Demais verificações de regressão existentes passaram.

## Pacote

Executável e DLL extraídos do atualizador comparados ao publish. Atualizador exige base completa 0.10.0 a 0.10.15 e mantém preferências.

## Limitações

Não houve audição, instalação ou execução gráfica no Windows. Os testes confirmam o mapeamento matemático enviado ao pré-amplificador, não o volume físico ou a qualidade sonora. Acima de 100%, áudio já alto pode distorcer. Conferir no Windows: MP4/MP3/FLAC, 0/0,1/50/100/100,1/150/200%, silenciar/reativar, roda/Shift+roda, setas, menu rápido, troca de arquivo e reabertura do aplicativo. Players de páginas incorporadas não usam esse controle.
