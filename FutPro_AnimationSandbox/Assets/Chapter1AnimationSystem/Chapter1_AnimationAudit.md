# FutPro Mobile — Chapter 1 Animation Audit

## Escopo e evidência

Auditoria dos 16 FBXs em `Assets/Game/Animations/Players`, usando o inventário gerado pelo Unity Editor, configuração dos importers/controllers e os testes visuais já registrados. Não foram alterados assets, importers, controllers ou scripts.

Todos os 16 FBXs estão importados como `Human`, com Avatar válido e `isHuman=True`. Todos estão em 30 FPS, sem Animation Events. O laboratório mantém `applyRootMotion=false`; portanto, o deslocamento mundial não é aplicado pelo Animator. A presença de movimento original nas curvas do FBX deve ser distinguida desse comportamento runtime.

## Resumo por categoria

| Categoria | Clips | Situação |
|---|---|---|
| Locomoção | `Soccer Idle`, `Offensive Idle`, `Strike Foward Jog` | Idle e jog disponíveis; walk, run dedicado, strafe e backward dedicado não estão no conjunto principal |
| Domínio e recepção | `Dribble`, `Receive Soccerball` | Disponíveis; first touch/close control/shielding não são clips dedicados |
| Passes | `Soccer Pass` | Passe curto/genérico disponível; long/through/cross ausentes |
| Chutes | `Kick Soccerball` | Chute genérico disponível; power/finesse/chip ausentes |
| Movimentos defensivos | `Soccer Tackle` | Tackle disponível; recuperação de tackle não é dedicada |
| Goleiro | 6 clips | Idle, sidestep, catch, dive, block e throw disponíveis |
| Recuperação após queda | `Standing Up` | Levantar disponível; recuperação específica de goleiro após dive não existe |

## Auditoria individual

### Locomoção

| FBX / Clip | Ação real observável/inferida | Rig / duração / loop | Root Motion e qualidade | Adequação mobile |
|---|---|---|---|---|
| `Soccer Idle.fbx` / `mixamo.com` | Idle de jogador; pose de espera com movimento cíclico | Humanoid válido; 6.200 s; loop | Importer bloqueia rotação/altura do root; sem eventos. Adequado como base, mas ciclo longo | Adequado |
| `Offensive Idle.fbx` / `mixamo.com` | Idle orientado à posse/ataque, não locomoção | Humanoid válido; 10.567 s; loop | Sem deslocamento runtime; transição longa pode ser pesada para entrada em ação | Adequado como idle contextual |
| `Strike Foward Jog.fbx` / `mixamo.com` | Jog para frente; não é sprint dedicado | Humanoid válido; 1.300 s; loop | Root XZ bloqueado no import; pode apresentar foot sliding quando a posição é movida externamente. Controller usa como `Run` | Adequado para jog/run provisório; não para sprint |

### Domínio e recepção

| FBX / Clip | Ação real | Rig / duração / loop | Observações | Adequação |
|---|---|---|---|---|
| `Dribble.fbx` / `mixamo.com` | Drible com controle próximo da bola | Humanoid válido; 1.733 s; loop | Loop confirmado; não há evento de contato. Exige sincronização externa da bola | Adequado para dribble; não cobre shielding |
| `Receive Soccerball.fbx` / `mixamo.com` | Recepção/amortecimento de bola | Humanoid válido; 5.133 s; não loop | One-shot longo; risco de retorno brusco para locomotion sem crossfade | Adequado como recepção; first touch dedicado não confirmado |

### Passes

| FBX / Clip | Ação real | Rig / duração / loop | Observações | Adequação |
|---|---|---|---|---|
| `Soccer Pass.fbx` / `mixamo.com` | Passe de futebol genérico, provavelmente curto | Humanoid válido; 1.600 s; não loop | Sem evento de contato; timing da bola precisa ser definido externamente | Adequado para short pass protótipo |

### Chutes

| FBX / Clip | Ação real | Rig / duração / loop | Observações | Adequação |
|---|---|---|---|---|
| `Kick Soccerball.fbx` / `mixamo.com` | Chute genérico de bola | Humanoid válido; 0.567 s; não loop | Muito curto para separar fases sem evento; não deve ser reutilizado como power/finesse/chip | Adequado para chute normal provisório |
| `Header Soccerball.fbx` / `mixamo.com` | Cabeceio | Humanoid válido; 1.900 s; não loop | Não é chute com o pé; requer contato da bola sincronizado | Adequado para header |

### Movimentos defensivos

