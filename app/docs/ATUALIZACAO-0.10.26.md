# Atualização 0.10.26 — fundo de vidro no Windows 11

## Correções

- Windows 11 build 22621 ou superior passa a priorizar DWMWA_SYSTEMBACKDROP_TYPE com DWMSBT_TRANSIENTWINDOW (Desktop Acrylic). O método anterior de compatibilidade Accent fica como alternativa. Antes, um retorno de sucesso desse método podia impedir a tentativa do mecanismo próprio do Windows 11, sem comprovar efeito visível.
- Confere o valor do material via DwmGetWindowAttribute após a solicitação. Isso confirma o atributo, não os pixels: o compositor ainda pode aplicar alternativa sólida por política do sistema.
- Evita escurecimento duplo no modo DWM: a camada escura do aplicativo passa a usar 35% da intensidade configurada, já que o acrílico aplica a própria tintura. A intensidade e o mecanismo do Windows 10 são preservados. A preferência armazenada não é alterada.
- Reaplica a composição após WM_DWMCOMPOSITIONCHANGED, WM_THEMECHANGED e WM_SETTINGCHANGE. Solicitações são agrupadas fora do callback nativo; observadores removidos ao fechar. Painel flutuante também recebe atualização.
- Diagnóstico agora é específico da janela principal, sem ser substituído pelo resultado do painel de controles. Menu ⋯ oferece Reaplicar efeito do fundo e Informações sobre o fundo.
- Respeita alto contraste e Efeitos de transparência desativados no Windows; não muda configurações do sistema automaticamente. Mensagem orienta onde ativar a opção.

## Uso

1. Feche o RPM Viewer e execute este atualizador.
2. No Windows 11, confira Configurações → Personalização → Cores → Efeitos de transparência: ativado.
3. No aplicativo, confira ⋯ → Fundo transparente com desfoque. Se necessário, use Reaplicar efeito do fundo.
4. Se continuar sólido, Informações sobre o fundo mostra a versão do Windows, mecanismo solicitado e eventual bloqueio.

Referências oficiais:
- https://learn.microsoft.com/en-us/windows/win32/api/dwmapi/ne-dwmapi-dwm_systembackdrop_type
- https://learn.microsoft.com/en-us/windows/win32/api/dwmapi/ne-dwmapi-dwmwindowattribute

Não foi possível reproduzir a migração para Windows 11 nem verificar o resultado visual neste ambiente Linux. A correção trata compatibilidade e tintura identificadas no código; não garante translucidez sob economia de energia, sessão remota ou políticas do compositor. Não utiliza Mica como substituto de transparência.

Exige instalação completa 0.10.0 a 0.10.25. Preserva arquivos e preferências; sem dependência nova ou alterações no sistema.
