# Processo de atualização do RPM Viewer

Instrução do proprietário: toda atualização deve ser documentada e enviada ao GitHub.

Antes de encerrar uma entrega:
1. Atualizar versão do projeto e pacotes, sem substituir silenciosamente uma versão já publicada.
2. Acrescentar entrada ao CHANGELOG.md e notas em app/docs/ATUALIZACAO-VERSAO.md.
3. Registrar validação em app/docs/TESTES-VERSAO.md, separando compilação, testes automatizados e teste visual/instalação no Windows. Nunca apresentar testes matemáticos como validação visual.
4. Preservar os originais do usuário, preferências, histórico Git e arquivos de versões anteriores. Não publicar credenciais, configurações privadas ou arquivos pessoais.
5. Enviar o código correspondente, documentação e pacote disponível ao repositório. Preferir GitHub Releases para instaladores; quando esse recurso não estiver acessível, um atualizador pequeno pode ficar em updates/VERSAO/ com hash SHA-256 e link no README. Não afirmar que uma Release foi criada quando só houve commit.
6. Verificar o commit no branch e o arquivo publicado, e entregar os links. Se upload/autenticação falhar, informar a pendência explicitamente.

Repositório de distribuição: rondineley/rpm_viwer_winstaller. Código compilável em app/. Dependências grandes são obtidas conforme app/docs/COMPILACAO.md; não guardar outputs de build ou dados pessoais em app/.

Entrega ao proprietário: disponibilizar sempre o executável para download diretamente no chat, por link sandbox do arquivo local, além de publicá-lo no GitHub.
