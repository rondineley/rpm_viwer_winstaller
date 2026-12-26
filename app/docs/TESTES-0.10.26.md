# Testes — 0.10.26

## Verificações

- Compilação Release autossuficiente Windows x64.
- 10.103 verificações passaram, incluindo prioridade DWM no Windows 11; fallback quando DWM falha; Windows 10 sem atributo exclusivo; sistema antigo sem chamadas incompatíveis; rejeição dos dois mecanismos; tintura reduzida no acrílico e preservada no Windows 10.
- Revisão dos callbacks: mensagens nativas agrupadas via Dispatcher, removidas no fechamento, sem consumir mensagens do Windows; painel solicita reaplicação sem reutilizar resultado antigo do cache.
- Diagnóstico por HWND e leitura do atributo DWM. Leitura não tratada como prova do efeito visual.
- Extração do atualizador e comparação dos quatro binários/manifests com a publicação.

## Pendente no Windows

Nenhum teste visual, de migração Windows 10 → 11 ou de instalação foi realizado neste ambiente Linux. Os testes com delegados verificam ordem/fallback, não executam DWM.

Conferir Windows 11 22H2/23H2/24H2 ou posterior e Windows 10: abrir imagem/vídeo, maximizar/restaurar/F11; desktop e janela atrás com detalhes visíveis; transparência do Windows ligada/desligada durante execução; alto contraste; tema claro/escuro; suspensão/retorno; monitores/DPI diferentes; painel sobre vídeo; menu de reaplicação e diagnóstico sem mostrar estado de outra janela; fechar sem observadores/camadas residuais.
