# Testes — 0.10.37

## Executados neste ambiente Linux

- 10192 verificações CoreChecks passaram. Incluem hit-test das bordas/cantos, proteção dos controles superiores em DPI normal/ampliado, centro e pontos externos sem redimensionamento.
- XAML real exige AllowsTransparency=True e WindowStyle=None; verifica ausência de WindowChrome e mantém busca por chaves duplicadas. São verificações estruturais, não execução da janela.
- Regressões de alfa, preferências/volume, miniaturas após 5 segundos, sequência mista e zoom mantidas.
- Publicação Release self-contained win-x64 com .NET SDK 8.0.427 concluída.
- Atualizador NSIS extraído e seis arquivos principais comparados byte a byte com a publicação final; licenças presentes.

## Pendentes no Windows — não executados

1. Abrir imagens/vídeos sobre outra janela e conferir fundo transparente escuro, sem blur, ausência de branco/preto opaco e opacidade própria da mídia. Alterar intensidade, desativar/reativar e reabrir.
2. Conferir zoom, arraste, loop, seleção de miniaturas, controles e fonte. Alternar início, Office, PDF, texto e mídia; confirmar fundo sólido fora da mídia.
3. Testar leitores WebView2 nas novas janelas opacas: foco, atalhos, edição, diálogos, arrastar arquivo/link, navegação e fechar/Alt+F4. Conferir encerramento sem janela órfã e cancelamento de fechamento quando há alterações não salvas.
4. Redimensionar todas as bordas, maximizar/minimizar, F11, DPI 100/150/200%, múltiplos monitores com escalas diferentes; validar posição e tamanho de todas as camadas e botões da janela.
5. Validar alto contraste, recuperação, RDP e desempenho de composição; instalar sobre versão completa e preservar preferências/volume.

Não há captura real desta versão. Build, cálculos e análise de XAML não confirmam aparência ou funcionamento dos HWNDs em execução.
