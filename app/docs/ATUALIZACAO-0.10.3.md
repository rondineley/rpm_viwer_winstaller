# Atualização 0.10.3 — zoom em vídeos

A versão 0.10.2 escutava somente PreviewMouseWheel na sobreposição WPF e usava Scale do LibVLC, que depende da saída de vídeo. A janela nativa pode consumir a roda antes desse evento.

Correção: encaminhamento nativo de Ctrl+roda em thread própria, restrito à área do vídeo na janela em primeiro plano; outras janelas e controles mantêm sua roda. O hook não registra dados nem executa o renderizador. É encerrado ao fechar ou trocar o arquivo.

O zoom usa recorte central em pixels decodificados com ajuste automático ao destino, mantendo o arquivo intacto. Vai de 100% a 400%. Há indicador clicável do percentual e opções Ampliar/Reduzir no menu ⋯. Ctrl+0 restaura o ajuste inclusive após usar o controle de volume.

Feche todas as janelas do RPM Viewer e instale a atualização sobre uma base completa 0.10.0–0.10.3. Não precisa instalar a atualização anterior primeiro. Preferências e documentos são preservados.

Validação: consulte TESTES-0.10.3.md. O ambiente de compilação não executa a interface Windows; a interação real do mouse e a saída de vídeo devem ser verificadas no Windows.
