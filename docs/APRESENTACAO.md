# Apresentação: Greek Fight Tactics

Roteiro do vídeo de 5 minutos e preparação para as perguntas. Os tempos somam 5:00, com folga de 15 segundos no fim.

## Antes de gravar

- **Versão:** grave na versão publicada, em <https://matheusbonadio.github.io/greek-fight-tactics/>, no Chrome em tela cheia (botão ⛶ da página). O requisito é mostrar a versão final.
- **Save pronto:** deixe três saves feitos antes de gravar, um em cada espaço:
  1. **Espaço 1:** novo jogo, parado na oficina (para os primeiros passos e a névoa).
  2. **Espaço 2:** depois da lição do Menexeno, na Ágora, ao lado de um duelista de bairro ainda não enfrentado (Simo, na praça, é o mais visível).
  3. **Espaço 3:** o mesmo do espaço 2, para repetir a tomada se algo der errado.
- **Chave da OpenAI:** cole a chave nas Opções antes do trecho da IA, para não mostrar a chave na tela. A linha deve aparecer mascarada (`…wxyz`). Confira saldo na conta.
- **Modo assistido:** desligado. Ele pinta a resposta certa e tira a graça da demonstração.
- **Áudio:** grave a narração por cima do jogo com o volume da música em 30% a 40%.
- **Ferramenta:** OBS Studio, 1920×1080, 60 fps.

## Roteiro (5:00)

### 1. Pitch (0:00 a 0:50)

**Na tela:** tela de título, com o quadro animado e as nuvens.

> Atenas, 402 antes de Cristo. A Kleia tem dezessete anos, é filha de um oleiro e não pode votar, estudar na Academia nem se defender num tribunal. Mas ninguém proibiu uma garota de fazer uma pergunta.
>
> Greek Fight Tactics é um jogo de estratégia por turnos em que as batalhas se vencem com argumentos. Cada fala do adversário esconde um erro de raciocínio, e você ganha o debate apontando esse erro diante da plateia.
>
> É para quem gosta de tactics e para quem nunca pensou que lógica podia ser um jogo: estudantes, professores e curiosos de filosofia. Roda no navegador e no Windows, sem instalar nada e sem conta.

### 2. Escolhas de design (0:50 a 1:50)

**Na tela:** carregue o espaço 1. Ande alguns passos na oficina para a névoa se abrir, depois saia pela porta.

> Escolhemos o formato tactics porque ele já tem a linguagem que queríamos: grade, turnos, posição. Só trocamos a espada pela falácia.
>
> A arte segue as regras do Super Nintendo: paleta de 15 bits, no máximo 15 cores por sprite, câmera isométrica. O mapa tem relevo em quatro alturas, e a névoa se revela conforme a Kleia anda.
>
> A decisão mais importante foi separar o texto do julgamento. Cada fala traz uma etiqueta com a falácia e a premissa falsa, e quem decide acerto, dano e vitória é o motor do jogo, por regra. O jogador não digita: ele aponta. Por isso a resposta é sempre verificável, e cada fala tem exatamente uma resposta certa.

### 3. Gameplay: o duelo (1:50 a 3:40)

**Na tela:** carregue o espaço 2. Confirme sobre o duelista. Mostre a Kleia andando até ele, a câmera centralizando e a plateia chegando.

> Ao desafiar alguém, a câmera centraliza o duelo e a cidade se junta para assistir. Embaixo ficam as duas barras: Coerência, que é a integridade lógica de cada um, e Plateia, que é de que lado está a multidão.

**Na tela:** leia em voz alta a primeira fala do adversário. Se o erro está no raciocínio, abra REFUTAR e escolha a falácia. Mostre o ícone subindo sobre o adversário e a barra caindo.

> Se as premissas se sustentam e o erro está no raciocínio, a resposta é REFUTAR: escolho a falácia na lista. Acertei, ele perde Coerência e eu ganho a plateia. E a falácia entra no compêndio.

**Na tela:** na próxima fala com premissa falsa, use MAIÊUTICA e escolha a premissa.

> Se a fala se apoia numa ideia falsa, só a pergunta derruba: a maiêutica de Sócrates. Ela tira mais, mas custa três turnos. Responder com o tipo errado custa a vez e Coerência, então não dá para ganhar chutando.

**Na tela:** mostre o indicador `MORAL` no painel e, se der tempo, use CIRCULAR para se aproximar do público.

> A plateia perto de quem golpeia aumenta ou reduz o dano, então a posição na grade conta. Ganha quem zera a Coerência do outro ou conquista o público inteiro.

