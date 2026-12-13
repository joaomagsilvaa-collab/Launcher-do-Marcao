## Launcher do Marcão 2.1.1 para Windows x64

**[Baixar o instalador](https://github.com/joaomagsilvaa-collab/Launcher-do-Marcao/releases/download/v2.1.1/Instalar-Launcher-do-Marcao-2.1.1.exe)** · [Conferir SHA-256](https://github.com/joaomagsilvaa-collab/Launcher-do-Marcao/releases/download/v2.1.1/SHA256SUMS.txt) · [Guia e requisitos](https://github.com/joaomagsilvaa-collab/Launcher-do-Marcao#instalação)

## F10 e controles

A versão 2.1.1 inclui a SDL 3.4.22 para controles. Antes de iniciar o motor, o launcher verifica e prepara a biblioteca e a licença em bin\sdl. A compilação baixa o pacote oficial e verifica seu SHA-256.

- Na partida, pressione **F10**. Use as setas, Enter, Esc e Tab ou o direcional, A/B (✕/○) e os botões de ombro. O menu do Clancy aceita o controle depois de aberto. A janela do launcher usa teclado e mouse.
- Para reconhecer o controle, deixe **Dispositivo de entrada** e **Ícones de botões** em **Automático** e pressione um botão. A identificação é feita pelo Clancy. Se um programa apresentar o controle PlayStation como Xbox, escolha os ícones PlayStation manualmente.
- No F10, ajuste a escala do upscaler, nitidez, exposição, V-Sync e limite de FPS. A mudança de escala pode causar uma pausa. A **resolução de saída** entra em vigor na próxima inicialização. O launcher oferece 12 resoluções e limites de 30, 40, 60, 120 e 240 FPS. O XeSS FG é definido antes da partida. Com ele ligado, a geração adicional do motor fica bloqueada para evitar sobreposição.
- O launcher usa o TitleId do MicrosoftGame.config para sincronizar settings.ini e menu_style.ini em Dados. Mantenha esse arquivo na pasta do jogo. Sem o identificador, o menu do motor tem prioridade e a sincronização fica indisponível. Alterações compatíveis retornam ao launcher quando a partida termina. Uma cópia .marcao.bak protege a última edição dos arquivos existentes.

## Atualização

A partir da versão 2.1.0, o launcher consulta a última release estável do GitHub ao abrir. Também é possível clicar em **Ajustes → Ver atualizações**. Com sua confirmação, ele baixa Launcher-Marcao.exe do repositório, compara SHA-256 e versão, mantém uma cópia .anterior e troca somente o launcher. Reabra para usar a nova versão. A consulta exige internet e não bloqueia o uso offline.

Nas versões 2.0.0 e 2.1.0, feche o launcher e o jogo, guarde uma cópia do executável e substitua apenas Launcher do Marcão.exe pelo arquivo Launcher-Marcao.exe renomeado. Para uma instalação nova, use o instalador. Os executáveis não têm assinatura digital.