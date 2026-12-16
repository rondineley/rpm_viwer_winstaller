# Correção 0.10.13 — fundo do vídeo

Removido Background Black do VideoView WPF, que cobria o fundo de vidro mesmo quando o plano nativo estava recortado. A superfície WPF agora é transparente. A região do host nativo começa vazia enquanto as dimensões são descobertas. O recorte passa a ser comparado à região real do Windows, em vez de um retângulo em cache; assim ele pode ser restaurado se HwndHost o substituir durante o layout. Essa conferência também ocorre nos quadros da interface, inclusive após terminar o zoom. GDI libera regiões temporárias e transfere propriedade apenas quando SetWindowRgn tem sucesso.

Mantém a configuração de vidro e desfoque existente, sem alterar as preferências do usuário nem a opacidade do vídeo. Não altera barras pretas/brancas que façam parte dos pixels do arquivo.

Feche o aplicativo e execute o atualizador sobre uma base completa 0.10.0 a 0.10.12. Sem teste gráfico no Windows neste ambiente; conferir abertura de vídeo vertical, ampliar/reduzir, Ctrl+0, arrastar, redimensionar e alternar tela cheia.
