# Atualização 0.10.34 — miniaturas, sequência da pasta e fundo escurecido

## Faixa inferior

- Faixa horizontal de miniaturas para imagens e vídeos locais, no centro inferior, inspirada na referência enviada. Clique abre o arquivo; roda percorre a faixa; setas com foco na faixa navegam na sequência. O selecionado tem contorno verde.
- ListBox com VirtualizingStackPanel horizontal, rolagem por pixels e reciclagem de contêineres. Apenas prévias visíveis são solicitadas; a troca de contexto dos contêineres reciclados também carrega a prévia correta e libera a referência anterior.
- Prévias reais pelo worker local existente, separado da interface, com no máximo dois processos em paralelo. Vídeos usam o LibVLC incluído; imagens usam a decodificação existente. Formato inválido, indisponível, rede não aceita pelo worker, codec sem suporte ou tempo excedido mantém um símbolo de tipo, sem fingir uma miniatura.
- Cache em memória limitado a 128 prévias; PNGs pequenos em Cache/Filmstrip, com limpeza periódica em torno de 64 MB. Miniaturas são derivados de prévia, não cópias dos originais. Reutiliza chave por caminho, tamanho e modificação. Workers cancelados ao trocar a lista e encerrados ao sair do aplicativo.
- Janela estreita desloca os controles/informações para cima da faixa; não reduz o viewport da mídia nem cria uma faixa opaca de fundo. Em janela larga, preserva os controles nos cantos. Menu ⋯ → Miniaturas na parte inferior permite ocultar, com preferência salva.

## Ordem e atualização da pasta

- Imagens e vídeos compartilham uma única lista. Áudio continua abrindo e tem sequência própria; documentos não entram na faixa visual.
- Com acompanhamento habilitado e uma janela compatível do Explorador aberta na pasta, consulta a ordem exibida por IFolderView::Items com SVGIO_FLAG_VIEWORDER. A faixa e as setas laterais/Alt+setas usam essa mesma lista.
- Captura a janela de origem ao iniciar o processo para preferi-la se houver várias janelas. Verifica o diretório da view ativa, para não usar itens de outra aba do Windows 11.
- FileSystemWatcher monitora adição, remoção, renomeação e alterações de nome/tamanho/data, com agrupamento de 400 ms. Atualização periódica de dois segundos acompanha alterações de ordenação sem mudança de arquivos. Antes de avançar/voltar, consulta a sequência novamente; não usa o cache antigo fixo de três segundos.
- Arquivo aberto removido da pasta pode continuar sendo exibido até sair; sua última posição é preservada para escolher uma posição sobrevivente. Não acrescenta caminho inexistente à faixa. Renomeações refletem na lista; o título/quadro de um arquivo já aberto pode manter o nome antigo até outra abertura.
- Se o Explorador não estiver disponível ou a consulta exceder 1,2 s, usa a última ordenação simples identificada para aquela pasta, ou nome natural inicialmente. Menu fornece nome, modificação, criação, tamanho e extensão, com inversão. Preferências por até 128 pastas, volume e demais ajustes preservados.

### Limite da correspondência com o Explorador

**Não é possível garantir ordem idêntica em todos os casos.** A leitura exata exige uma view física acessível e compatível aberta. Pastas virtuais, buscas, abas não ativas, janelas elevadas, agrupamentos/ordenação com múltiplas colunas na alternativa local e Explorer ocupado podem usar a alternativa. Sem uma janela correspondente, a API de diretório não possui uma ordem visual própria; a alternativa por nome/data/tamanho/extensão não reproduz todos os critérios do Shell. O contador tem uma descrição da origem da ordenação. Atualizações são assíncronas, não instantâneas.

## Novo fundo inspirado na referência

- Padrão novo: ⋯ → Efeito do fundo → **Escurecido · estilo da referência**. Usa uma camada preta translúcida sobre a área de trabalho real, por alfa de janela, sem captura de tela e **sem desfoque nativo**. Substitui o efeito muito embaçado por um fundo escurecido com detalhes definidos.
- Escurecimento ajustável em 45%, 65%, 72% (padrão) e 85%; campo normalizado de 20% a 95%. Não é um controle de raio de desfoque. Os modos Vidro suave e Acrylic anteriores continuam opcionais.
- Imagem, navegador de GIF, superfície nativa de vídeo, miniaturas e controles ficam em janelas pertencentes ao RPM, separadas da camada escurecida. Assim a alteração de alfa não deve reduzir a opacidade da mídia. A superfície de vídeo mantém a mesma geometria de zoom, sem alterar crop do decoder; o encaminhamento de gestos reconhece a nova janela de mídia e rejeita janelas de controles.
- Ao voltar para galeria/documentos, restaura a janela opaca e o estilo de camadas adicionado pelo aplicativo. Alto contraste e recuperação mantêm a alternativa sólida. Não altera preferências globais do Windows.

## Estado de validação

Compilação Release e 10171 verificações de código passaram. **Miniaturas em execução, COM do Explorador, FileSystemWatcher com a interface, fundo real, foco, arraste/zoom, DPI e instalação não foram validados no Windows neste Linux.** Não há comprovação de fidelidade visual à referência. O fundo novo é translúcido sem blur, não uma implementação de desfoque leve ajustável.

Feche o RPM antes de instalar. Atualizador para uma base completa 0.10.0 a 0.10.33. Dependências de reprodução e projeções já permitidas continuam incluídas; usuário final não precisa de SDK, Node.js ou terminal.

## APIs de referência

- https://learn.microsoft.com/windows/win32/api/shobjidl_core/nf-shobjidl_core-ifolderview-items
- https://learn.microsoft.com/windows/win32/api/shobjidl_core/ne-shobjidl_core-_svgio
- https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-setlayeredwindowattributes
