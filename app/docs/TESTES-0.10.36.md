# Testes — 0.10.36

## Executados em Linux

- CoreChecks: 10185 verificações passaram. Incluem alfa limitado, tintura ABGR única de 60%, migração de perfil 0.10.35 de 85% para 60%, volume amplificado 125 preservado, efeito desativado e intensidade personalizada 65 preservados após salvar/reabrir.
- Regressões de miniaturas após 5 segundos, sequência mista, geometria, volume e dicionários XAML reais.
- Publicação Release self-contained win-x64 com .NET SDK 8.0.427.
- Atualizador NSIS extraído; seis arquivos principais comparados byte a byte com a publicação final. Fonte continua incorporada e licenças incluídas.

## Necessitam Windows — não executados

1. Instalar sobre 0.10.35 e abrir foto/vídeo sobre outra janela colorida. Confirmar transparência real sem desfoque, intensidade ajustável e mídia opaca.
2. Conferir tintura em maximização, F11, minimizar/restaurar, monitor/DPI diferente, alteração de tema e ativação. Não considerar retorno da API como teste visual.
3. Alternar para PDF, Office e início; confirmar superfície opaca, visualizadores nativos e retorno à mídia. Conferir zoom/arraste, fechamento e controles.
4. Testar alto contraste, compositor indisponível/RDP e informações do fundo em caso de falha.

Estado 2 da API de compatibilidade Accent não é garantia universal de suporte. Este pacote não foi executado nem teve aparência/instalação validadas no Windows.
