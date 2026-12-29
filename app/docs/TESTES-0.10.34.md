# Testes — 0.10.34

## Executados neste ambiente Linux

- 10171 verificações do CoreChecks passaram, incluindo lista mista imagem/vídeo em ordem natural, criação, renomeação, exclusão, posição sobrevivente após atualização automática, inversão, data, pasta vazia e sequência própria de áudio.
- Preferências: miniaturas/novo fundo/acompanhamento habilitados inicialmente; escolha da faixa, intensidade e ordenação por pasta persistem. Regressões anteriores de volume, geometria, arquivos e recursos mantidas.
- Layout: controles deslocados em janela estreita, posicionamento sem reserva em janela larga, ausência de reserva quando a faixa está oculta; alfa limitado para fundo e distinção entre raiz de vídeo e janelas de controle.
- Recursos XAML reais, incluindo FilmstripResources.xaml, sem chaves duplicadas. O dicionário novo foi compilado em BAML pelo build WPF; isso não instancia a interface em execução.
- Publicação Release self-contained win-x64 concluída com .NET SDK 8.0.427. Compilação final sem erros.
- ABI dos slots COM usados foi conferida com o cabeçalho oficial ShObjIdl_core.h: QueryActiveShellView 15, Items 8, GetSortColumns 28. Conferência de assinatura não executa o Shell.
- Atualizador NSIS gerado e extraído; seis arquivos principais comparados byte a byte com a publicação final.

## Pendentes — ambiente Windows necessário

1. Abrir a pasta no Explorador com imagens/vídeos misturados; testar nome/data/tamanho, crescente/decrescente, agrupamentos, duas janelas/abas da mesma pasta e abertura pelo diálogo. Confirmar a leitura da view correta e a descrição da alternativa.
2. Adicionar, remover e renomear arquivos durante a navegação. Confirmar sincronização da faixa, seleção, contador e setas. Testar arquivo aberto removido/renomeado, permissão negada, pasta movida e diretório grande.
3. Conferir miniaturas reais de JPG/PNG/WEBP/GIF e vídeos MP4/MKV/MOV/AVI/WEBM, timeout e corrompidos. Percorrer uma pasta grande para validar reciclagem, descarte, cache e limite de processos. Confirmar cancelamento e ausência de workers após fechar.
4. Fundo novo sobre outra aplicação: imagem/vídeo opacos, ajuste de alfa, retorno a documentos, alternância para vidro, alto contraste e recuperação. Confirmar ausência de bordas e alinhamento nas novas janelas nativas.
5. Zoom, arraste, repetição de vídeo, áudio/volume, legendas, F11, minimizar/restaurar, mudança de monitor e DPI 100%/150%. Conferir botões de janela e controles sempre clicáveis acima da mídia.
6. Clicar nas miniaturas, roda e teclado na faixa; janela estreita/larga; foco e navegação acessível. Testar PNG/GIF com transparência interna, que pode continuar sujeito às limitações do leitor.
7. Instalar em base 0.10.33 sem ferramentas de desenvolvimento, abrir nomes acentuados e desinstalar preservando dados.

Nenhuma dessas etapas Windows foi executada. Os testes não demonstram aparência, tempo de abertura, ordem real retornada por COM ou renderização real de miniaturas. Uma asserção antiga que exigia áudio na sequência visual foi atualizada para o novo comportamento solicitado, com teste da sequência própria de áudio.
