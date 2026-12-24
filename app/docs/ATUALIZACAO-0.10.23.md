# Atualização 0.10.23 — brilho do vídeo

- Controle de brilho ao lado do volume, de 0 a 200%, com percentual visível e padrão 100%.
- Clique no ícone de sol para restaurar imediatamente 100%. O padrão desativa o filtro de ajuste.
- Arraste o controle, use as setas/roda para passos de 0,1% ou Shift+roda para 1%.
- Preferência salva localmente e restaurada ao abrir outro vídeo. Instalações anteriores começam em 100%. Janelas independentes preservam mudanças recentes nas preferências.
- Ajuste aplicado aos quadros decodificados pelo filtro de brilho do LibVLC; não altera o monitor, o fundo transparente, o volume ou o arquivo original. Não se trata de exportação de vídeo.
- Reaplicação quando a saída de vídeo é criada/recriada e ao iniciar a reprodução. Atualizações do slider agrupadas a cada 40 ms para reduzir chamadas nativas durante o arraste.
- Controle oculto para arquivos somente de áudio. Mantém os demais controles compactos; painel com largura máxima de 560 px para acomodar os dois ajustes.

Mecanismo: SetAdjustInt(VideoAdjustOption.Enable) e SetAdjustFloat(VideoAdjustOption.Brightness), mapeando 0–200% para 0–2. O plugin libadjust já integra o pacote LibVLC distribuído pelo aplicativo. Sem novo componente externo ou alteração de licença.
Referência: https://docs.videolan.me/libvlcsharp/api/LibVLCSharp.Shared.MediaPlayer.html

Atualizador exige uma base completa 0.10.0 a 0.10.22. Feche o RPM Viewer antes de instalar. Preferências, originais e versões anteriores são preservados.

A execução gráfica no Windows ainda não foi testada neste ambiente. A resposta visual do filtro pode variar com codec, saída de vídeo e aceleração de hardware; valores acima de 100% podem perder detalhes nas áreas claras. O recurso controla brilho da reprodução, não brilho físico/HDR do monitor.
