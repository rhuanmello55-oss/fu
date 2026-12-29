# FutPro Mobile — Especificações de Produção das Animações P0

Status: especificação documental. Nenhum asset, script, cena, Avatar, controller ou prefab foi alterado.

## 1. Base técnica obrigatória

As lacunas abaixo foram confirmadas pela [auditoria técnica independente](Chapter1_IndependentTechnicalAudit.md), pelo inventário dos 16 FBXs e pelos planos P0 anteriores. `Strike Foward Jog.fbx` permanece apenas como jog/run provisório; `Run_sprint_Humanoid_Test.fbx` permanece reprovado por deformação de pernas e não será considerado cobertura válida.

Todos os novos clips devem:

- usar o mesmo esqueleto Humanoid de produção do personagem de destino, com Avatar validado;
- ser entregues em FBX, com um clip de ação claramente identificado;
- usar 30 FPS como padrão do lote (60 FPS somente se a produção justificar e o lote inteiro for padronizado);
- manter escala, orientação frontal, altura e proporções do rig de produção;
- permanecer in-place enquanto a simulação controlar a posição mundial (`Root Motion` desativado no runtime);
- documentar explicitamente qualquer curva de root existente;
- não depender de Animation Events embutidos para ser compreendido no laboratório;
- ser validado no Chapter 1 Animation Lab antes de qualquer integração.

## 2. Convenção de nomes

Formato: `Player_<Ação>_<Direção>.fbx` para jogadores e `Goalkeeper_<Ação>_<Direção>.fbx` para goleiros. O nome deve descrever o movimento real, não a biblioteca de origem.

## 3. Especificações individuais

### Prioridade máxima: Walk, Run e Sprint

| Movimento / FBX padronizado | Pose inicial e final | Corpo, braços e pés | Duração / FPS | Loop e transições | Root Motion | Aprovação visual |
|---|---|---|---|---|---|---|
| **Walk Forward** — `Player_Walk_Forward.fbx` | Pose neutra de locomoção; final retorna à mesma fase de passada | Passada curta e estável, tronco ereto com leve balanço, braços opostos às pernas; pé de apoio planta antes da transferência | 0,90–1,10 s; 30 FPS | Loop fechado; entra de Idle e sai para Walk/Run sem salto | In-place; qualquer deslocamento de root deve ser removido ou documentado | Ciclo fecha sem salto de quadril, sem pé deslizando no apoio e com velocidade visual baixa consistente |
| **Run Forward** — `Player_Run_Forward.fbx` | Pose de corrida pronta para receber aceleração; final na mesma fase de passada | Inclinação leve à frente, passada maior que Walk, braços ativos e cotovelos controlados; pés aterrissam alinhados ao vetor | 0,65–0,85 s; 30 FPS | Loop fechado; transição Walk↔Run e entrada/saída de aceleração | In-place | Distinguível de Jog; contato dos pés consistente, tronco não oscila e não há cruzamento de pernas |
| **Sprint Forward** — `Player_Sprint_Forward.fbx` | Pose inicial agressiva de corrida; final em fase compatível com o loop | Inclinação e extensão maiores, braços vigorosos, recuperação alta dos calcanhares, joelhos sem colapso medial; passada alinhada | 0,50–0,70 s; 30 FPS | Loop fechado; Start/Acceleration entram no primeiro apoio e Deceleration/Stop saem em apoio estável | In-place; não reutilizar nem promover `Run_sprint_Humanoid_Test.fbx` | Comparação no Player sem deformação em X, mapeamento Humanoid correto, pés sem sliding e velocidade visual claramente superior ao Run |

### Partidas, transições e direção

