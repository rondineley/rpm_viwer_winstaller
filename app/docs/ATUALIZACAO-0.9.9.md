# RPM Viewer 0.9.9

Corrige a seleção de reparo: lê ProductCode do MSI verificado por SHA-256 em modo somente leitura e consulta MsiQueryProductState. Somente INSTALLSTATE_DEFAULT permite REINSTALL=ALL/REINSTALLMODE=vomus. Um executável residual ou uma versão não registrada no contexto atual não basta para forçar recache. A ponte COM não é sondada antes da primeira instalação de um produto não registrado, evitando iniciar um processo Office residual nesse caminho.

O modo de configuração incluído registra cada tentativa MSI com /L*V! e salva Office-UltimaTentativa.txt em LocalAppData/RPMViewer/Logs. Erros UAC e falhas anteriores ao MSI também geram resumo. Cancelar após falha no instalador abre essa pasta. A configuração continua recusando rebaixamento da versão mais recente detectada no caminho padrão, preserva os padrões de arquivo do usuário e não encerra documentos/processos existentes.

Instalador único NSIS com compressão por arquivo. O MSI original, que já contém cabinets comprimidos, é incluído sem nova compressão; aplicação e DLLs continuam comprimidas. Não há segunda parte .bin. Fonte do MSI e bootstrapper WebView2 são os mesmos da versão 0.9.8, com integridade conferida.

O erro 1603 relatado não tem causa confirmada sem seu log. Esta revisão não promete eliminar todas as causas do código genérico, nem comprova o funcionamento da edição Office incorporada. Testes de política e compilação são distintos de execução Windows; UAC/MSI/COM e instalação limpa permanecem pendentes nesta sessão.

A publicação Release remove arquivos .pdb, incluindo símbolos nativos SkiaSharp, desnecessários para executar. As DLLs de execução e plugins são preservados. O instalador também exclui .pdb por segurança de empacotamento.
