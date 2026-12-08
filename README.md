<h1 align="center">
    <img alt="Greek Fight Tactics" src="docs/images/banner.png" width="100%">
</h1>

<p align='center'>
  <img alt='Unity' src='https://img.shields.io/badge/Unity-000000?style=for-the-badge&logo=unity&logoColor=white' />
  <img alt='C#' src='https://img.shields.io/badge/C%23-512BD4?style=for-the-badge&logo=dotnet&logoColor=white' />
  <img alt='SQLite' src='https://img.shields.io/badge/SQLite-003B57?style=for-the-badge&logo=sqlite&logoColor=white' />
  <img alt='OpenAI' src='https://img.shields.io/badge/OpenAI-412991?style=for-the-badge&logo=openai&logoColor=white' />
  <img alt='Python' src='https://img.shields.io/badge/Python-3776AB?style=for-the-badge&logo=python&logoColor=white' />
</p>

<p align="center">
  <a href="https://matheusbonadio.github.io/greek-fight-tactics/"><strong>▶ Jogar no navegador</strong></a>
  ·
  <a href="https://github.com/MatheusBonadio/greek-fight-tactics/releases">Baixar para Windows</a>
  ·
  <a href="docs/Documentacao_GreekFightTactics.pdf">Documentação (PDF)</a>
</p>

## 💻 Projeto

**Greek Fight Tactics** é um jogo de estratégia por turnos, em pixel art no estilo dos 16 bits, em que as batalhas são vencidas com argumentos, não com espadas.

Atenas, 402 a.C. Kleia tem dezessete anos e é filha de um oleiro. Ela não pode votar, não pode estudar na Academia e não pode se defender num tribunal, mas ninguém proibiu uma garota de fazer uma pergunta. Ela percorre a cidade desafiando charlatães e sofistas em debates públicos e expondo, diante da plateia, os erros de raciocínio de cada um.

<img src="docs/images/battle.png" width="100%">

### ✨ Principais Funcionalidades

- 🗣️ **Debates por turnos**: cada fala do adversário esconde um erro, e você escolhe refutar, perguntar, conceder, circular pela arena, citar os antigos ou se retirar
- 🎯 **Uma resposta certa por fala**: se o erro está no raciocínio, só a refutação funciona; se a fala se apoia numa ideia falsa, só a pergunta, a maiêutica de Sócrates
- 🤖 **Falas inéditas com IA (opcional)**: com uma chave da OpenAI, os adversários improvisam argumentos novos a cada duelo, de acordo com o ponto da jornada de Kleia
- 📊 **Coerência e Plateia**: vence quem zerar a Coerência do outro ou conquistar o público inteiro, e a plateia por perto fortalece ou enfraquece cada golpe
- 🗺️ **Exploração isométrica**: bairros de Atenas com relevo e uma névoa que se revela conforme Kleia anda
- 📖 **Compêndio de falácias**: cada falácia exposta entra num livro, com explicação e dica
- 🧭 **Modo assistido**: mostra qual é a resposta certa em cada rodada
- 🎭 **História com escolhas**: diálogos, cenas e decisões que mudam o caminho de Kleia até o julgamento na ágora
- 💾 **Saves locais**: três espaços de save guardados no próprio computador ou navegador
- 🎨 **Pixel art e trilha original**: paleta de 16 bits e música composta para o jogo

### 📸 Capturas de tela

| | |
|---|---|
| <img src="docs/images/title.png" width="100%"><br>Tela de título | <img src="docs/images/exploration.png" width="100%"><br>Exploração e diálogo na Ágora |
| <img src="docs/images/refute.png" width="100%"><br>REFUTAR: qual falácia o adversário cometeu? | <img src="docs/images/compendium.png" width="100%"><br>Compêndio de falácias |

<img src="docs/images/kerameikos.png" width="100%">
<p align="center"><em>O Cerâmico, bairro dos oleiros onde Kleia mora, com relevo em quatro níveis</em></p>

## 🎮 Como jogar

| Ação | Teclado | Mouse | Controle |
|---|---|---|---|
| Mover o cursor e navegar nos menus | `W` `A` `S` `D` ou setas | apontar | direcional ou analógico |
| Andar, conversar, desafiar, confirmar | `Enter` ou `Espaço` | botão esquerdo | A |
| Voltar e abrir a pausa | `Esc` | botão direito | B |