| FBX / Clip | Ação real | Rig / duração / loop | Observações | Adequação |
|---|---|---|---|---|
| `Soccer Tackle.fbx` / `mixamo.com` | Carrinho/tackle de jogador | Humanoid válido; 1.767 s; não loop | Pode terminar baixo/no chão; exige recuperação e retorno ao locomotion | Adequado para tackle; recuperação ausente |

### Goleiro

| FBX / Clip | Ação real | Rig / duração / loop | Observações | Adequação |
|---|---|---|---|---|
| `Goalkeeper Idle.fbx` / `mixamo.com` | Idle de goleiro | Humanoid válido; 4.633 s; loop | Base correta para goleiro; sem eventos | Adequado |
| `Goalkeeper Sidestep.fbx` / `mixamo.com` | Passo lateral curto de goleiro | Humanoid válido; 0.533 s; loop | Ciclo muito curto; pode exigir repetição controlada e ajuste de velocidade | Adequado como sidestep, não como dive |
| `Goalkeeper Catch.fbx` / `mixamo.com` | Defesa com captura/encaixe | Humanoid válido; 2.733 s; não loop | One-shot; precisa de bola e retorno para idle/positioning | Adequado para catch |
| `Goalkeeper Diving Save.fbx` / `mixamo.com` | Mergulho de goleiro | Humanoid válido; 3.233 s; não loop | Não cobre recuperação após mergulho; root runtime permanece desativado | Adequado para dive, com recovery necessário |
| `Goalkeeper Body Block.fbx` / `mixamo.com` | Bloqueio corporal de goleiro | Humanoid válido; 3.433 s; não loop | Não deve ser classificado como catch ou parry; finalização precisa de retorno | Adequado para body block |
| `Goalie Throw.fbx` / `mixamo.com` | Lançamento manual do goleiro | Humanoid válido; 3.833 s; não loop | Não é drop kick; contato da bola não possui evento | Adequado para throw |

### Recuperação após queda

| FBX / Clip | Ação real | Rig / duração / loop | Observações | Adequação |
|---|---|---|---|---|
| `Standing Up.fbx` / `mixamo.com` | Levantar do chão | Humanoid válido; 1.667 s; não loop | É recuperação genérica de personagem, não recuperação específica de goleiro após dive | Adequado como recovery genérico |

## Root Motion, transições e pés

- Todos os clips principais têm `lockRootRotation=True` e `lockRootHeightY=True`; `lockRootPositionXZ=True` aparece no inventário. Isso não prova que as curvas originais não existam; prova que o importer está configurado para restringir a extração e que o runtime não aplica Root Motion.
- Nenhum clip contém Animation Event. Contatos de passe, chute, recepção, cabeceio, catch e throw não podem ser considerados sincronizados apenas pelo asset.
- O controller principal não possui transições declaradas; a troca é feita por código com crossfade. Cada one-shot precisa de retorno explícito ao estado de locomoção.
- A auditoria visual anterior confirmou reprodução e poses distintas para os quatro clips de locomoção externos, mas deixou foot sliding, naturalidade quadro a quadro e alinhamento final como pendentes. Não foram usados esses resultados para aprovar qualidade definitiva.

## Duplicados e inadequações

- Não há dois FBXs idênticos no conjunto de 16 por nome/asset path.
- `Soccer Idle` e `Offensive Idle` são parecidos apenas por serem estados parados; não são duplicados funcionais: o segundo é um idle ofensivo mais contextual.
- `Strike Foward Jog` é usado pelo controller como `Run`; isso é uma reutilização inadequada de nomenclatura/ação, não um clip de sprint dedicado.
- `Goalkeeper Body Block` não deve ser usado como substituto de `Parry`, e `Goalie Throw` não substitui `Drop Kick`.
- `Standing Up` não substitui `Goalkeeper Recovery`.

## Ações importantes ausentes

Walk, run dedicado, sprint, start running, stop running, acceleration, deceleration, turn left/right, strafe left, strafe right, backward, direction change, first touch, close control, shielding, long pass, through pass, cross, power shot, finesse shot, chip shot, low save, high save, parry, goalkeeper positioning e recovery de goleiro não possuem clip dedicado entre os 16 assets auditados.

## Conclusão

Os 16 assets são tecnicamente Humanoid e utilizáveis no laboratório. O conjunto cobre uma base funcional de idle, jog, dribble, recepção, passe, chute, cabeceio, tackle, goleiro e levantar. Ele ainda não constitui um sistema profissional completo de futebol mobile: locomoção direcional, variações de passe/chute, contatos temporizados e recuperações precisam de produção dedicada.

Qualquer aprovação de foot sliding, qualidade de transição ou naturalidade corporal acima do que foi observado nos testes existentes deve ser feita com inspeção visual quadro a quadro no Unity Editor.
