# RPM Viewer 0.9.8 — um único instalador

A distribuição volta a ser um único Setup-x64.exe. Inclui o Office LibreOffice 26.2.6 x64 e a aplicação self-contained. Não há arquivo .bin, montagem de partes nem dependência de ferramentas de desenvolvimento para usar.

Para reduzir o tamanho, o instalador offline do WebView2 foi substituído pelo Evergreen Bootstrapper oficial Microsoft. Um modo privado sem interface verifica a disponibilidade do runtime antes e depois da preparação. Se já estiver instalado, não inicia o bootstrapper. Se estiver ausente, precisa de internet e instala automaticamente. Falhas permitem tentar novamente e não são tratadas como instalação concluída.

O mecanismo Office continua sendo uma instalação real compartilhada do LibreOffice, com possível UAC/reinício e MSI incluído para reparo. As verificações de hash e proteção contra rebaixamento foram preservadas. A alteração de pacote não comprova a resolução da falha de edição incorporada relatada; o editor continua experimental.

Compilação e verificações automatizadas não substituem instalação e execução em Windows. WPF, UAC/MSI, COM e edição Office ainda precisam de validação em Windows real nesta sessão. Histórico da versão anterior em ATUALIZACAO-0.9.7.md.
