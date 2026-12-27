# Testes — 0.10.28

## Verificações realizadas

- Release autossuficiente Windows x64 compilado.
- 10.114 verificações do núcleo passaram. Novos cenários: último volume audível; volume zero; ausência de histórico; volume inválido; contador de repetição local; repetição desligada/rede; persistência do último nível audível após silenciar/zerar.
- Revisão de integração: mudo removido antes de Play e somente no primeiro Playing da nova mídia; ajuste manual de mudo preservado nas retomadas; input-repeat configurado na abertura local; alternância do modo preserva posição/pausa.
- Revisão de tema XAML e recursos comuns/programáticos: verde #1ED760 em interface; corpos formatados e impressão preservam cores de conteúdo. Cor não aplicada a componentes nativos do Windows ou páginas de terceiros.
- Extração do atualizador e comparação do executável, DLL e manifests com a publicação.

## Pendente no Windows

Nenhum teste visual, auditivo ou de instalação realizado no ambiente Linux. Testes de política/limites não provam que o decoder será contínuo.

Conferir: novo vídeo após silenciar o anterior; após volume zero/0,1/50/100/200%; duas instâncias; pausa/retomada mantendo silêncio manual; MP4/MKV/WEBM curtos em vários ciclos; início/fim do vídeo sem janela/host recriados; brilho/zoom preservados; desligar repetição no meio sem perder posição; arquivo com keyframes longos; transmissão; contraste do verde em cenas claras/escuras; documentos e impressão sem recoloração do conteúdo; fechar sem janelas residuais.
