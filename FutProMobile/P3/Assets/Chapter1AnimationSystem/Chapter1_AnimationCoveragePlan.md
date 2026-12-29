# FutPro Mobile — Chapter 1 Animation Coverage Plan

## Resumo executivo

O inventário atual tem 16 FBXs Humanoid válidos e cobre uma base jogável de idle, jog para frente, drible, recepção, passe, chute, cabeceio, tackle, ações básicas de goleiro e levantar do chão. Ele não cobre a locomoção direcional nem as variações de ações necessárias para um jogo de futebol profissional.

Ordem recomendada:

1. **P0 — partida funcional:** walk, jog/run coerente, sprint dedicado, aceleração/desaceleração, mudança de direção, passe curto, chute normal, recepção/first touch, tackle, goalkeeper positioning, catch, dive e recovery básico.
2. **P1 — qualidade:** strafe esquerdo/direito, backward, stop/start, shielding, close control, passe longo, through pass, cross, power shot, low/high save, parry e reposições variadas.
3. **P2 — variedade/polimento:** finesse/chip, turn variants, disputas aéreas variadas, falhas de goleiro, recoveries específicas, estilos de corrida e variações de finalização.

## Legenda de cobertura

- **Adequado:** há clip existente com ação compatível.
- **Provisório:** pode ser usado temporariamente, mas não representa a ação com precisão ou não tem variação necessária.
- **Ausente:** não há clip adequado entre os 16 FBXs auditados.
- Todos os clips existentes são Humanoid válidos a 30 FPS; nenhum possui Animation Event.

## 1. Matriz de movimentos

### Locomoção e mudança de direção

| Movimento | Prioridade | Cobertura atual | FBX utilizável | Plano |
|---|---:|---|---|---|
| Idle neutro | P0 | Adequado | `Soccer Idle.fbx` | Manter como base |
| Idle ofensivo | P1 | Adequado | `Offensive Idle.fbx` | Usar como variação contextual |
| Walk para frente | P0 | Ausente | Nenhum | Produzir walk dedicado |
| Jog para frente | P0 | Adequado | `Strike Foward Jog.fbx` | Manter; ajustar nome/estado |
| Run para frente | P0 | Provisório | `Strike Foward Jog.fbx` | Produzir run dedicado |
| Sprint | P0 | Ausente no conjunto principal | Nenhum | Produzir sprint dedicado |
| Strafe esquerda | P1 | Ausente | `Jog Strafe Right` externo não é esquerda | Produzir clip espelhado/dedicado |
| Strafe direita | P1 | Provisório | `Jog Strafe Right.fbx` externo | Validar e substituir por asset de produção |
| Movimento backward | P1 | Provisório | `Jog Backward Diagonal.fbx` externo | Produzir backward direto |
| Start running | P0 | Ausente | Nenhum | Produzir one-shot de saída |
| Stop running | P0 | Ausente | Nenhum | Produzir one-shot de frenagem |
| Aceleração | P0 | Ausente | Nenhum | Produzir 2–3 fases ou clip de entrada |
| Desaceleração | P0 | Ausente | Nenhum | Produzir 2–3 fases ou clip de saída |
| Turn left/right | P1 | Ausente | Nenhum | Produzir viradas com apoio coerente |
| Direction change | P0 | Ausente | Nenhum | Produzir mudança de 45°/90° |

### Drible e proteção da bola

| Movimento | Prioridade | Cobertura atual | FBX utilizável | Plano |
|---|---:|---|---|---|
| Dribble base | P0 | Adequado | `Dribble.fbx` | Manter; sincronizar bola externamente |
| Close control | P1 | Provisório | `Dribble.fbx` | Produzir controle curto dedicado |
| Shielding lateral | P1 | Ausente | Nenhum | Produzir proteção esquerda/direita |
| Shielding de costas | P1 | Ausente | Nenhum | Produzir proteção com contato |
| Dribble change of pace | P1 | Ausente | Nenhum | Produzir entrada/saída de aceleração |

### Domínio e recepção