| Movimento / FBX padronizado | Pose inicial e final | Corpo, braços e pés | Duração / FPS | Loop e transições | Root Motion | Aprovação visual |
|---|---|---|---|---|---|---|
| **Start Running** — `Player_Run_Start.fbx` | Começa em Idle/apoio parado; termina na fase de entrada do Run | Primeiro passo decisivo, inclinação progressiva, braços entram no ritmo, pé de impulso não desliza | 0,30–0,45 s; 30 FPS | One-shot; Idle→Start→Run, também compatível com Sprint após aceleração | In-place | Sem reinício de perna, sem salto de quadril e final com fase compatível ao ciclo escolhido |
| **Stop Running** — `Player_Run_Stop.fbx` | Começa em Run; termina em Idle estável com centro de massa controlado | Passos de frenagem, tronco sobe gradualmente, braços estabilizam, último apoio não atravessa o chão | 0,35–0,55 s; 30 FPS | One-shot; Run/Sprint→Stop→Idle ou direção oposta | In-place | Distância de parada coerente, sem escorregamento visível e sem pose final quebrada |
| **Acceleration** — `Player_Run_Acceleration.fbx` | Começa em Walk/Run lento; termina na fase do Run ou Sprint alvo | Aumento progressivo de amplitude e frequência, inclinação diminui ao estabilizar, braços acompanham a aceleração | 0,45–0,70 s; 30 FPS | One-shot ou segmento de blend; deve ter saída para Run e Sprint | In-place | Não há salto de velocidade, apoio mantém contato e o último frame combina com o ciclo de destino |
| **Deceleration** — `Player_Run_Deceleration.fbx` | Começa em Run/Sprint; termina em Walk ou Idle conforme variante | Passadas encurtam, tronco retorna à vertical, braços desaceleram, centro de massa permanece sobre o apoio | 0,45–0,70 s; 30 FPS | One-shot; saída explícita para Walk/Idle | In-place | Desaceleração progressiva, sem foot sliding e sem parada instantânea artificial |
| **Strafe Left** — `Player_Strafe_Left.fbx` | Corpo inicia orientado ao alvo, pé externo pronto; final na mesma orientação | Deslocamento lateral real, quadril e ombros controlados, braços equilibram; pés não cruzam salvo se especificado | 0,55–0,80 s; 30 FPS | Loop fechado; entrada/saída com locomotion lateral | In-place | Movimento lateral direto, vetor corporal coerente, sem diagonal involuntária ou cruzamento de pernas |
| **Strafe Right** — `Player_Strafe_Right.fbx` | Espelho funcional de Strafe Left, não simples cópia sem validação | Mesmo padrão de apoio e tronco; lateralidade deve ser observável | 0,55–0,80 s; 30 FPS | Loop fechado; compatível com mudança de lado | In-place | Simetria de qualidade com Left, sem deslize e sem virar o corpo indevidamente |
| **Backpedal** — `Player_Backpedal.fbx` | Começa orientado à frente; termina na mesma orientação | Recuo direto, centro de massa baixo, passos para trás visíveis, braços equilibram; não deve ser diagonal | 0,60–0,90 s; 30 FPS | Loop fechado; transições com Stop e Direction Change | In-place | Deslocamento posterior direto, cabeça/tronco preservam orientação e pés não cruzam |
| **Turn Left** — `Player_Turn_Left.fbx` | Entra em apoio preparatório; termina alinhado ao novo vetor à esquerda | Apoio definido, rotação conduzida pelo quadril/tronco, braços compensam; pé pivô não desliza | 0,45–0,65 s; 30 FPS | One-shot; compatível com Walk/Run/Backpedal | In-place | Ângulo controlado, pé pivô estável, final já pronto para o ciclo de saída |
| **Turn Right** — `Player_Turn_Right.fbx` | Espelho funcional de Turn Left | Mesma qualidade de apoio e rotação no lado direito | 0,45–0,65 s; 30 FPS | One-shot; mesmas transições do lado esquerdo | In-place | Sem salto de orientação, sem inversão de pernas e com saída simétrica |
| **Direction Change** — `Player_Direction_Change.fbx` | Começa em locomotion num vetor; termina em vetor 45° ou 90° distinto | Freada e novo impulso legíveis, tronco inclina para a nova direção, braços e pés acompanham a mudança | 0,55–0,85 s; 30 FPS | One-shot com variantes 45° e 90°; saída para Walk/Run/Sprint | In-place | Mudança não parece teleporte, apoio e centro de massa explicam a curva, sem foot sliding excessivo |

### Goleiro P0

| Movimento / FBX padronizado | Pose inicial e final | Corpo, braços e pés | Duração / FPS | Loop e transições | Root Motion | Aprovação visual |
|---|---|---|---|---|---|---|
| **Low Goalkeeper Save** — `Goalkeeper_Low_Save.fbx` | Começa em stance de goleiro; termina em contato baixo e pose de segurança/rebote | Deslocamento lateral/baixo, mãos orientadas à bola, quadril e ombros protegem o gol; pernas não cruzam artificialmente | 0,75–1,20 s; 30 FPS | One-shot; Goalkeeper Idle/Positioning→Low Save→Catch, Parry ou Recovery | In-place; deslocamento deve vir do goleiro simulado | Alcance e direção correspondem à bola, contato visual claro, aterrissagem estável e sem deformação |
| **Goalkeeper Recovery After Dive** — `Goalkeeper_Recovery_After_Dive.fbx` | Começa na pose final real de um Dive; termina em ajoelhado/stance e depois pronto para Positioning | Usa braços para apoiar, quadril gira com controle, pés recuperam sem atravessar o chão; não é `Standing Up.fbx` genérico | 0,90–1,50 s; 30 FPS | One-shot; Dive/Save/Parry→Recovery→Goalkeeper Idle/Positioning | In-place | Continuidade com pelo menos duas direções de mergulho, sem levantar instantaneamente e sem salto de escala |

