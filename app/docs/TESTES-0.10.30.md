# Testes — 0.10.30

## Verificações

- Compilação Release autossuficiente Windows x64.
- 10.126 verificações passaram, incluindo novo padrão de intensidade, ordem das opções, inicialização com preferência nova e persistência da escolha 98%.
- Verificação de chaves nos XAML reais continua passando, sem duplicação de ToolTip.
- Revisão: cálculo de opacidade aplicado apenas a WindowFrame; fontes de imagem/vídeo e controles não recebem redução de Opacity; escolha salva sem regravar arquivos originais.
- Extração do atualizador e comparação de executável, DLL e manifests com a publicação.

## Pendente no Windows

Nenhuma execução WPF/DWM ou instalação neste ambiente Linux. Percentuais matemáticos não comprovam transparência percebida do material nativo.

Conferir 90% e 98% sobre janelas com detalhes claros/escuros, Windows 10 e 11, mídia pausada/reproduzindo/ampliada, maximizar/restaurar, preferência após fechar/reabrir e duas instâncias. Confirmar desfoque, contraste do texto e opacidade original da mídia. Transparência desativada/alto contraste deve manter fundo sólido.
