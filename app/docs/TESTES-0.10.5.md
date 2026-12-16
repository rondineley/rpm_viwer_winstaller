# Validação 0.10.5

- Publish Release Windows x64 .NET SDK 8.0.427: sucesso.
- 1344 verificações de núcleo: passaram, incluindo preferência de vidro habilitada por padrão e persistência da opção de fundo sólido, além dos testes existentes de zoom, arraste, volume, navegação e preferências.
- 15 verificações de imagens no navegador: passaram.
- Estrutura PE de 805 executáveis/DLLs válida.
- Dependências comparadas à instalação completa 0.10.1: mesmas versões e runtimes .NET/WPF 8.0.33.
- Binários internos do atualizador/Setup comparados ao publish; runtime WebView2 offline preservado.

## Limitação

O ambiente não executou a interface Windows nem o compositor DWM. Transparência, intensidade real de desfoque, maximização e interação visual com a saída nativa do vídeo requerem conferência em Windows. Não há captura simulada apresentada como teste.

## Conferência no Windows

1. Windows 11 22H2+ com efeitos de transparência ativados; abrir imagem e vídeo vertical em janela sobre outra janela ou papel de parede com detalhes. As margens devem mostrar o fundo desfocado; o conteúdo deve permanecer nítido.
2. Maximizar/restaurar, F11, mover entre monitores, aplicar zoom/arraste e navegar entre arquivos. O vídeo deve continuar reproduzindo e os controles responder.
3. Menu ⋯: desmarcar Fundo transparente com desfoque, reabrir o programa e confirmar fundo preto; marcar novamente e confirmar persistência.
4. Abrir PDF/Office/código e voltar ao Início: o fundo deve ser sólido, sem alterações na edição.
5. Desativar efeitos de transparência no Windows/alto contraste ou usar sistema sem suporte: o fundo deve permanecer utilizável e sólido. Economia de energia/RDP podem reduzir o efeito conforme o Windows.