1. Comece um **Novo jogo** e escolha um espaço de save. O jogo salva sozinho depois de cada conversa e de cada duelo.
2. Ande pela oficina do pai e pelo Cerâmico. A névoa se abre conforme Kleia caminha.
3. Na Ágora, confirme sobre um adversário para desafiá-lo. A plateia se junta e o duelo começa.
4. Na sua vez, leia a fala. Se o erro está no raciocínio, use **REFUTAR** e aponte a falácia. Se a fala se apoia numa ideia falsa, use **MAIÊUTICA** e pergunte sobre a premissa fraca.
5. Vence quem zerar a Coerência do outro ou conquistar a Plateia inteira. Errar custa Coerência e a vez.

### 🤖 Falas inéditas com a OpenAI (opcional)

O jogo funciona inteiro sem internet, com um banco de argumentos escritos à mão. Com uma chave da OpenAI, os duelistas de bairro e as revanches do Thrasybios passam a falar argumentos gerados na hora, que levam em conta o ato, os duelos que Kleia já travou, o boato de impiedade e a escolha que ela fez diante de Damaris.

1. Abra **Opções** no menu principal ou na pausa.
2. Selecione **Chave OpenAI** e confirme. No Windows, copie a chave antes: o jogo a lê da área de transferência. No navegador, uma janela pede a chave.
3. Para apagar a chave, selecione a linha e aperte `←`.

A chave fica só no seu computador ou navegador, no banco local de opções, e vai direto para a API da OpenAI: não existe servidor intermediário e a chave nunca entra na build. O uso é cobrado na conta dona da chave. Cada fala gerada passa pelo mesmo validador das falas escritas à mão e precisa trazer exatamente a falácia e o tipo de resposta pedidos; quem decide acerto, dano e vitória continua sendo o motor do jogo. Se a rede falhar ou a chave for recusada, o duelo segue com as falas escritas à mão. O tutorial e o julgamento de rua continuam roteirizados.

## 📦 Instalação e Execução

### Para jogar