| Movimento | Prioridade | Cobertura atual | FBX utilizável | Plano |
|---|---:|---|---|---|
| Ball reception | P0 | Adequado | `Receive Soccerball.fbx` | Manter como recepção geral |
| First touch curto | P0 | Provisório | `Receive Soccerball.fbx` | Produzir variações por direção |
| First touch longo | P1 | Ausente | Nenhum | Produzir toque com deslocamento |
| Controle com pé esquerdo/direito | P1 | Ausente | Nenhum | Produzir variantes laterais |
| Controle aéreo | P1 | Ausente | Nenhum | Produzir peito/coxa/pé |

### Passes

| Movimento | Prioridade | Cobertura atual | FBX utilizável | Plano |
|---|---:|---|---|---|
| Passe curto | P0 | Adequado | `Soccer Pass.fbx` | Manter como base |
| Passe curto de primeira | P1 | Ausente | Nenhum | Produzir one-touch |
| Passe longo | P1 | Ausente | Nenhum | Produzir gesto com preparação maior |
| Through pass | P1 | Ausente | Nenhum | Produzir passe vertical |
| Cruzamento | P1 | Ausente | Nenhum | Produzir cruzamento de pé dominante |
| Passe de primeira lateral | P2 | Ausente | Nenhum | Produzir para variedade |

### Chutes e finalizações

| Movimento | Prioridade | Cobertura atual | FBX utilizável | Plano |
|---|---:|---|---|---|
| Chute normal | P0 | Adequado | `Kick Soccerball.fbx` | Manter como base |
| Power shot | P1 | Ausente | Nenhum | Produzir preparação e follow-through fortes |
| Finesse shot | P1 | Ausente | Nenhum | Produzir gesto com curva/parte interna |
| Chip shot | P1 | Ausente | Nenhum | Produzir contato sob a bola |
| Finalização de primeira | P1 | Ausente | Nenhum | Produzir sem preparação longa |
| Chute esquerdo/direito | P1 | Ausente | Nenhum | Produzir variantes ou retarget validado |

### Cabeceios

| Movimento | Prioridade | Cobertura atual | FBX utilizável | Plano |
|---|---:|---|---|---|
| Cabeceio normal | P0 | Adequado | `Header Soccerball.fbx` | Manter |
| Cabeceio defensivo | P1 | Provisório | `Header Soccerball.fbx` | Produzir direção/postura defensiva |
| Cabeceio ofensivo | P1 | Provisório | `Header Soccerball.fbx` | Produzir ataque à bola |
| Cabeceio em salto | P1 | Ausente | Nenhum | Produzir salto e aterrissagem |

### Desarmes, disputas e quedas

| Movimento | Prioridade | Cobertura atual | FBX utilizável | Plano |
|---|---:|---|---|---|
| Tackle/carrinho | P0 | Adequado | `Soccer Tackle.fbx` | Manter; criar recuperação |
| Desarme em pé | P1 | Ausente | Nenhum | Produzir poke/block tackle |
| Disputa ombro a ombro | P1 | Ausente | Nenhum | Produzir contato corporal |
| Queda para frente/lado | P1 | Ausente | Nenhum | Produzir quedas controladas |
| Levantar do chão | P0 | Adequado provisório | `Standing Up.fbx` | Manter como recovery genérico |
| Recovery após tackle | P1 | Ausente | Nenhum | Produzir recuperação específica |

### Goleiro

| Movimento | Prioridade | Cobertura atual | FBX utilizável | Plano |
|---|---:|---|---|---|
| Idle de goleiro | P0 | Adequado | `Goalkeeper Idle.fbx` | Manter |
| Positioning | P0 | Provisório | `Goalkeeper Idle.fbx` | Produzir microajustes posicionais |
| Sidestep | P0 | Adequado | `Goalkeeper Sidestep.fbx` | Validar repetição do ciclo curto |
| Catch/encaixe | P0 | Adequado | `Goalkeeper Catch.fbx` | Manter |
| Low save | P0 | Ausente | Nenhum | Produzir mergulho baixo |
| High save | P1 | Ausente | Nenhum | Produzir defesa alta |
| Dive | P0 | Adequado | `Goalkeeper Diving Save.fbx` | Manter |
| Parry/espalmar | P1 | Ausente | Nenhum | Produzir desvio sem encaixe |
| Body block | P1 | Adequado | `Goalkeeper Body Block.fbx` | Manter, não usar como parry |
| Recovery após dive | P0 | Ausente | `Standing Up.fbx` é apenas provisório | Produzir recovery de goleiro |
| Throw/reposição manual | P0 | Adequado | `Goalie Throw.fbx` | Manter |
| Drop kick | P1 | Ausente | Nenhum | Produzir reposição com chute |
| Punt/goal kick | P1 | Ausente | Nenhum | Produzir chute longo de goleiro |

