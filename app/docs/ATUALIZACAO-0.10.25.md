# Atualização 0.10.25 — refinamento visual do painel

- Painel em uma única linha, com 48 px de altura, em vez de duas linhas com 64 px. Continua flutuando no canto inferior direito sem reservar espaço no vídeo.
- Botão circular de reprodução com cor de destaque; posição e duração junto à linha de progresso; volume, brilho, centralizar, opções e tela cheia alinhados no mesmo eixo.
- Fundo translúcido mais escuro e uniforme para melhorar legibilidade sobre cenas claras. Mantém a solicitação de desfoque nativo e alternativa escura quando indisponível.
- Removido contorno do painel. Raio de 16 px também aplicado à região nativa da janela, para que o fundo não apareça retangular atrás dos cantos arredondados. Região acompanha tamanho e DPI; região GDI entregue ao Windows somente em caso de sucesso.
- Percentuais de volume e brilho passam a ser exibidos nas dicas e durante o ajuste, liberando espaço na barra. Escalas 0–200%, ajuste fino e clique no sol para restaurar 100% preservados.
- Tipografia de tempo mais legível, pequenos controles alinhados e marcadores de slider de 8 px. Áudio usa painel de 520 px, vídeo até 600 px, conforme espaço disponível. Duração de transmissão sem tempo fixo mostra “AO VIVO”.
- Informações da mídia à esquerda mantidas; cálculo de espaço atualizado para a nova altura/largura.

Referência de recorte da janela: https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-setwindowrgn

Atualizador exige base completa 0.10.0 a 0.10.24. Feche o programa antes de instalar. Não modifica arquivos originais nem preferências. A aparência no Windows e o desfoque ainda precisam de teste gráfico; este ambiente Linux não executa WPF.
