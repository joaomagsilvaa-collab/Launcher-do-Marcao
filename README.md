# Launcher do Marcão
**Windows x64  ·  Português do Brasil  ·  Edição portátil 2.2.0**

Abra o Clancy, escolha um perfil gráfico e reúna seus outros launchers em uma só janela. O aplicativo roda na pasta que você escolher, sem instalador.

[**Baixar ZIP portátil**](https://github.com/joaomagsilvaa-collab/Launcher-do-Marcao/releases/download/v2.2.0/Launcher-Marcao-2.2.0-portatil.zip)　·　[Atualizar só o executável](https://github.com/joaomagsilvaa-collab/Launcher-do-Marcao/releases/download/v2.2.0/Launcher-Marcao.exe)　·　[SHA-256](https://github.com/joaomagsilvaa-collab/Launcher-do-Marcao/releases/download/v2.2.0/SHA256SUMS.txt)　·　[Histórico](CHANGELOG.md)

![Início com atalhos para renderização, texturas e limite de FPS](inicio.png)

## Primeira partida

1. Extraia o ZIP em uma pasta própria com permissão de escrita. Abra **Launcher do Marcão.exe**.
2. Clique em **Preparar motor**. A primeira preparação requer internet e cerca de 700 MB livres, além do espaço do jogo e do cache. O launcher confere os pacotes com SHA-256. Se o motor já estiver pronto, pule esta etapa.
3. Em **Selecionar pasta**, indique a pasta da sua cópia compatível que contém `game_scarlett_master.exe` e `MicrosoftGame.config`.
4. Clique em **Ajustar ao meu PC** e depois em **Jogar**. Para manter seu perfil manual, clique direto em **Jogar**.

**Já usa a versão 2.1.1 ou anterior?** Feche o jogo e o launcher, guarde uma cópia do executável antigo e substitua somente o executável pelo novo, com o mesmo nome. A migração para o formato portátil requer essa troca manual. A partir de 2.2, a consulta automática lê o novo formato de verificação do GitHub. A troca de versão requer confirmação e vale na próxima abertura.

## Sua biblioteca

![Biblioteca com três espaços para outros launchers](biblioteca.png)

Pressione **F3** e escolha até três aplicativos locais de confiança. Confirme o caminho antes de abrir. **Remover** exclui só o atalho da lista. Os botões do Clancy, MiniXS e LarpCity abrem os projetos no GitHub.

| Atalho | Ação |
| --- | --- |
| F1 / F2 / F3 | Início, gráficos ou launchers |
| Ctrl + O | Selecionar pasta do jogo |
| Tab / Shift + Tab | Avançar ou voltar nos controles da janela |
| F9 / F10 no jogo | Desempenho ou menu do Clancy |

## Imagem e fluidez

Passe o mouse sobre os perfis para comparar. Clique nos cartões da tela inicial para ajustar imagem, memória e limite de FPS. O resumo após a partida estima FPS a partir da média dos tempos de quadro das últimas 12 amostras válidas do registro. Ele ignora a preparação de shaders e amostras com até uma chamada de desenho por quadro. Não mede latência de entrada nem a média da campanha.

| Placa compatível | Reconstrução | Opção de latência sem geração |
| --- | --- | --- |
| AMD Radeon | FSR | Anti-Lag 2 |
| NVIDIA GeForce RTX | DLSS ou FSR | Reflex |
| Intel Arc | FSR | Cadência uniforme |

O XeSS FG 2× gera quadros intermediários. Desative-o em caso de instabilidade. O perfil Equilibrado usa reconstrução e o Máxima solicita escala de 100%. Em 1080p, o alinhamento pode resultar em 1920 × 1072 internos. Não há garantia de 60 FPS.

<details>
<summary>Ver gráficos, controles e preparação de shaders</summary>

![Ajustes gráficos](graficos.png)

No jogo, abra **F10** com o teclado. Navegue com o direcional e A/B ou ✕/○. Deixe dispositivo e ícones em Automático. Se outro programa apresentar um controle PlayStation como Xbox, selecione os ícones manualmente. A escala do upscaler pode mudar na partida. A resolução de saída exige reinício do jogo.

![Controle automático](controles.png)

Depois de jogar, **Preparar shaders** abre o motor para compilar pipelines conhecidos. Esse processo pode mostrar a janela do jogo. Áreas novas ainda podem exigir compilação.

</details>

## Requisitos e arquivos

Windows 10 ou 11 x64, .NET Framework 4.8 e drivers atualizados. Confira [os requisitos do Clancy 1.8.2](https://github.com/ka1qux/clancy-larp/blob/v1.8.2/README.md#requirements), incluindo DirectX 12, DXR, mesh shaders e barreiras aprimoradas. Referência de 8 GB de VRAM e 32 GB de RAM recomendados. O perfil de 16 GB é experimental.

A preparação baixa Clancy, DirectX 12 Agility, AMD FidelityFX, Intel XeSS e, em RTX, DLSS. A SDL3 acompanha o executável. As dependências seguem as licenças de seus autores. Os executáveis não têm assinatura digital. O jogo e os arquivos pessoais não estão incluídos.

Guarde **Dados** antes de trocar de computador. Preferências, registros, fotos, saves e atalhos são locais. Para compartilhar, envie o ZIP original da release. Ao [relatar um problema](https://github.com/joaomagsilvaa-collab/Launcher-do-Marcao/issues), informe GPU, driver, RAM e perfil. Remova caminhos e dados pessoais dos registros.

## Compilar

No PowerShell do Windows, execute `.\Compilar.ps1` na raiz do código-fonte. O script baixa a SDL3 oficial, confere os hashes, compila, executa testes sem iniciar o jogo e gera o ZIP e os hashes em `dist`.

Desenvolvido por [João Pedro](https://www.instagram.com/joao.pedromag/) · [Créditos e referências](Creditos.txt) · [Motor Clancy](https://github.com/ka1qux/clancy-larp)

Projeto independente, sem vínculo com a Rockstar Games ou com os fabricantes de GPU.