Termine o duelo, ou corte a gravação na vitória.

### 4. Falas inéditas com IA (3:40 a 4:30)

**Na tela:** pausa, Opções, mostre a linha **Chave OpenAI** mascarada. Volte e desafie outro duelista. Mostre a caixa de ajuda com "prepara um argumento inédito…" se ela aparecer.

> A novidade desta versão: nas Opções, o jogador pode colar a própria chave da OpenAI. Com ela, os adversários improvisam argumentos novos a cada duelo, de acordo com a personalidade de cada um e o ponto da jornada da Kleia: quantos debates ela já travou, o boato de impiedade, a escolha que ela fez.
>
> Mas a IA nunca decide nada. A fala gerada precisa trazer exatamente a falácia e o tipo de resposta que o jogo pediu, e passa pelo mesmo validador das falas escritas à mão. Se a rede cair ou a chave falhar, o duelo continua com as falas escritas por nós, sem esperar. E a chave fica só no computador do jogador: ela nunca entra no jogo publicado.

### 5. Fechamento (4:30 a 4:45)

**Na tela:** compêndio aberto, depois a página do jogo no GitHub Pages.

> O jogo está publicado no GitHub Pages, com o código, os testes automatizados e a documentação no repositório. Greek Fight Tactics: aqui, quem pergunta melhor vence.

## Preparação para as perguntas

**Por que Unity e não Godot ou um motor próprio?**
Tilemap isométrico, Cinemachine, Timeline e build Web prontos, e a suíte de testes roda em linha de comando. A versão ficou congelada (`6000.6.0f1`) para nada mudar perto da entrega.

**Como a IA não estraga o equilíbrio?**
Ela só escreve o texto e a etiqueta. O pedido fixa a falácia e o tipo de resposta, a resposta vem num JSON Schema estrito, e o jogo confere as duas coisas antes de usar a fala. Dano, acerto e vitória são do `BattleResolver`, igual para fala escrita à mão ou gerada. Fala fora do pedido é descartada.

**E se a OpenAI demorar?**
O jogo pede duas falas antes de precisar delas. Se nenhuma estiver pronta, o turno espera no máximo 15 segundos, com um aviso na tela, e então usa uma fala escrita à mão. Sem chave ou sem rede, não espera nada.

**A chave do jogador fica segura?**
Ela fica no banco SQLite local (no navegador, no IndexedDB), vai direto para a API da OpenAI e nunca aparece em mensagem de erro. A build não tem chave nenhuma, e o script `tools/scan-secrets.ps1` bloqueia a publicação se achar uma. Em computador compartilhado, o jogador pode apagar a chave nas Opções.

**Quanto custa jogar com IA?**
O modelo é o `gpt-4.1-mini`, com respostas de até 500 tokens. Cada fala custa uma fração de centavo de dólar, cobrada na conta dona da chave.

**Por que o tutorial e o julgamento de rua não usam IA?**
A lição do tutorial e as fases do julgamento dependem do texto exato: a fala da ânfora, a fase que só se responde com CONCEDER. Lá o texto escrito à mão é parte da regra.

**Como vocês testaram o equilíbrio?**
O resolver não depende da Unity, então os testes simulam duelos inteiros contra cada adversário. Jogar lendo cada fala vence mais de 90% das vezes; perguntar sobre tudo, refutar tudo ou chutar a premissa perdem a maioria. Uma partida completa também roda automatizada, do novo jogo ao fim do Ato I.

**O requisito pede código comentado. Por que quase não há comentários?**
A convenção do projeto troca comentário por nome: valor que precisa de explicação vira constante nomeada, bloco que precisa de explicação vira método com nome. Os testes descrevem o comportamento em frases, e o README tem uma tabela que aponta onde estão as lógicas mais complexas e o que cada uma resolve.

**Qual foi o maior desafio técnico?**
A ordenação de desenho isométrica com quatro níveis de altura: personagem atrás de coluna, sobre platô, subindo degrau. Resolvemos com um eixo de ordenação próprio, um tilemap por nível e deslocamentos fixos por camada, cobertos por testes. O segundo foi a câmera sem tremer o pixel.

**O que falta?**
O Ato II completo (Academia, Delfos e os paradoxos, que não têm falácia a apontar) e o Tribunal final com o medidor de 501 jurados, que já tem regras e testes. Parte da arte de personagens ainda é provisória.

**Quem fez o quê?**
Matheus Bonadio: arte e game design. Victor Vicentini: música e efeitos sonoros.
