# Formatos — versão 0.10.1

| Família | Mecanismo | Suporte e limites |
|---|---|---|
| DOCX | Editor WPF + Open XML próprio | Edição básica de parágrafos; tabelas/imagens diretas e cabeçalhos/rodapés com layout aproximado; salvar cópia no mesmo formato. Não é diagramação Word completa. |
| XLSX | Editor WPF + Open XML próprio | Células e abas visíveis; fórmulas armazenadas sem recálculo. Grade de edição até 2.000 linhas/100 colunas por aba; demais células preservadas. Formatação e gráficos não têm renderização fiel. |
| PPTX | Editor WPF + Open XML próprio | Textos existentes e imagens diretas; ordem de slides preservada. Temas, objetos complexos e animações não são renderizados integralmente. Sem criar slides/formas. |
| DOC/PPT, ODT/ODS/ODP, RTF, modelos Office e formatos com macros | Sem mecanismo de edição nesta versão | Abertura apresenta limitação; não pede LibreOffice nem promete conversão. |
| XLS | ExcelDataReader | Somente leitura alternativa, sem fidelidade ou recálculo Excel. |
| CSV | Editor de texto local | Edição textual com opções de codificação/quebra de linha. Não é uma planilha com fórmulas. |
| Texto/código/Markdown | Editor nativo local | Edição de texto, pesquisa, codificação e salvar como; não executa o código. |
| JPG/JPEG/PNG/BMP/TIFF/WebP | Decodificadores locais | Caminho nativo de imagem/Skia para WebP, zoom/rotação e limites de memória. GIF usa WebView2 para animação. |
| MP4/MKV/MOV/AVI/WEBM e áudio | LibVLC incluído | Depende de codec/conteúdo; DRM e serviços restritos não têm suporte universal. |
| PDF | WebView2 e leitor nativo alternativo | Recursos variam por leitor. Leitor nativo tem busca de texto disponível/PdfPig, senha, renderização e impressão; não adiciona OCR. |

Office protegido, assinado ou com macros detectadas abre somente leitura quando o formato permite leitura. Open XML transicional é priorizado; variantes estritas, criptografadas e arquivos inválidos podem ser recusados. Não há garantia de abrir qualquer arquivo Office. Os detalhes estão em OFFICE-OFFLINE.md.

Os arquivos Office não são enviados a servidores. O instalador offline do WebView2 está incluído; os editores Office nativos funcionam sem ele e sem rede.
