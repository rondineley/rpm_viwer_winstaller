# Testes — 0.10.27

## Verificações

- Compilação Release autossuficiente Windows x64.
- 10.107 verificações do núcleo passaram. Novos cenários: reler volume/silêncio da outra janela, preservar volume local pendente, fechar/reabrir com último nível e não regravar valor antigo ao salvar outra preferência.
- Revisão da camada dos controles: AllowsTransparency ativado para o modo sem fundo; não solicita DWM/acrílico nem aplica tintura/recorte opaco; mantém eventos/atalhos; nenhuma faixa reservada na mídia.
- Revisão de persistência: grava ao concluir interação e ao descartar vídeo local ou de rede, mesmo antes de vencer o timer de salvamento; baseline de preferências atualizado somente nos campos de áudio relidos.
- Extração do atualizador e comparação de executável, DLL e manifests com a publicação.

## Pendente no Windows

Nenhum teste visual, de reprodução sonora ou instalação foi realizado neste ambiente Linux. Testes de preferências não comprovam volume físico, e revisão XAML não comprova contraste em todas as cenas.

Conferir cenas claras/escuras e fundos detalhados; ausência de faixa; click/seek nos controles; sobreposição ao vídeo e arraste fora deles; volume 0/0,1/50/100/200%; silenciar; trocar rapidamente vídeo local/rede; fechar antes de 750 ms e reabrir; duas instâncias; preferências sem permissão de gravação; DPI 100/125/150/200%; brilho/reset/zoom preservados.
