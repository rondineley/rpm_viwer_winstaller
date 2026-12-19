# Validação 0.10.20

## Compilação e testes

Compilação Release self-contained Windows x64 concluída sem erros. 9559 verificações do núcleo passaram. Novos cenários exercitam a mesma máquina de estado usada no hook nativo: arrastar no vídeo e soltar sobre janela do X (cancelar sem consumir evento), clique seguinte sem captura residual, recuperação de MouseUp perdido, soltura normal dentro do vídeo, desativação e novo clique após gesto incompleto.

## Revisão da interface e encerramento

Cabeçalho flutuante e estilo dos botões usam brush com alpha 1/255, evitando área nativa completamente transparente sem desenhar faixa opaca. A janela principal encerra a aplicação por OnMainWindowClose; não há Process.Kill/Environment.Exit. Pedidos repetidos de fechamento são ignorados durante confirmação de alterações. Cancelar salvamento continua impedindo fechar.

## Pacote e limitações

Executável e DLL extraídos do instalador comparados ao publish. O pacote atualiza uma base completa 0.10.0 a 0.10.19. Sem execução gráfica, instalação ou teste físico do clique no Windows neste ambiente Linux. Testes de roteamento não verificam hit-test/composição reais nem possíveis bloqueios do driver de vídeo.

Checklist Windows: clicar no centro e em todos os cantos do X; entrar diretamente pela área vazia do botão; arrastar vídeo e soltar sobre X/minimizar/maximizar; Alt+Tab/F11; minimizar/restaurar; fechar Início/foto/vídeo/áudio; confirmar Cancelar/Descartar/Salvar em documento alterado; conferir encerramento do processo e independência de outra instância.
