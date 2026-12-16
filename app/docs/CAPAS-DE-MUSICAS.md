# Capas de músicas

O reprodutor agora lê capas de MP3 (ID3v2.3/v2.4 APIC) e FLAC (PICTURE), sem
alterar o arquivo. Como alternativa, usa o leitor local de metadados do VLC
incluído para outros formatos compatíveis, e procura JPG/PNG com o mesmo nome
da música ou nomes cover, folder, front e capa na pasta. Não busca na internet.

A extração ocorre após iniciar a reprodução, em segundo plano. Imagens maiores
que 20 MiB são ignoradas; a imagem exibida é decodificada em resolução limitada.
Tags comprimidas, criptografadas ou com variantes não suportadas dependem do
leitor local do VLC. Um arquivo sem capa usa o símbolo musical.

Validação: compilação Windows x64; 49 verificações de lógica, incluindo 9 casos
de extração/alternativa/cancelamento de capas. A exibição da imagem e a leitura
de capas pelo VLC ainda não foram executadas num ambiente Windows nesta revisão.