## 2. Plano de aquisição

Cada asset ausente deve ser entregue como FBX com o mesmo rig Humanoid de produção usado por `Player.prefab` ou `Goalkeeper.prefab`, escala consistente, eixo e orientação consistentes e uma única ação clara por clip.

| Grupo | Movimento ausente | Rig | Duração desejável | Loop/transição |
|---|---|---|---:|---|
| Locomoção | Walk, run, sprint | Player Humanoid | 0.8–1.2 s | Loop fechado; root in-place; entrada/saída compatíveis |
| Locomoção | Start/stop, aceleração/desaceleração | Player Humanoid | 0.25–0.8 s | One-shot; pose inicial/final alinhada ao ciclo |
| Direção | Strafe L/R, backward, turns, direction change | Player Humanoid | 0.5–1.0 s | Loop para deslocamentos; one-shot para viradas |
| Bola | Close control, shielding, first touch | Player Humanoid | 0.5–1.2 s | Loop apenas no controle; one-shot no toque |
| Passe | Long, through, cross, first-time | Player Humanoid | 0.8–1.5 s | One-shot; contato identificável por tempo de produção |
| Finalização | Power, finesse, chip, first-time | Player Humanoid | 0.7–1.4 s | One-shot; preparação e follow-through completos |
| Aéreo | Header defensivo/ofensivo/em salto | Player Humanoid | 0.8–1.5 s | One-shot; salto e aterrissagem coerentes |
| Defesa | Standing tackle, shoulder duel, falls | Player Humanoid | 0.6–1.3 s | One-shot; final precisa de recovery compatível |
| Goleiro | Positioning, low/high save, parry | Goalkeeper Humanoid | 0.4–1.5 s | Positioning pode loopar; saves one-shot |
| Goleiro | Recovery após dive, drop kick, punt | Goalkeeper Humanoid | 0.8–1.8 s | Recovery one-shot; reposições com pose final estável |

Requisitos comuns: 30 ou 60 FPS consistente, sem deslocamento mundial não intencional, root motion documentado, loop flag correto, pose inicial/final testada, sem Animation Event dependente de nome implícito e sem dependência de outro Animator.

## 3. Critérios de consistência

1. **Rig:** mesmo mapeamento Humanoid, Avatar válido, mesma proporção corporal e mesma orientação de frente.
2. **Escala:** altura de referência igual à do prefab de destino; sem correção de escala por clip.
3. **Root:** simulação continua controlando a posição mundial; clips devem ser in-place quando usados em locomoção controlada. Qualquer root motion original deve ser registrado, não aplicado silenciosamente.
4. **Contato:** passe, chute, recepção, header, catch e throw devem ter um frame de contato identificável e documentado para futura ponte de eventos.
5. **Transição:** a pose final de one-shots deve ser compatível com idle/locomotion; evitar saltos de quadril, rotação de tronco e mudança brusca de apoio.
6. **Pés:** medir deslocamento durante apoio, diferença de ciclo, altura do pé e alinhamento com o chão; não aprovar somente por Avatar válido.
7. **Loop:** ciclos precisam fechar root, quadril e pés dentro do limite definido pelo laboratório; ações não locomotoras devem ser one-shot.
8. **Naming:** nomear pelo movimento real, não pelo arquivo de origem; não usar o mesmo clip para representar estados semanticamente diferentes sem registrar que é provisório.
9. **Performance mobile:** limitar camadas e blends, manter clips sem curvas desnecessárias e testar memória/import settings no Android após a validação visual.
10. **Validação:** cada novo clip deve passar pelo laboratório, inventário técnico e revisão visual antes de entrar no controller de produção.

## 4. Critério de aceite da cobertura

P0 só pode ser considerado completo quando houver clip dedicado ou substituto explicitamente aprovado para cada item de partida funcional, com Animator Humanoid válido, transição testada e contato documentado. P1 e P2 permanecem fora do gameplay de produção até passarem pela mesma validação.

Este plano não altera nenhum FBX, script, controller ou prefab e não integra os clips ausentes.
