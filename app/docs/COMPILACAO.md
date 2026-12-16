# Compilar RPM Viewer 0.10.1

Ferramentas para desenvolvimento em Windows: SDK .NET 8 x64, NSIS 3.x, CMake, Visual Studio 2022 Build Tools com C++ x64 e Windows SDK. O usuário final não precisa dessas ferramentas.

1. Extraia o código em uma pasta gravável.
2. Baixe o Evergreen Standalone x64 WebView2 oficial para installer/dependencies/MicrosoftEdgeWebView2RuntimeInstallerX64.exe (https://go.microsoft.com/fwlink/?linkid=2124701). build.ps1 verifica a assinatura Microsoft. O link Evergreen muda com atualizações.
3. Execute Compilar.cmd ou powershell -NoProfile -ExecutionPolicy Bypass -File .\build.ps1.
4. Saída executável: publish/RPMViewer.exe, junto com todos os arquivos dessa pasta. Não copie apenas o EXE.
5. Instalador único: dist/RPMViewer-0.10.1-Setup-x64.exe.

Não existe etapa LibreOffice, MSI Office, UNO/COM nem servidor Google. O pacote self-contained inclui .NET e LibVLC. Os editores usam apenas WPF e bibliotecas XML/ZIP do .NET. O projeto de testes-offline valida leitura/edição/salvamento sem Office instalado e é executado no build normal.

A extensão nativa do Explorador é compilada por shell/build.ps1, com CRT estático e testes próprios no Windows. A compilação da sessão foi cruzada em Linux com EnableWindowsTargeting, alvo win-x64 e SDK .NET 8.0.427; não valida execução WPF/Windows Installer/Explorador. Não é usada uma compilação Linux para inferir que a interface Windows foi testada.

A publicação Release remove símbolos .pdb, mantendo DLLs de execução. O instalador usa zlib por arquivo e não instala compiladores. Preserva avisos/licenças em licenses e usa Bundle-LICENSE.txt. Código histórico de versões UNO está em legacy e não é compilado. Não é necessário baixar MSI LibreOffice para compilar esta versão.

O build gera também dist/RPMViewer-0.10.1-Atualizar-x64.exe para uma base 0.10.0/0.10.1 já instalada. Esse pacote não é autônomo: confere executável, coreclr, LibVLC e versão do deps.json antes de atualizar a aplicação. Não inclui WebView2 nem outras DLLs de dependência.


Atualização 0.10.2: use o SDK 8.0.427 definido em global.json para gerar os mesmos runtimes .NET/WPF 8.0.33 da base 0.10.0/0.10.1. O atualizador reduzido não troca runtimes. Para mudar as versões de runtime, entregue um novo Setup completo e revise a compatibilidade da atualização.
