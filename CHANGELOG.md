# 2.2.0 · Edição portátil

- Extraia o ZIP e abra Launcher do Marcão.exe. Na primeira execução clique em Preparar motor. O download exige internet. O jogo não está incluído.
- F3 abre três atalhos para launchers locais e links de projetos no GitHub.
- Passe o mouse sobre um perfil para comparar os ajustes. Clique nos cartões de imagem, texturas e FPS para ir direto à configuração.
- A janela minimizada deixa de redesenhar o painel periodicamente. O launcher agrupa gravações do registro e reduz tarefas de fundo quando há menos de 3 GB de RAM livre.
- A tela inicial mostra uma estimativa das últimas amostras da partida. Ganhos de FPS em jogo ainda não foram medidos.

Quem usa a 2.1.1 ou anterior deve fazer a primeira troca manual. Feche o jogo e o launcher, guarde uma cópia do executável anterior e substitua apenas o executável na mesma pasta. Preserve Dados e Preferencias.txt. Os executáveis não têm assinatura digital.

# Versão 2.1.1
A busca de versões consulta SHA256SUMS.txt diretamente na release estável para evitar o limite de consultas da API pública do GitHub.

# Versão 2.1.0
## F10 e controles

A versão 2.1.0 inclui a SDL 3.4.22 para controles. Antes de iniciar o motor, o launcher verifica e prepara a biblioteca e a licença em bin\sdl. A compilação baixa o pacote oficial e verifica seu SHA-256.

- Na partida, pressione **F10**. Use as setas, Enter, Esc e Tab ou o direcional, A/B (✕/○) e os botões de ombro. O menu do Clancy aceita o controle depois de aberto. A janela do launcher usa teclado e mouse.
- Para reconhecer o controle, deixe **Dispositivo de entrada** e **Ícones de botões** em **Automático** e pressione um botão. A identificação é feita pelo Clancy. Se um programa apresentar o controle PlayStation como Xbox, escolha os ícones PlayStation manualmente.
- No F10, ajuste a escala do upscaler, nitidez, exposição, V-Sync e limite de FPS. A mudança de escala pode causar uma pausa. A **resolução de saída** entra em vigor na próxima inicialização. O launcher oferece 12 resoluções e limites de 30, 40, 60, 120 e 240 FPS. O XeSS FG é definido antes da partida. Com ele ligado, a geração adicional do motor fica bloqueada para evitar sobreposição.
- O launcher usa o TitleId do MicrosoftGame.config para sincronizar settings.ini e menu_style.ini em Dados. Mantenha esse arquivo na pasta do jogo. Sem o identificador, o menu do motor tem prioridade e a sincronização fica indisponível. Alterações compatíveis retornam ao launcher quando a partida termina. Uma cópia .marcao.bak protege a última edição dos arquivos existentes.

## Atualização

A partir da versão 2.1.0, o launcher consulta a última release estável do GitHub ao abrir. Também é possível clicar em **Ajustes → Ver atualizações**. Com sua confirmação, ele baixa Launcher-Marcao.exe do repositório, compara SHA-256 e versão, mantém uma cópia .anterior e troca somente o launcher. Reabra para usar a nova versão. A consulta exige internet e não bloqueia o uso offline.

Na versão 2.0.0, feche o launcher e o jogo, guarde uma cópia do executável e substitua apenas Launcher do Marcão.exe pelo arquivo Launcher-Marcao.exe renomeado. Para uma instalação nova, use o instalador. Os executáveis não têm assinatura digital.

# Versão 2.0.0

Primeira edição pública do Launcher do Marcão para Windows x64.

- Instalador por usuário com downloads oficiais e verificação de SHA-256.
- Detecção de AMD Radeon, NVIDIA GeForce e Intel Arc via DXGI, com perfis ajustados à RAM e à VRAM.
- Seleção da pasta do jogo, predefinições, opções de imagem, memória, controles e página Sobre.
- DLSS opcional em RTX, FSR e geração Intel XeSS 2×.
- Cache local e preparação de pipelines conhecidos com paralelismo adaptativo.

O motor utilizado é Clancy 1.8.2. A compatibilidade depende de GPU, driver e jogo. Testes de interface e perfis simulados não certificam desempenho em jogo.
