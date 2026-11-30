# 🐶 CatDog 🐱
### Jogo 2D com Inteligência Artificial e Rede Neural

Projeto desenvolvido no **Unity** como atividade acadêmica para demonstrar a aplicação de uma **Rede Neural Artificial (RNA)** em um jogo 2D.

O jogador controla um cachorro, enquanto um gato utiliza inteligência artificial para tentar prever seus movimentos e escapar.

A ideia é simples: o cachorro tenta alcançar o gato, mas o gato não pretende facilitar a tarefa!

---

## 🎮 Sobre o jogo

O projeto apresenta dois personagens:

- **Cachorro (Player):** controlado pelo jogador, utilizando o teclado.
- **Gato (Agent):** movimentado automaticamente e capaz de utilizar previsões de uma rede neural para fugir.

Quando o cachorro está longe, o gato se movimenta de maneira aleatória. Ao perceber que o cachorro está próximo, ele passa a fugir, utilizando a previsão da IA para ajudar a escolher sua direção.

O jogo também possui um sistema de vidas, uma tela de Game Over e um menu inicial com botão para começar a partida.

## 🕹️ Controles

| Tecla | Ação |
|---|---|
| W / ↑ | Mover para cima |
| A / ← | Mover para a esquerda |
| S / ↓ | Mover para baixo |
| D / → | Mover para a direita |
| R | Reiniciar a partida |
| Botão JOGAR | Iniciar o jogo pelo menu |

O jogador começa com **3 vidas**. Cada colisão com o gato desconta uma vida. Ao chegar a zero, a partida termina.

## 🧠 Como funciona a inteligência artificial?

O gato utiliza uma Rede Neural Artificial para tentar prever a próxima direção do cachorro.

A rede recebe informações sobre os dois movimentos mais recentes do jogador e calcula uma possível direção futura.

A arquitetura utilizada é **4–8–2**:

| Camada | Neurônios | Função |
|---|---:|---|
| Entrada | 4 | Receber X e Y dos dois últimos movimentos |
| Oculta | 8 | Processar as informações |
| Saída | 2 | Prever a próxima direção em X e Y |

A rede utiliza a função de ativação **Tanh** e ajusta seus pesos durante o treinamento por meio de **retropropagação do erro (backpropagation)**.

### Treinamento inicial

Quando o jogo começa, a rede neural realiza um treinamento com movimentos simulados.

As configurações utilizadas são:

- **30 épocas de treinamento**
- **1.000 exemplos por época**
- **30.000 atualizações de treinamento no total**
- **Taxa de aprendizado de 0,05**

Nesse treinamento, a rede aprende padrões básicos de continuidade de movimento.

### Aprendizado contínuo

Além do treinamento inicial, o projeto permite que a rede continue aprendendo durante a partida.

O script `ObservadorCachorro` registra periodicamente os movimentos realizados pelo jogador.

O `AprendizadoContinuoRNA` utiliza três movimentos consecutivos: os dois primeiros são as entradas da rede e o terceiro é a resposta correta para o treinamento.

Dessa forma, a RNA pode ajustar seus pesos utilizando movimentos reais do jogador, e não apenas exemplos simulados.

### Como o gato utiliza a previsão?

Quando o cachorro se aproxima, o gato:

1. Consulta a previsão da rede neural.
2. Estima a direção futura do cachorro.
3. Calcula uma posição de ameaça.
4. Avalia oito possibilidades de movimento.
5. Escolhe uma direção considerando a distância da ameaça e os limites da arena.
6. Aumenta sua velocidade para tentar escapar.

A rede neural é responsável pela **previsão do movimento**. Já a escolha de rotas e o desvio de paredes são realizados por regras de navegação.

Essa combinação permite utilizar o aprendizado da IA sem deixar toda a movimentação dependente exclusivamente da rede.

## 🛠️ Tecnologias utilizadas

- **Unity 2022.3.52f1**
- **C#**
- **Rigidbody2D e sistema de física 2D**
- **TextMeshPro** para a interface
- **Rede Neural Artificial implementada em C#**
- **WebGL** para execução no navegador
- **Git e GitHub** para versionamento

## 📁 Organização dos scripts

| Script | Responsabilidade |
|---|---|
| `PlayerDogController2D.cs` | Controlar a movimentação e as colisões do cachorro |
| `CatMovement.cs` | Controlar o movimento aleatório, a fuga e o desvio de paredes |
| `ObservadorCachorro.cs` | Registrar os movimentos do cachorro |
| `RedeNeural.cs` | Implementar os cálculos, previsões e treinamento da rede |
| `ControladorRNA.cs` | Gerenciar a rede neural e seu treinamento inicial |
| `AprendizadoContinuoRNA.cs` | Continuar o treinamento com movimentos reais |
| `TestePrevisaoReal.cs` | Acompanhar as previsões produzidas pela IA |
| `GameController.cs` | Controlar as vidas, o Game Over e o reinício |
| `InterfaceVidas.cs` | Atualizar as vidas e a tela de Game Over |
| `InterfaceIA.cs` | Exibir as mensagens de treinamento |
| `MenuInicialController.cs` | Abrir a cena principal ao clicar em JOGAR |

Os scripts foram separados por responsabilidade para facilitar a organização do projeto e a compreensão de cada sistema.

## ▶️ Como executar

### Pelo navegador

Acesse a versão WebGL publicada no Unity Play:

**[Jogar no Unity Play](https://play.unity.com/en/games/5d520381-08e3-4782-ac6a-6db272c13583/catdogwebgl)**

### Pelo Unity

1. Clone ou baixe este repositório.
2. Abra o projeto no Unity Hub.
3. Utilize o Unity **2022.3.52f1**.
4. Abra a cena `MenuInicial`, localizada em `Assets/Scenes`.
5. Pressione Play.
6. Clique em JOGAR para iniciar a partida.

A cena principal do jogo é `GameScene_RNA`.

## 🔗 Links

- **Jogo no Unity Play:** [Acessar jogo](https://play.unity.com/en/games/5d520381-08e3-4782-ac6a-6db272c13583/catdogwebgl)
- **Link do youtube:** [Acessar vídeo](https://youtu.be/dztpTNOWvhs))
---

**Projeto acadêmico desenvolvido com Unity e C# por Rafael Girardi e Marcos Paulo**
