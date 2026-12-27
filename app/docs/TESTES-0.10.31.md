# Testes — 0.10.31

## Automatizados

- 10132 verificações do CoreChecks passaram, incluindo seleção do modo nítido sem aplicar Acrylic, alternativa quando a chamada falha, escolha explícita de Acrylic, versão mínima e persistência das opções de efeito/transparência.
- Regressões existentes: preferências, áudio, zoom/geometria, recursos XAML sem chaves duplicadas e recuperação de inicialização. Estas verificações não executam o compositor nem comprovam aparência.
- Publicação Release self-contained win-x64 concluída com SDK .NET 8.0.427.
- Atualizador NSIS gerado; extração e comparação byte a byte dos quatro arquivos principais com a publicação concluídas.

## Pendentes no Windows

- Conferir transparência nítida sobre outra janela em Windows 11, alternar para Acrylic, ajustar 98%/90% e reabrir para verificar preferências.
- Testar imagem/vídeo, zoom/arraste, F11, redimensionamento e ausência de áreas brancas/pretas nas margens.
- Conferir DPI 100%/150%, várias janelas, opção do Windows Efeitos de transparência desligada, alto contraste e recuperação.
- Instalar sobre base completa 0.10.30, executar e confirmar reprodução/áudio. Não há ambiente Windows disponível para esses testes.

Uma primeira tentativa paralela de publicação encerrou o processo do SDK inesperadamente; a publicação foi refeita sequencialmente. O pacote entregue veio da publicação concluída, não dessa tentativa.
