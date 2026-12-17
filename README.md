# RPM Viewer

**Imagens, vídeos e documentos em uma só janela no Windows.**

O RPM Viewer é um visualizador local para Windows 10 e 11 (64 bits). A interface tem tema escuro AMOLED e controles compactos, com mais espaço para o arquivo que você está vendo.

[**Versões e downloads**](https://github.com/rondineley/rpm_viwer_winstaller/releases) · [**Código-fonte e documentação atual**](app/)

**[Baixar RPM Viewer 0.10.9 para Windows x64](https://github.com/rondineley/rpm_viwer_winstaller/releases/download/v0.10.9/RPMViewer-0.10.9-Setup-x64.exe)** · [Notas da versão e código-fonte](https://github.com/rondineley/rpm_viwer_winstaller/releases/tag/v0.10.9)

## Atualização 0.10.19 — sem espaço superior na mídia

[**Baixar atualizador 0.10.19 x64**](https://github.com/rondineley/rpm_viwer_winstaller/raw/refs/heads/main/updates/v0.10.19/RPMViewer-0.10.19-Atualizar-x64.exe) · [Código atual](app/) · [Histórico](CHANGELOG.md) · [Notas](app/docs/ATUALIZACAO-0.10.19.md) · [Testes](app/docs/TESTES-0.10.19.md)

Removida a faixa reservada acima de fotos e vídeos. O ajuste inicial alinha o conteúdo ao topo sem esticar nem recortar; os controles do cabeçalho flutuam sobre a mídia em uma janela transparente pertencente à principal. Mantém minimizar, maximizar/restaurar e fechar acessíveis, inclusive em F11, e o fundo lateral desfocado quando habilitado/suportado.

Exige instalação completa 0.10.0 a 0.10.18. Para instalar do zero, use o Setup 0.10.9 abaixo e depois este atualizador. Feche o programa antes de atualizar.

Compilação Release, 9552 verificações do núcleo e 24 verificações do script de imagens passaram. A aparência, o foco/ordem das janelas e a instalação precisam de validação no Windows. Prévia gerada por IA é apenas ilustrativa, não captura do programa. Pacote em `updates/v0.10.19/`, sem nova GitHub Release. [Versões anteriores](updates/). Publicação conforme [AGENTS.md](AGENTS.md).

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
