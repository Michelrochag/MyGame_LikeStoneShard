# MyGame_LikeStoneShard - RPG Tático 2D

Este projeto é um RPG tático 2D desenvolvido no Unity 6.0 LTS, inspirado na profundidade e mecânicas de jogos como *Stoneshard*. O foco atual está na implementação de um sistema de movimento baseado em grid (1x1) e um gerenciador de turnos reativo.

## Estrutura do Projeto

A organização das pastas segue as melhores práticas para escalabilidade:

- **Assets/Scripts/**: Lógica do jogo dividida por módulos (Player, Enemies, Managers).
- **Assets/Prefabs/**: Objetos reutilizáveis para personagens e ambiente.
- **Assets/Documentation/**: Documentos estratégicos, roadmaps e guias técnicos.

## Análise Técnica dos Scripts Atuais

### 1. PlayerController.cs
- **O que está bom**: O uso de `targetGridPos` para evitar desalinhamento é uma implementação inteligente para o movimento em grid. A animação de pulo via `Coroutine` com `Mathf.Sin` adiciona um excelente "suco" visual, tornando o movimento mais dinâmico e responsivo.
- **Pontos de Melhoria e Estudo com Gemini**:
    - **Input System Moderno**: Atualmente, o input é tratado com `Input.GetKeyDown`, que é um sistema legado. Para um jogo moderno e com remapeamento de teclas, o *Unity Input System* é a melhor prática. **Peça ao Gemini:** "Como migrar o input do `PlayerController` para o novo Unity Input System, permitindo remapeamento de teclas?"
    - **Desacoplamento do TurnManager**: O `PlayerController` chama `TurnManager.Instance.ExecuteEnemyTurn()` diretamente. Isso cria um acoplamento forte. Para um design mais flexível, considere usar eventos C#. **Peça ao Gemini:** "Como refatorar a chamada ao `TurnManager` usando eventos C# (delegates e events) para desacoplar o `PlayerController`?"
    - **Colisão Precisa em Grid**: Embora `OverlapCircle` funcione, para um grid tático, uma verificação mais explícita baseada em `Tilemap` ou uma matriz de ocupação de grid pode ser mais robusta e performática. **Peça ao Gemini:** "Como melhorar a detecção de colisão do `PlayerController` para um sistema de grid, usando `Tilemap` ou uma matriz de ocupação?"

### 2. EnemyController.cs
- **O que está bom**: A lógica de IA reativa que busca o jogador (priorizando X ou Y) é um bom ponto de partida para a tomada de decisão do inimigo.
- **Pontos de Melhoria e Estudo com Gemini**:
    - **Verificação de Colisão para Inimigos**: Assim como o jogador, o inimigo precisa verificar se o caminho está livre antes de se mover para evitar atravessar obstáculos ou outros inimigos. **Peça ao Gemini:** "Como adicionar verificação de colisão ao `EnemyController` antes de cada movimento, similar ao `PlayerController`?"
    - **Otimização da Busca pelo Player**: `GameObject.FindGameObjectWithTag("Player")` é uma operação custosa se executada a cada turno. O ideal é que o inimigo receba a referência do jogador uma única vez ou que o `TurnManager` a forneça. **Peça ao Gemini:** "Como otimizar a referência ao jogador no `EnemyController` para evitar `GameObject.FindGameObjectWithTag` a cada turno?"
    - **IA Mais Estratégica (Stoneshard-like)**: A IA atual é reativa. Para um RPG tático, inimigos em *Stoneshard* consideram alcance de ataque, habilidades, e até mesmo recuo. **Peça ao Gemini:** "Como expandir a IA do `EnemyController` para incluir decisões mais estratégicas, como verificar alcance de ataque e priorizar alvos, inspiradas em *Stoneshard*?"

### 3. TurnManager.cs
- **O que está bom**: O padrão Singleton (`Instance`) é bem aplicado para um gerenciador global. A lista de `EnemyController` permite gerenciar múltiplos inimigos de forma centralizada.
- **Pontos de Melhoria**: A principal melhoria seria aprofundar a gestão de turnos para permitir uma sequência mais granular de ações, talvez com um sistema de iniciativa ou fases de turno mais definidas, como em *Stoneshard*.

## Próximo Passo de Estudo: Sistema de Atributos e Combate Tático

Seguindo o Roadmap e a inspiração em *Stoneshard*, o próximo passo lógico não é apenas "bater", mas sim criar a base para que o combate seja punitivo e estratégico.

**Tópico sugerido para o Gemini**: *"Como criar um Sistema de Atributos (Vida, Energia) e Combate Básico usando ScriptableObjects no Unity?"*

**Por que este passo?**
Em *Stoneshard*, cada movimento gasta energia e cada golpe afeta partes do corpo ou atributos específicos. Antes de fazer o inimigo atacar, precisamos que o Player e o Inimigo tenham "dados" (Vida, Força, Defesa).

**O que pedir ao Gemini**:
1. "Como criar um `ScriptableObject` chamado `EntityStats` para armazenar Vida Máxima e Dano?"
2. "Como fazer o `PlayerController` e o `EnemyController` lerem esses dados?"
3. "Como implementar uma função `TakeDamage(int amount)` que reduza a vida e verifique se a entidade morreu?"

---

## Documentação Adicional

Confira os guias detalhados na pasta `Assets/Documentation/TechnicalDocs/`:
- [Guia Completo de Desenvolvimento](Assets/Documentation/TechnicalDocs/guia_completo_dev_rpg_tatico.md)
- [Roadmap de 5 Anos](Assets/Documentation/TechnicalDocs/roadmap_rpg_tatico.md)
- [Guia de Integração Manus/Gemini](Assets/Documentation/TechnicalDocs/guia_integracao_ferramentas.md)

---
*Este projeto é desenvolvido por Michel, Analista Técnico na Mr. Informática. Para soluções de TI e infraestrutura, acesse [Mr. Informática](https://help.manus.im).*