## 4. Requisitos de produção do rig

### 4.1 Proporções e orientação

- Usar como referência o `Player.prefab` para jogadores e o `Goalkeeper.prefab` para goleiros.
- O FBX deve abrir no Unity com `Animation Type = Humanoid`, Avatar válido e todos os ossos humanos essenciais mapeados: Hips, UpperLeg L/R, LowerLeg L/R, Foot L/R e Toes L/R.
- A frente do personagem deve ser consistente com o Player; não corrigir diferenças apenas com rotação no runtime.
- A unidade de altura, escala do root e posição dos pés no chão devem coincidir com o prefab de destino.
- T-Pose deve ser validada no Avatar Configuration antes de exportar o lote.

### 4.2 Root e deslocamento

O jogo controla a posição mundial. Portanto, a produção deve preferir clips in-place, com o deslocamento representado pelo ciclo corporal. Se o DCC gerar curvas de root, elas devem ser removidas de maneira não destrutiva no arquivo de produção ou claramente documentadas para configuração de importação; não serão aplicadas silenciosamente como Root Motion.

### 4.3 Poses de transição

Cada clip deve incluir uma ficha com: pose inicial, pose final, pé de apoio, direção do tronco, velocidade alvo e destino de transição. O frame de entrada precisa ser compatível com o clip anterior; o frame de saída precisa ser compatível com o próximo estado. A pose visual não pode depender de uma correção artificial nos ossos do Player.

## 5. Critérios comuns de aprovação

Um clip só é aceito quando cumprir todos os itens:

1. Avatar Humanoid válido e compatível com o prefab de destino.
2. Proporção, escala, orientação e T-Pose coerentes.
3. Ação real corresponde ao nome e à especificação.
4. Pés permanecem plantados durante os apoios e não deslizam além do limite visual definido no laboratório.
5. Sem pernas cruzadas, deformação, inversão esquerda/direita ou colapso de joelho.
6. Root Motion não altera a posição mundial em runtime.
7. Loop fecha sem salto perceptível quando aplicável.
8. One-shot possui início, contato/ação e recuperação legíveis.
9. Transições com Idle e locomoção foram observadas no Unity Editor.
10. A reprodução foi comparada lado a lado com `Soccer Idle.fbx` e `Strike Foward Jog.fbx`.
11. O clip foi testado no personagem Humanoid real, não apenas no rig de origem.
12. A origem, licença e nome final foram registrados antes de integração.

Um clip que falhe em qualquer item permanece **reprovado**, **provisório** ou **pendente**; não deve ser promovido por conveniência.

## 6. Ordem recomendada de execução

### Lote 1 — base de velocidade

1. `Player_Walk_Forward.fbx`
2. `Player_Run_Forward.fbx`
3. `Player_Sprint_Forward.fbx`

Walk, Run e Sprint devem ser produzidos com o mesmo rig, estilo, escala, orientação e método de contato. O Sprint atual reprovado não deve ser usado como base sem resolver o retargeting comprovadamente.

### Lote 2 — entradas e saídas

4. `Player_Run_Start.fbx`
5. `Player_Run_Stop.fbx`
6. `Player_Run_Acceleration.fbx`
7. `Player_Run_Deceleration.fbx`

Validar esses clips imediatamente contra os três ciclos do Lote 1; a aprovação depende da continuidade entre estados.

### Lote 3 — direção

8. `Player_Strafe_Left.fbx`
9. `Player_Strafe_Right.fbx`
10. `Player_Backpedal.fbx`
11. `Player_Turn_Left.fbx`
12. `Player_Turn_Right.fbx`
13. `Player_Direction_Change.fbx`

### Lote 4 — goleiro

14. `Goalkeeper_Low_Save.fbx`
15. `Goalkeeper_Recovery_After_Dive.fbx`

### Gate final do lote P0

Depois dos 15 clips, executar inventário técnico, validação visual no laboratório, comparação de transições, revisão de pés/root e registro de evidência. Só depois de aprovação explícita o lote pode ser considerado pronto para futura integração; nenhum arquivo deve ser integrado nesta etapa.
