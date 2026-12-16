# RPM Viewer 0.9.7 — Office incluído na instalação

## Um único instalador

O pacote completo contém o RPM Viewer self-contained (.NET 8), LibVLC/Skia e demais bibliotecas já usadas, o instalador offline do WebView2 e o MSI oficial do LibreOffice 26.2.6 x64. Não é preciso baixar nem executar o LibreOffice separadamente.

O instalador configura o WebView2 e chama automaticamente a configuração do Office incluído. O Windows pode pedir autorização de administrador para o MSI e, em alguns casos, reinício. Não é uma versão sem dependências: o LibreOffice continua sendo o mecanismo Office, mas a preparação faz parte da instalação do RPM Viewer. O componente aparece nos Aplicativos Instalados do Windows e pode criar suas entradas normais no Menu Iniciar.

Instalação usa /passive, com progresso e sem um assistente Office separado. Não há download de componentes nessa etapa: os dois pacotes completos acompanham o instalador. O aplicativo final não exige SDK, terminal, Node nem Python. Recomenda-se pelo menos 4 GB livres para programa, mecanismo, cópia de reparo e temporários. Feche o RPM Viewer e janelas do Explorador antes de atualizar; não se encerram automaticamente seus documentos.

## O que é verificado

- MSI Office com 373252096 bytes; SHA-256 fixado f9877032fd908beb9c0ddf06df4af5c2e85f419c42e14876c4cce5aae5fb2660. Conferido no build e novamente antes da elevação; a cópia é mantida bloqueada para escrita durante essa verificação/instalação.
- Uma instalação x64 igual ou mais recente é reaproveitada quando responde à verificação COM. Não há rebaixamento automático de versão mais recente.
- Quando é preciso instalar/reparar a versão incluída, usa o MSI oficial não modificado. O Restart Manager não recebe permissão para fechar os aplicativos do usuário; não há reinício forçado.
- Após instalar, a configuração consulta a ponte COM e a criação do Desktop do LibreOffice. Falha nessa verificação é informada pelo instalador, que não declara Office pronto. Isso verifica o mecanismo básico, **não a incorporação completa dentro da janela WPF**.
- Código 3010 sinaliza reinício necessário; 1602, cancelamento; 1618, outra instalação em andamento. Códigos próprios: 5101 pacote ausente/inválido; 5102 versão mais recente indisponível para reparo pelo pacote antigo; 5103 ponte não respondeu após instalar; 5104 erro da configuração. Restrições do Windows/antivírus ou instalação x86 conflitante podem impedir a etapa e precisam ser resolvidas no computador.

O MSI é guardado em Components junto ao programa, para reparo local sem baixar novamente. A tela Verificar componente Office usa essa cópia. Não há instalação de componentes ao simplesmente abrir um documento. O pacote fonte não inclui esses binários grandes; o build documentado obtém o arquivo oficial e confere o SHA-256.

## Diagnóstico da edição incorporada

A mensagem genérica não era suficiente para determinar o erro mostrado na captura do usuário. A área de falha agora apresenta detalhes expandidos e copiáveis, com a etapa e HRESULT, em cores legíveis. As etapas distinguem localização do componente, ativação COM, conexão ao mecanismo, criação da superfície/frame e carregamento do documento.

**Incluir o mecanismo elimina a preparação manual, mas não comprova que a falha de incorporação da captura foi corrigida.** Sem o erro técnico original e sem Windows disponível, a causa exata não pôde ser confirmada. Edição integrada continua experimental; leitura alternativa e edição em janela do próprio mecanismo permanecem disponíveis. Não há promessa de fidelidade perfeita ou suporte a todos os produtos Office; Access/Outlook/Project/Publisher/OneNote continuam fora do suporte.

## Licenças e desinstalação

O MSI é redistribuído intacto, sob MPL 2.0 e licenças de terceiros, com avisos originais. Termos e fontes em licenses/LibreOffice-NOTICE.txt e licenses/MPL-2.0.txt; a tela de licença do instalador explica o componente incluído. Fonte correspondente:
https://download.documentfoundation.org/libreoffice/src/26.2.6/
https://github.com/LibreOffice/core/tree/libreoffice-26.2.6.3

A opção REGISTER_NO_MSO_TYPES=1 evita forçar os tipos Microsoft Office. O RPM Viewer não escreve UserChoice. O MSI do LibreOffice possui seus registros normais de produto, componentes e tipos de arquivo; não se promete que não haverá qualquer registro de associação do próprio mecanismo.

Ao remover RPM Viewer, o componente LibreOffice compartilhado não é removido automaticamente, para não afetar uso fora do RPM. Pode ser removido nas Configurações do Windows. O cache MSI do RPM é removido junto ao programa; o LibreOffice mantém sua própria instalação e licenças.

## Validação e limites desta entrega

111 verificações do núcleo passaram, incluindo política de versão, argumentos de instalação, caminhos acentuados, reparo separado da primeira instalação e ausência de reinício/fechamento automático de documentos pelo Restart Manager. Os 56 testes de regressão de mídia/visualizador web/associações/miniaturas da 0.9.6 continuam aplicáveis. 167 verificações automatizadas no total. Hash e tamanho do MSI incluído foram conferidos. Compilação/publicação Release Windows x64 concluída.

**Não houve teste de instalação, elevação UAC, execução do MSI, reinício ou incorporação Office em Windows real nesta sessão.** A presença do MSI e os testes de argumentos não substituem essa validação. Esta entrega é um pacote completo para avaliação, não uma certificação de funcionamento em um Windows sem ferramentas de desenvolvimento.


O instalador final também foi aberto com 7-Zip: os dois pacotes de dependências foram extraídos e seus SHA-256 coincidiram com os originais. Isso confirma que os payloads completos estão no arquivo; não substitui executar a instalação no Windows. Hash do WebView2 incluído: 62863f0f0611a16ccf124b4f15650c3b66624504eba74d7cde1e2ae5d951249b.


## Distribuição em duas partes neste envio

O arquivo completo não pôde ser disponibilizado pelo envio em um único anexo. Foram produzidos RPMViewer-0.9.7-Instalar.exe e RPMViewer-0.9.7-Dados.bin. O primeiro é um iniciador nativo x64, sem exigência de .NET previamente instalado, com a primeira parte do pacote anexada. A segunda parte deve estar na mesma pasta; se não estiver, um seletor permite encontrá-la. Execute apenas Instalar.exe.

O iniciador confere tamanho, reúne os bytes em uma pasta temporária única e verifica o SHA-256 integral antes de executar. Não baixa componentes nem modifica documentos. A preparação pode ser cancelada; depois que o instalador principal abre, o cancelamento é feito nele. A cópia temporária é removida no encerramento normal; interrupção/reinício pode deixar resíduos temporários. Recomenda-se 8 GB livres para as partes, recomposição e instalação dos componentes.

A recomposição das duas partes foi testada e produziu exatamente o hash do instalador completo. O iniciador foi compilado para Windows x64 e tem seu código em installer/bootstrap; **não foi executado em Windows real nesta sessão**. Os 167 testes da aplicação não são testes de execução desse iniciador. A política e as limitações do instalador completo não mudam.
