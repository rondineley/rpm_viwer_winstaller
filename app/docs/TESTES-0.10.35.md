# Testes — 0.10.35

## Executados em Linux

- CoreChecks: 10180 verificações passaram. Cobertura inclui recolhimento no limite de 5 segundos, retorno por interação, permanência durante hover e reinício do prazo após sair.
- Migração de preferências antigas para perfil 85% sem blur, persistência do marcador de migração e preservação do volume 61; intensidade posterior 65% permanece ao reabrir.
- Regressões de sequência mista, geometria, volume, preferências e recursos XAML reais, sem chaves duplicadas.
- Publicação Release self-contained win-x64 com SDK .NET 8.0.427, sem erros. Fonte incorporada conferida byte a byte em RPMViewer.g.resources.
- Fonte estática bold: estrutura, licença, embedding permitido e cobertura dos acentos portugueses conferidos.
- Atualizador NSIS gerado e extraído; seis arquivos principais conferidos byte a byte com a publicação. Licenças da fonte incluídas.

## Pendentes no Windows

- Confirmar recolhimento e retorno por mouse na borda inferior, sem oscilação; testar seleção, teclado, pasta atualizada, foco, maximização, F11 e múltiplos monitores/DPI.
- Conferir imagem e vídeo opacos sobre fundo carvão translúcido sem blur; alternar documentos e modos anteriores. Avaliar intensidade conforme preferência do usuário.
- Conferir legibilidade da fonte pixelada, acentos, menus e painéis estreitos; ícones e barras mais grossos sem corte.
- Instalar sobre base completa, conferir volume e preferências preservados, reprodução/zoom/arraste e fechamento.

Nenhuma etapa visual, nativa ou de instalação Windows foi executada neste ambiente.
