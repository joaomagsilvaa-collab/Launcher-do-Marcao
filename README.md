# Launcher do Marcão

Launcher independente em português para Windows x64, com perfis para **AMD Radeon, NVIDIA GeForce e Intel Arc**. Configura e inicia o [Clancy 1.8.2](https://github.com/ka1qux/clancy-larp/releases/tag/v1.8.2). É uma interface para o motor original, sem alterações no binário do Clancy.

[**Baixar para Windows x64 · v2.0.0**](https://github.com/joaomagsilvaa-collab/Launcher-do-Marcao/releases/download/v2.0.0/Instalar-Launcher-do-Marcao-2.0.0.exe) · [Releases](https://github.com/joaomagsilvaa-collab/Launcher-do-Marcao/releases) · [Notas da versão](CHANGELOG.md) · [Créditos](Creditos.txt)

![Início do Launcher do Marcão](inicio.png)

## Instalação

1. Em **Releases**, baixe `Instalar-Launcher-do-Marcao-2.0.0.exe`. Confira o SHA-256 em `SHA256SUMS.txt`. A compilação não tem assinatura digital.
2. Escolha uma pasta nova em uma unidade local. O instalador baixa o Clancy, o DirectX 12 Agility, o AMD FidelityFX, o Intel XeSS e, se selecionado, o NVIDIA DLSS. Ele verifica cada pacote com SHA-256 e oferece um atalho opcional. Reserve aproximadamente 700 MB além do espaço do jogo e do cache.
3. Abra **Launcher do Marcão** e clique em **Selecionar pasta**. Aponte para a pasta que contém `game_scarlett_master.exe` em sua cópia compatível do jogo.
4. Em **Gráficos**, escolha **Aplicar recomendado**. O botão **Jogar** inicia o motor. A primeira partida pode demorar enquanto os shaders são preparados.
5. Após jogar, **Preparar shaders** abre o motor para pré-compilar as pipelines conhecidas, gravar o cache e sair. O jogo pode aparecer durante esse processo. Uma área inédita ainda pode exigir compilação.

O download não inclui o jogo, saves, caches de outros usuários ou arquivos de mídia da Rockstar. A arte padrão é desenhada pelo próprio aplicativo. O instalador requer internet. Os componentes de terceiros seguem os termos de seus respectivos autores.

## Compatibilidade

Windows 10 ou 11 x64, .NET Framework 4.8, drivers atualizados e placa com os recursos exigidos pelo Clancy, incluindo DirectX 12, mesh shaders, DXR e barreiras aprimoradas. A identificação da marca não garante compatibilidade. Consulte os [requisitos da versão utilizada](https://github.com/ka1qux/clancy-larp/blob/v1.8.2/README.md#requirements). A referência do motor é pelo menos 8 GB de VRAM e 32 GB de RAM recomendados. Os ajustes para 16 GB têm caráter experimental.

| Hardware | Reconstrução | Opções adicionais |
|---|---|---|
| Radeon compatível | FSR | Anti-Lag 2 com geração desligada |
| GeForce RTX compatível | DLSS se instalado, ou FSR | Reflex com geração desligada |
| GeForce sem RTX | FSR | Depende dos recursos da GPU e do driver |
| Intel Arc compatível | FSR | Ritmo de quadros com geração desligada |

O **XeSS FG 2×** é o gerador de quadros padrão. Pode ser desligado em **Fluidez**. Não equivale a renderizar o dobro de quadros reais. Em caso de instabilidade, teste sem geração. O launcher não promete 60 FPS. Em notebooks híbridos, a prioridade do Windows pode divergir da placa que o motor consegue usar.

## Configurações

![Opções gráficas](graficos.png)

- **Imagem** oferece saída de 720p a 1440p, escala interna estimada, nitidez, exposição e HDR. A escala de 100% seleciona Series X e o alinhamento de 16 pixels pode produzir 1920 × 1072 internos na saída 1080p.
- **Memória** ajusta streaming, orçamento de VRAM e pipelines residentes pela memória detectada. A barra mostra um orçamento, sem medir o consumo real. A preparação usa de uma a oito tarefas conforme RAM livre e processadores lógicos.
- **Controles** inclui teclado, controle, ícones dos botões, escala do radar, idioma do motor, primeira pessoa e correção experimental do clima. A primeira pessoa depende da versão 1.0.2.1 do jogo.
- **Ajustes** permite alterar a pasta, ver registros e restaurar preferências. Os mods estão desligados. F9 alterna o painel de desempenho e F10 abre as configurações do motor.

![Controles e jogo](controles.png)

## Dados, atualização e remoção

Preferências, saves, cache e registros ficam na pasta do launcher, em `Preferencias.txt`, `Dados`, `Cache` e `Registros`. Preserve os saves antes de mudar de versão. Instale em uma pasta nova e copie apenas seus dados desejados com o jogo fechado. Não são importados saves automaticamente. Para remover, feche a aplicação e o motor, guarde seus saves e exclua somente a pasta da instalação e o atalho correspondente. Nenhum relatório é publicado pelo launcher.

## Compilação e testes

No Windows x64, na raiz do código, use PowerShell e o compilador do .NET Framework 4.8.

```powershell
.\Compilar.ps1
```

A pasta `dist` recebe o launcher, o instalador e os hashes. O script testa a interface em memória e as opções de processo sem iniciar o jogo. Para instalar o motor, use o instalador gerado. Os cenários de GPU são simulados e não representam testes de FPS ou de compatibilidade real em cada placa.

Projeto independente, sem vínculo com a Rockstar Games ou com os fabricantes de GPU. Use somente arquivos que tenha autorização para utilizar. Ao relatar problemas, informe GPU, VRAM, RAM, versão do driver, predefinição e a etapa em que ocorreu o erro. Remova dados pessoais dos registros.

## Desenvolvedor

[João Pedro](https://www.instagram.com/joao.pedromag/) desenvolve o Launcher do Marcão. O apoio via Pix é opcional. Na aba **Sobre**, use **Pedir pelo Instagram** e confira o destinatário antes de pagar.
