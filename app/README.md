# RPM Viewer 0.10.14 — editores básicos offline próprios

Atualização 0.10.14: visual de mídia inspirado nas referências do Telegram Desktop: fotos com ações nos cantos; vídeos com painel compacto em duas linhas. Cabeçalho transparente e discreto. Veja docs/ATUALIZACAO-0.10.14.md. Validação visual no Windows pendente.

Interface de mídia: fundo de vidro escurecido, cabeçalho transparente de 24 unidades, navegação lateral e botão Centralizar. Rodapé das imagens sem cápsula; controles de vídeo em painel de até 440 × 64 unidades.

Visual de mídia: fundo de vidro escurecido, sem moldura decorativa, controles em cápsula abaixo da mídia e botão Centralizar sempre visível para imagens/vídeos. Ctrl+0 restaura o ajuste inicial, sem reiniciar a reprodução. Intensidade da camada escura salva no menu ⋯.

Mecanismo de reprodução: zoom de vídeos por janela filha com recorte apenas no Windows, orientação de celular e posicionamento após layout. Fundo solicitado com pouca opacidade e desfoque, com alternativas nativas e informações no menu ⋯. O efeito depende do compositor e das configurações de transparência do Windows; consulte docs/ATUALIZACAO-0.10.9.md.

Zoom dos vídeos como nas imagens. Roda amplia no ponto do cursor, botão esquerdo arrasta o quadro, Ctrl+0 ajusta à janela. O mesmo cálculo de zoom é compartilhado entre os dois visualizadores.

Atualização de reprodução: Roda (com ou sem Ctrl) amplia/reduz vídeos de 1% a 3000%; o percentual representa escala do conteúdo como nas imagens, e o ajuste pode ser menor que 100%. Ctrl + 0 restaura o enquadramento. Volume com passos de 0,1 ponto percentual e atenuação real para frações; roda sobre o volume ou setas ↑/↓ ajustam 0,1, Shift ajusta 1 ponto. O volume é salvo e o nível anterior é migrado.

Revisão visual: interface Office em preto/escuro, controles com contraste explícito, slides ajustados à janela por padrão, fonte convertida pela escala física da apresentação e imagens com dimensão/recorte originais. Mantém as cores do documento, sem inverter os slides. Leia `docs/ATUALIZACAO-0.10.9.md`.

Windows x64, C#/.NET 8 e WPF. Imagens, vídeos, áudio, PDFs, texto/código e edição básica de DOCX, XLSX e PPTX em uma janela. Interface Office própria inspirada em Docs, Sheets e Slides, sem integração com serviços Google.

**Não instala nem depende de LibreOffice ou Microsoft Office. Os documentos ficam no computador.** O instalador inclui .NET e LibVLC. Inclui também o instalador offline do WebView2 para configuração automática quando ausente. Instalação e uso básico não precisam de internet; os editores Office nativos não usam WebView2 nem rede.

Se já instalou a versão 0.10.0, feche o aplicativo e execute `RPMViewer-0.10.14-Atualizar-x64.exe`. Ele confirma a instalação base antes de copiar a aplicação, exige a base completa e não inclui nem baixa dependências. Para instalação nova, compile o instalador completo conforme build.ps1. O pacote pequeno exige uma base completa já instalada (0.10.0 a 0.10.10). Não exige SDK, Node, Python, terminal ou cadastro para usar.

## O que esta edição faz

- DOCX: edita o texto dos parágrafos, aplica fonte/tamanho/negrito/itálico/sublinhado ao parágrafo, acrescenta parágrafo ao fim da seção e mostra tabelas e imagens diretas com layout aproximado. Cabeçalhos e rodapés podem ser selecionados como seções.
- XLSX: edita células de abas visíveis, aceita valores e texto de fórmulas, permite selecionar/copiar células, pesquisar e editar pela barra de fórmula. **Não calcula fórmulas.** Após edição, invalida caches e solicita recálculo ao aplicativo compatível que abrir a cópia.
- PPTX: mostra os textos e imagens diretas dos slides na ordem da apresentação e permite editar/formatações básicas dos textos existentes. Não adiciona slides/formas nem altera geometria, temas ou animações.
- Salvar / Ctrl+S cria uma cópia editada no mesmo formato. O original e arquivos de destino existentes não são sobrescritos. Partes não editadas são mantidas no pacote.
- Imprimir texto da seção/aba gera páginas de texto com layout aproximado; não é impressão fiel de páginas/slides e não inclui imagens nessa saída. Microsoft Print to PDF pode gerar um PDF dessa impressão textual.

## Limitações importantes

Esta é uma **primeira edição experimental**, não uma substituição completa de Google Docs, Excel, Word ou PowerPoint. Não há colaboração online. Layout, paginação e estilos herdados não têm fidelidade garantida. Alterar o texto de um parágrafo com formatação mista pode concentrar a formatação no primeiro trecho.

A grade XLSX não reproduz formatação, gráficos, mesclagens ou objetos com fidelidade. A edição mostra até 2.000 linhas e 100 colunas por aba, mantendo as demais células no pacote. Proteção, assinatura, macros ou fórmulas compartilhadas/matriciais bloqueiam a edição quando detectadas. Campos e alterações controladas bloqueiam os respectivos parágrafos.

DOC, PPT, OpenDocument (ODT/ODS/ODP), RTF, modelos e formatos com macros ainda não têm edição no novo mecanismo. XLS possui somente leitura alternativa; CSV pode ser editado como texto, com opções de codificação do editor. DOCX/XLSX/PPTX usam o esquema Open XML transicional; arquivos criptografados ou variantes incompatíveis podem ser recusados. Não há mais conversão pelo LibreOffice.

A instalação e a interface WPF **ainda não foram validadas em Windows real nesta sessão**. Os testes realizados e pendências estão em `docs/TESTES.md`. Código e comportamento de versões anteriores permanecem como histórico, sem fazer parte do mecanismo atual.

## Compilar

Consulte `docs/COMPILACAO.md`. Formatos e limites em `docs/FORMATOS.md`, arquitetura em `docs/OFFICE-OFFLINE.md`, avisos em `docs/TERCEIROS.md` e `licenses/`.
