# Validação 0.10.12

Compilação Release Windows x64 concluída sem erros. 7446 verificações automatizadas passaram. Incluem plano nativo em coordenadas da área fixa, recorte limitado à janela, centro estável ao cruzar suas bordas, crescimento sem inversão, DPI 100/125/150/200%, vídeos verticais/horizontais, recorte após redimensionamento, plano fora da janela e mudança de âncora durante a animação.

A região nativa é transferida ao Windows apenas após sucesso de SetWindowRgn; falhas liberam o recurso GDI. Ao descartar, a região do host é restaurada. O host WPF não muda margem/tamanho a cada quadro de zoom.

Sem teste gráfico ou instalação no Windows. Os testes matemáticos não verificam apresentação real de quadros pelo LibVLC/driver, piscadas nem fluidez percebida. Checklist pendente no Windows: roda rápida nos dois sentidos; mover cursor enquanto amplia; arrastar e Ctrl+0; redimensionar e alternar tela cheia; MP4 vertical/horizontal; DPI 125/150%; trocar de arquivo durante a animação.
