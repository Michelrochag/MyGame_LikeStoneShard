# MyGame_LikeStoneShard - RPG Tático 2D

Este projeto é um RPG tático 2D desenvolvido no Unity 6.0 LTS, inspirado na profundidade e mecânicas de jogos como *Stoneshard*. O foco atual está na implementação de um sistema de movimento baseado em grid (1x1) e um gerenciador de turnos reativo.

## Estrutura do Projeto

A organização das pastas segue as melhores práticas para escalabilidade:

- **Assets/Scripts/**: Lógica do jogo dividida por módulos (Player, Enemies, Managers).
- **Assets/Prefabs/**: Objetos reutilizáveis para personagens e ambiente.
- **Assets/Documentation/**: Documentos estratégicos, roadmaps e guias técnicos.

## Análise Técnica dos Scripts Atuais

### 1. PlayerController.cs
- **O que está bom**: O uso de `targetGridPos` para evitar desalinhamento é excelente. A animação de pulo via `Coroutine` com `Mathf.Sin` dá um "suco" (juice) visual muito bom ao jogo.
- **Pontos de Melhoria**:
    - **Input Hardcoded**: As teclas estão fixas no código. No futuro, usar o *Unity Input System* permitirá remapeamento de teclas.
    - **Dependência do TurnManager**: O Player chama o `TurnManager` diretamente. Para um código mais limpo, poderíamos usar um sistema de eventos (C# Events).
    - **Colisão**: O `OverlapCircle` funciona, mas para um jogo de grid puro, checar diretamente uma matriz de dados ou usar `Physics2D.Raycast` pode ser mais preciso.

### 2. EnemyController.cs
- **O que está bom**: A IA básica de perseguição já está funcional, decidindo entre movimento horizontal e vertical.
- **Pontos de Melhoria**:
    - **Falta de Verificação de Colisão**: Diferente do Player, o inimigo não checa se há uma parede ou outro inimigo antes de mover. Isso pode fazer com que ele "atravesse" obstáculos.
    - **Busca por Tag**: `GameObject.FindGameObjectWithTag("Player")` é pesado se chamado toda hora. O ideal é que o inimigo receba a referência do Player uma única vez ou via um sistema de registro.

### 3. TurnManager.cs
- **O que está bom**: O padrão Singleton (`Instance`) facilita o acesso. A lista de inimigos permite gerenciar múltiplos oponentes de uma vez.
- **Pontos de Melhoria**:
    - **Turnos Simultâneos**: Atualmente, todos os inimigos movem ao mesmo tempo. Em *Stoneshard*, as ações costumam ter uma leve sequência ou processamento que pode ser expandido para incluir iniciativa.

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
