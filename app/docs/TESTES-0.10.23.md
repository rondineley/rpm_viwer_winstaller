# Testes — 0.10.23

## Compilação e verificações

- Release autossuficiente Windows x64 compilado.
- 10.064 verificações do núcleo passaram. Novos casos: padrão 100%, faixa 0–200%, precisão decimal, recuperação de valor inválido, persistência, restauração em 100% e preservação de mudanças de outra janela.
- Revisão da integração: slider inicializado antes de registrar alterações; ajuste no início da reprodução e evento Vout; evento removido e timer encerrado ao descartar o visualizador; somente vídeo recebe filtro; reset sem esperar pelo timer.
- Plugin libvlc/win-x64/plugins/video_filter/libadjust_plugin.dll localizado na base distribuída.
- Extração do atualizador e comparação de executável, DLL e manifests com a publicação.

## Pendente no Windows

Este ambiente Linux não executou WPF, instalação ou reprodução gráfica. Os testes de preferências/limites não validam o brilho dos pixels.

Conferir em Windows: valores 0/50/100/150/200%; ícone restaura em um clique; ajuste pausado e em reprodução; persistência ao trocar arquivo/reabrir; vídeos em loop e reconexão de transmissão; zoom/arraste/volume sem interferência; ícone e controles em 640 px e DPI 100/125/150/200%; arquivo de áudio sem controle de brilho; comparação visual em 100% com original; diferentes codecs e GPUs.
