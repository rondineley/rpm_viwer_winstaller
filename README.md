# RPM Viewer

**Imagens, vídeos e documentos em uma só janela no Windows.**

O RPM Viewer é um visualizador local para Windows 10 e 11 (64 bits). A interface tem tema escuro AMOLED e controles compactos, com mais espaço para o arquivo que você está vendo.

[**Versões e downloads**](https://github.com/rondineley/rpm_viwer_winstaller/releases) · [**Código-fonte e documentação atual**](app/)

**[Baixar RPM Viewer 0.10.9 para Windows x64](https://github.com/rondineley/rpm_viwer_winstaller/releases/download/v0.10.9/RPMViewer-0.10.9-Setup-x64.exe)** · [Notas da versão e código-fonte](https://github.com/rondineley/rpm_viwer_winstaller/releases/tag/v0.10.9)

## Atualização 0.10.37 — fundo transparente escuro

[**Baixar atualizador 0.10.37 x64**](https://github.com/rondineley/rpm_viwer_winstaller/raw/refs/heads/main/updates/v0.10.37/RPMViewer-0.10.37-Atualizar-x64.exe) · [Notas](app/docs/ATUALIZACAO-0.10.37.md) · [Testes](app/docs/TESTES-0.10.37.md) · [Histórico](CHANGELOG.md)

Usa transparência por pixel do WPF, com camada escura sem desfoque, substituindo o mecanismo nativo das versões anteriores. Intensidade salva e opacidade própria da mídia mantidas. Leitores HWND têm superfície opaca separada; menu do fundo simplificado.

Feche o programa antes de atualizar. Requer base completa 0.10.0 a 0.10.36; para instalação nova, use o Setup completo acima e depois este pacote.

Build e 10192 verificações passaram. Transparência real, foco, DPI e instalação Windows pendentes. Pacote no repositório sem nova GitHub Release. [Versões anteriores](updates/).

## Prévias da interface

Estas imagens ilustram o layout do RPM Viewer. Não são capturas da versão 0.10.9, e a interface atual pode ter diferenças.

**Tela inicial** · Acesso aos formatos de arquivo e área para soltar arquivos.

![Prévia da tela inicial do RPM Viewer](docs/imagens/rpm-viewer-inicio.svg)

**Visualização de documento** · Documento de exemplo com os controles ao redor da área de leitura.

![Prévia da visualização de documentos no RPM Viewer](docs/imagens/rpm-viewer-documento.svg)

## O que você pode abrir

| Tipo de arquivo | O que o RPM Viewer oferece |
| --- | --- |
| Imagens e GIFs | Zoom e navegação entre arquivos |
| Vídeos | Reprodução com controles compactos |
| PDFs | Leitura no próprio aplicativo |
| Word, Excel e PowerPoint | Visualização de arquivos compatíveis; a aparência e os recursos podem variar conforme o formato |

## Instalação e atualização

Use o instalador **Setup x64**. Se já usa o RPM Viewer, feche o aplicativo antes de executar o instalador novamente.

Para abrir um arquivo, use **Ctrl + O**, arraste-o para a janela ou selecione o RPM Viewer em **Abrir com** no Explorador de Arquivos.

## Novidades da versão 0.10.9

Removido o contorno branco que a interface exibia ao redor de imagens, GIFs e vídeos. Os arquivos originais não são alterados.

## Encontrou um problema?

[Abra uma issue](https://github.com/rondineley/rpm_viwer_winstaller/issues/new) com a versão do RPM Viewer, a versão do Windows, a extensão do arquivo e os passos para reproduzir o problema. Não envie documentos pessoais ou confidenciais.

Desenvolvido por [Rondinele Mamede](https://github.com/rondineley).