- **No navegador:** abra <https://matheusbonadio.github.io/greek-fight-tactics/>. Funciona no Chrome, Edge e Firefox de computador.
- **No Windows:** baixe o `GFT-windows-x64.zip` na página de [Releases](https://github.com/MatheusBonadio/greek-fight-tactics/releases), extraia e abra o `GFT.exe`. Requer Windows 10 ou 11 de 64 bits.

### Pré-requisitos para compilar

- Windows 10 ou 11 de 64 bits
- PowerShell 7
- Git com Git LFS
- Unity CLI `1.0.0-beta.8` e Unity Editor `6000.6.0f1`, com os módulos Web e Windows IL2CPP

### Clonar, testar e compilar

```powershell
# Clone o repositório (as imagens e os áudios vêm pelo Git LFS)
git lfs install
git clone https://github.com/MatheusBonadio/greek-fight-tactics.git
cd greek-fight-tactics

# Instale a Unity CLI e o editor na versão do projeto
& ([scriptblock]::Create((irm https://public-cdn.cloud.unity3d.com/hub/prod/cli/install.ps1))) -Target 1.0.0-beta.8
unity auth login
unity install 6000.6.0f1 -m webgl windows-il2cpp

# Rode os testes automatizados (EditMode e PlayMode)
./tools/test.ps1 -Mode All

# Gere o executável em Build/WindowsRelease/GFT.exe
./tools/build.ps1 -BuildProfile "Windows Release"

# Gere a versão para navegador em Build/Web
./tools/build.ps1 -BuildProfile Web
```

### Rodar localmente

- **Windows:** abra `Build/WindowsRelease/GFT.exe`.
- **Navegador:** a build Web precisa de um servidor HTTP, porque o navegador não carrega WebAssembly de `file://`. Na pasta do projeto, rode `python -m http.server 8000 --directory Build/Web` e abra <http://localhost:8000>.
- **No Editor:** abra o projeto no Unity `6000.6.0f1` e dê Play na cena `Assets/_Game/Scenes/MainMenu.unity`.

### Publicar

`./tools/publish-web.ps1` varre a build Web atrás de chaves da OpenAI (`tools/scan-secrets.ps1`) e a publica no branch `gh-pages`, que o GitHub Pages serve.

## 🧱 Arquitetura

O código fica em `Assets/_Game/Code`, dividido em seis camadas com dependência num sentido só. Cada uma é um Assembly Definition:

```
Game.UI ─┬─▶ Game.Battle ─────────────▶ Game.Grid ──▶ Game.Core
         │                                  ▲             ▲
         └─▶ Game.Net ──▶ Game.Content ─────┴─────────────┘
```

| Camada | O que faz |
|---|---|
| `Game.Core` | Tipos e regras puras: argumento, validador, flags da história, opções |
| `Game.Grid` | Grade isométrica, caminhos, névoa, altura do terreno, plateia do duelo |
| `Game.Battle` | Resolver do duelo, estado e IA do adversário, sem depender da Unity |
| `Game.Content` | ScriptableObjects gerados a partir dos JSON de `Assets/_Game/Data/Source` |
| `Game.Net` | Saves em SQLite, banco de argumentos escritos à mão e cliente da OpenAI |
| `Game.UI` | Cenas, menus, HUD, câmera e input |

### Onde estão as lógicas mais complexas

| Arquivo | O que resolve |
|---|---|
| [`Battle/BattleResolver.cs`](Assets/_Game/Code/Battle/BattleResolver.cs) | Julga cada jogada sem alterar nada e devolve um `Outcome`; só `BattleState.Apply` muda o estado, então mil duelos rodam em teste a partir de uma seed |
| [`Battle/AnswerRule.cs`](Assets/_Game/Code/Battle/AnswerRule.cs) | Decide se uma fala se responde com REFUTAR (erro no raciocínio) ou com MAIÊUTICA (premissa falsa) |
| [`Battle/MoraleRule.cs`](Assets/_Game/Code/Battle/MoraleRule.cs) | Soma ou tira dano conforme a plateia perto de quem golpeia |
| [`Battle/OpponentBrain.cs`](Assets/_Game/Code/Battle/OpponentBrain.cs) | IA do adversário: pontua mover, argumentar e conceder |
| [`Grid/PathFinder.cs`](Assets/_Game/Code/Grid/PathFinder.cs) | A* na grade isométrica, com degraus de altura e penhascos intransponíveis |
| [`Grid/TerrainSorting.cs`](Assets/_Game/Code/Grid/TerrainSorting.cs) | Ordem de desenho isométrica com quatro níveis de altura, o bug mais caro desse tipo de jogo |
| [`Grid/DuelCrowdPlanner.cs`](Assets/_Game/Code/Grid/DuelCrowdPlanner.cs) | Escolhe, com seed, onde a plateia de cada duelo se posiciona em volta da arena |
| [`Net/GeneratedArgumentSource.cs`](Assets/_Game/Code/Net/GeneratedArgumentSource.cs) | Pede falas à OpenAI antes de serem necessárias e cai no banco escrito à mão quando não há fala pronta |
| [`Net/OpenAiArgumentPrompt.cs`](Assets/_Game/Code/Net/OpenAiArgumentPrompt.cs) | Monta o pedido com a persona do adversário, a jornada de Kleia e um JSON Schema que fixa a falácia e o tipo de resposta |
| [`Net/SaveDatabase.cs`](Assets/_Game/Code/Net/SaveDatabase.cs) | Banco SQLite dos saves, com esquema versionado e migração dos saves antigos em JSON |

O projeto segue uma convenção de nomes expressivos no lugar de comentários: quando um valor precisa de explicação, ele vira uma constante nomeada, e quando um bloco precisa, vira um método com nome. A explicação de cada regra está no [CLAUDE.md](CLAUDE.md) e nos testes, que descrevem o comportamento em frases (`SimulatedDuels_OnlyTheRightAnswerToEachArgumentWinsReliably`, por exemplo).

### Tecnologias

- **Unity 6.6** (`6000.6.0f1`) com URP 2D, Tilemap, Cinemachine, Timeline, Input System, uGUI e TextMesh Pro
- **C#** em todo o jogo; **Python 3** com Pillow nas ferramentas de arte e áudio (`tools/`)
- **SQLite** pelo pacote SQLite-net, **Newtonsoft.Json**, **OpenAI Chat Completions** com saída estruturada
- **Unity CLI** para testes e builds, e **GitHub Actions** para a integração contínua

O guia técnico completo está em [docs/DEVELOPMENT.md](docs/DEVELOPMENT.md), a história e as regras em [docs/GDD.md](docs/GDD.md), a arquitetura do código em [CLAUDE.md](CLAUDE.md) e o roteiro da apresentação em [docs/APRESENTACAO.md](docs/APRESENTACAO.md).

## 👥 Equipe

- **Matheus Bonadio** (840474): arte e game design
- **Victor Vicentini** (840763): música e efeitos sonoros

## 📄 Licença

Este projeto ainda não tem uma licença definida. As fontes e bibliotecas de terceiros seguem as próprias licenças: Ark Pixel Font e Liberation Sans (SIL Open Font License 1.1), Newtonsoft.Json, SQLite-net e SQLite3 Multiple Ciphers (MIT) e os pacotes da Unity (Unity Companion License).
