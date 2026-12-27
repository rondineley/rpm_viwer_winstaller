# Atualização 0.10.33 — imagens no mesmo fundo de mídia dos vídeos

## Causa encontrada

JPG, PNG, BMP, TIFF e WEBP são abertos por ImageViewer, não pelo navegador. A condição de 0.10.32 ativava o vidro apenas para BrowserViewer e VideoViewer. Portanto, ImageViewer ficava com fundo sólido preto. A captura enviada confirma o sintoma; a condição foi corrigida e ganhou regressão automatizada.

## Alterações implementadas

- ImageViewer e BrowserViewer em modo imagem agora usam a mesma política de fundo dos vídeos locais e links. Áudio, PDF, erros sem visualizador e documentos continuam sem a superfície de mídia.
- O desenho WPF da imagem fica em uma janela transparente pertencente ao RPM, acima da superfície nativa de fundo e abaixo das janelas de controles. Isso evita que a camada Composition cubra a foto. Não duplica ou altera o arquivo, nem reduz sua opacidade.
- Reutiliza o desenho, decodificação/cache, resolução progressiva, animação WEBP, zoom, rotação e arraste existentes. A roda nas margens continua atendida pelo visualizador; impressão mantém o bitmap original disponível.
- Para GIF e leitor alternativo, limita a região Win32 do navegador ao retângulo visível da foto, liberando as margens para o fundo. Coordenadas CSS convertidas para pixels reais da janela, com interseção ao viewport; atualizadas em zoom, rotação, arraste e tamanho. Roda nas margens encaminhada ao leitor sem duplicar a roda dentro da foto.
- Região GDI transferida ao Windows apenas em sucesso; excluída em falha e restaurada ao sair. Imagem inválida no leitor alternativo restaura a região para apresentar o erro. Transparência interna de GIF no navegador ainda pode depender da composição do WebView2; o recorte corrige as margens, não garante alpha por pixel no navegador.
- Preferências de volume, brilho, transparência e efeito preservadas. Menu: ⋯ → Efeito do fundo → Vidro suave · Windows 11; menor tintura extra em Transparência do fundo → Máxima · 98%.

## Pedido ainda incompleto

**Redução adicional da intensidade do desfoque não foi implementada nesta versão.** O HostBackdropBrush ainda fornece o desfoque nativo controlado pelo Windows. O percentual de transparência ajusta a tintura extra, não o raio de desfoque. Esta atualização não deve ser descrita como um controle de desfoque mais fraco.

## Validação e instalação

Compilação e testes de código passaram; aparência, foco, composição, DPI, interação e instalação Windows não foram executados neste Linux. A confirmação de que a imagem exibe o mesmo fundo dos vídeos ainda depende do Windows do usuário. Não há garantia visual baseada apenas em testes de política ou geometria.

Requer base completa 0.10.0 a 0.10.32. Feche o aplicativo antes de atualizar. Inclui projeções WinRT/Windows SDK usadas pelo mecanismo existente, sem exigir SDK no computador do usuário.
