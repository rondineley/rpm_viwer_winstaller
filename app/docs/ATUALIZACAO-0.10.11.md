# Atualização 0.10.11

Zoom de vídeos sincronizado com os quadros de renderização WPF, substituindo temporizador de 16 ms. Não processa quadro duplicado e não aloca entradas quando ocioso. Suavização mais gradual (aproximadamente 285 ms para percorrer 95% da distância). Ao inverter a roda, parte do quadro visível, sem continuar até um destino anterior. Mantém âncora do cursor, arrastar e Centralizar/Ctrl+0. Não reinicia a reprodução para ampliar.

Atualizador exige instalação completa 0.10.0 a 0.10.10. Feche o programa antes de instalar. Preferências e arquivos originais preservados.

Compilado para Windows x64. Os testes de geometria/suavização são executáveis no Linux; interface e fluidez real ainda dependem de validação no Windows.
