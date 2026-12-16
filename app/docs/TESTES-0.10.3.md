# Validação 0.10.3

- Publish Release Windows x64 com SDK .NET 8.0.427: sucesso, sem avisos ou erros.
- 1269 verificações de núcleo: passaram. Incluem volume e persistência anteriores, zoom reversível, limites de 100–400%, leitura com sinal de WM_MOUSEWHEEL, deltas parciais, monitores com coordenadas negativas e 150 combinações de dimensões/recortes.
- Estrutura PE de 805 executáveis e DLLs do publish: válida.
- Atualizador: mesmas dependências da instalação 0.10.1, runtime .NET/WPF 8.0.33; aceita bases completas 0.10.0–0.10.3. Binários do instalador comparados ao publish.

## Limites da validação

Não foi executada a interface Windows, o hook de mouse em sessão Windows, reprodução real ou instalação em máquina limpa. Os testes automatizados validam o cálculo e os dados de entrada, mas não substituem a verificação de Ctrl+roda sobre a janela nativa do vídeo.

## Conferência no Windows

1. Fechar todas as janelas antigas e executar o atualizador. Abrir um MP4/MKV local.
2. Deixar o cursor sobre a imagem e usar Ctrl+roda nos dois sentidos. Conferir indicador e recorte real do quadro. Repetir após pausar e retomar.
3. Clicar no percentual ou pressionar Ctrl+0: voltar ao quadro inteiro. Repetir após usar o slider de volume.
4. Testar janela normal, maximizada, segundo monitor e DPI de 125/150%.
5. Verificar que roda sem Ctrl, roda fora do vídeo e outra janela em primeiro plano não mudam o zoom.
6. Trocar/fechar arquivos e fechar o aplicativo: nenhum processo de entrada deve permanecer.
