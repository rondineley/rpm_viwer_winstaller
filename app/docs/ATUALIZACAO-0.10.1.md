# 0.10.1 — tema escuro e escala dos slides

Corrige três problemas identificados no código a partir da captura: a fonte PPTX usava a conversão fixa de documentos em vez da escala física da apresentação; imagens tinham limites arbitrários de 650×450 e ignoravam a altura da forma; a superfície branca podia esticar além do slide e não se ajustava ao espaço disponível. A revisão usa um canvas com o tamanho exato do slide dentro de Viewbox uniforme, com Ajustar como padrão e zoom manual com rolagem.

A fonte usa 12700 EMU por ponto, escala da apresentação e fontScale de normAutofit. A geometria conserva posição, tamanho e recorte srcRect, sem limitar arbitrariamente as formas à borda; aplica transformações de grupo e rotação em casos simples. Também procura geometria de placeholders no layout/mestre. A prévia não modifica as coordenadas nem a fonte armazenada; apenas edições explícitas são salvas em cópia.

O tema dos editores foi convertido para preto/escuro. Menus, popups, seletores, campos, grade e cabeçalhos têm cores explícitas para evitar texto claro em fundo claro. OfficeDark.xaml agora é recurso WPF compilado, em lugar de XamlReader em tempo de execução. Os documentos e slides mantêm suas próprias cores; uma página branca continua branca quando essa é a cor do arquivo.

Mantém os limites do editor básico 0.10.0: não é um renderizador completo PowerPoint/Google Slides. Temas, mestres, grupos complexos, efeitos, SmartArt, gráficos e formatação mista ainda podem diferir. DOCX/XLSX/PPTX têm edição básica, fórmulas sem recálculo e salvamento em cópia. Sem LibreOffice e sem servidores.

O arquivo ObrigaHISTÓRIA.pptx não foi fornecido nesta sessão; somente sua captura estava disponível. Os ajustes foram verificados com testes de geometria e fixtures, não com esse arquivo exato. Não houve ambiente Windows real; a aparência final e o redimensionamento WPF permanecem pendentes de validação nessa plataforma.
