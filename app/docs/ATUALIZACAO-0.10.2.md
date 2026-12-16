# RPM Viewer 0.10.2

- Ctrl + roda sobre a imagem do vídeo: zoom centralizado entre 100% e 400%.
- Ctrl + 0 ou menu ⋯ → Ajustar vídeo à janela: restaura o enquadramento. Cada arquivo começa ajustado à janela; redimensionar preserva o fator de zoom. O zoom corta intencionalmente as bordas quando ampliado.
- Volume: faixa 0–100%, passos de 0,1 ponto por roda sobre o controle ou ↑/↓ fora de campos; Shift usa passos de 1 ponto. O controle mostra o valor ao passar o mouse e ao arrastar.
- Frações de volume usam pré-amplificação negativa do LibVLC com bandas neutras, em vez de arredondar para silêncio. Volume 0 é silêncio. A seleção de silenciar permanece independente. A precisão efetiva depende também da saída de áudio e do sistema.
- Preferências anteriores são preservadas; o volume anterior é convertido para o ganho equivalente, sem aumentar automaticamente.
- Zoom não altera o arquivo nem o áudio. O recurso é para o reprodutor nativo; páginas de plataformas abertas no navegador incorporado usam os próprios controles. Algumas saídas de vídeo podem não suportar escala nativa.

## Pacote

Feche todas as janelas do RPM Viewer. Execute o atualizador sobre uma instalação completa 0.10.0, 0.10.1 ou 0.10.2. Ele não baixa dependências. Para instalação nova use o Setup completo.

## Validação

Resultados finais registrados em TESTES-0.10.2.md. Não foi executada interface gráfica Windows neste ambiente de compilação.
