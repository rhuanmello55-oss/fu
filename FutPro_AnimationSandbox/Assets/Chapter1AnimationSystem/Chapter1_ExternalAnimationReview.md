# FutPro Mobile — Auditoria dos 38 FBXs externos

## Escopo e método

Foram auditados os 38 arquivos em `Assets/ExternalAnimationTests`. A análise estática usa os relatórios JSON existentes, os nomes dos subassets/Avatars e a distinção entre arquivo original e cópia `_Humanoid_Test`. Não foram alterados, copiados ou promovidos arquivos.

**Importante:** nome de arquivo não é prova de movimento. Quando não existe medição ou captura visual registrada, o movimento é marcado como hipótese/provisório. Os relatórios disponíveis marcam a maioria dos testes visuais como `PENDENTE`.

## Resultado executivo para as 13 lacunas P0

| Movimento P0 | Resultado dos 38 externos | Status |
|---|---|---|
| Walk | Nenhum clip de caminhada real identificado | Ausente |
| Run | `Jog Forward Diagonal` é jog diagonal; não é run dedicado | Provisório insuficiente |
| Sprint | `Run_sprint` é candidato técnico de sprint, mas visual pendente | Provisório até validação |
| Start Running | Nenhum clip identificado | Ausente |
| Stop Running | Nenhum clip identificado | Ausente |
| Acceleration | Nenhum clip identificado | Ausente |
| Deceleration | Nenhum clip identificado | Ausente |
| Turn Left | `Soccer Spin` pode conter giro, mas não é turn de locomoção validado | Provisório insuficiente |
| Turn Right | Nenhum clip direcional dedicado identificado | Ausente |
| Strafe Left | Nenhum clip esquerdo | Ausente |
| Strafe Right | `Jog Strafe Right` é candidato, mas sua direção/foot planting estão pendentes | Provisório |
| Backpedal | `Jog Backward Diagonal` é recuo diagonal, não backward direto | Provisório insuficiente |
| Direction Change | `Soccer Spin` não comprova mudança de direção jogável | Ausente |

Conclusão: os 38 externos não fecham nenhuma lacuna P0 com aprovação definitiva. `Run_sprint_Humanoid_Test` e `Jog Strafe Right_Humanoid_Test` são os únicos candidatos de locomoção que merecem validação visual dedicada; `Jog Backward Diagonal_Humanoid_Test` é apenas referência de recuo diagonal.

## Inventário individual

Todos os caminhos abaixo são relativos a `Assets/ExternalAnimationTests`. Para pares original/Humanoid, ambos contêm o mesmo movimento de origem; a cópia Humanoid é a versão tecnicamente preferida para teste no `Player_Sandbox`.

### Locomoção

| Arquivo | Clip reportado | Rig/compatibilidade | Duração/FPS/loop/root | Movimento e decisão |
|---|---|---|---|---|
| `Jog Forward Diagonal.fbx` | `mixamo.com` | Original reportado Generic; cópia Humanoid válida | Cópia reportada 1.000 s/30 FPS; loop não confirmado; root não medido | Jog diagonal para frente. Não é walk nem run dedicado. Referência provisória |
| `Jog Forward Diagonal_Humanoid_Test.fbx` | `mixamo.com`/subasset Humanoid | Avatar válido, Humanoid | 1.000 s/30 FPS; visual pendente; root/foot sliding não medidos | Compatível para laboratório, não aprovado para produção |
| `Run_sprint.fbx` | `Run_sprint` | Original Generic; cópia Humanoid válida | 1.000 s/30 FPS reportado; loop/root não confirmados visualmente | Nome sugere sprint, mas conteúdo precisa ser visto quadro a quadro. Candidato provisório |
| `Run_sprint_Humanoid_Test.fbx` | `Run_sprint` | Avatar válido, Humanoid | 1.000 s/30 FPS; visual pendente; root/foot sliding não medidos | Melhor candidato externo para sprint, ainda não aprovado |
| `Jog Strafe Right.fbx` | `mixamo.com` | Original Generic; cópia Humanoid válida | 1.000 s/30 FPS reportado; loop/root não confirmados | Provável jog lateral direito; direção real e alinhamento pendentes |
| `Jog Strafe Right_Humanoid_Test.fbx` | `mixamo.com` | Avatar válido, Humanoid | 1.000 s/30 FPS; visual pendente; root/foot sliding não medidos | Candidato provisório para strafe direito |
| `Jog Backward Diagonal.fbx` | `mixamo.com` | Original Generic; cópia Humanoid válida | 1.000 s/30 FPS reportado; loop/root não confirmados | Recuo diagonal; não cobre backpedal direto |
| `Jog Backward Diagonal_Humanoid_Test.fbx` | `mixamo.com` | Avatar válido, Humanoid | 1.000 s/30 FPS; visual pendente; root/foot sliding não medidos | Referência provisória, não aprovação de backward |

### Goleiro e quedas

| Arquivo(s) | Clip | Rig/compatibilidade | Movimento real e decisão |
|---|---|---|---|
| `15_Goalkeeper_Save_01_iclone.fbx` + `_Humanoid_Test.fbx` | `clip` | Original Generic; cópia Humanoid válida | Candidato a defesa de goleiro. Não é locomotion P0; visual pendente |
| `Goalkeeper Directing.fbx` + `_Humanoid_Test.fbx` | `mixamo.com` | Original/cópia reportados; Humanoid válido na cópia | Direcionamento gestual. Não cobre positioning locomotor |
| `Goalkeeper Miss.fbx` + `_Humanoid_Test.fbx` | `mixamo.com` | Humanoid válido na cópia | Falha/erro de goleiro. Não cobre save, recovery ou locomotion |
| `Goalkeeper Scoop.fbx` + `_Humanoid_Test.fbx` | `mixamo.com` | Humanoid válido na cópia | Defesa baixa/apanhar bola é candidato de goleiro, não locomoção |
| `Fallen Idle.fbx` + `_Humanoid_Test.fbx` | `mixamo.com` | Humanoid válido na cópia | Idle no chão. Não é stop, queda dinâmica ou recovery |
| `Move_get_up_from_the_ground.fbx` + `_Humanoid_Test.fbx` | `Move_get_up_from_the_ground` | Humanoid válido na cópia | Levantar do chão; pode complementar recovery, mas não é locomoção contínua |

### Ações com bola/contato — não cobrem locomoção P0

| Arquivo(s) | Clip | Rig/compatibilidade | Movimento real e decisão |
|---|---|---|---|
| `08_Side_Foot_Kick_iclone.fbx` + `_Humanoid_Test.fbx` | `clip` | Humanoid válido na cópia | Chute lateral; não cobre run/turn |
| `09_Power_Kick_iclone.fbx` + `_Humanoid_Test.fbx` | `clip` | Humanoid válido na cópia | Power kick; não cobre sprint |
| `Kneeing Soccerball.fbx` + `_Humanoid_Test.fbx` | `mixamo.com`/subasset | Cópia Humanoid válida | Controle com joelho; não cobre locomoção |
| `Kneeing_Humanoid_Test.fbx` | subasset incorporado | Humanoid válido | Variante de joelho; possível duplicação funcional do par Kneeing Soccerball |
| `Receive.fbx` | `mixamo.com` | Origem reportada Generic | Recepção; não P0 locomotor |
| `Receive_Humanoid_Test.fbx` | subasset incorporado | Humanoid válido | Recepção retargetável; não locomoção |
| `Receive_Humanoid_CopyPlayerAvatar.fbx` | subasset incorporado | Cópia com Avatar do jogador | Variante técnica de recepção; duplicação funcional do teste de recepção |
| `Receive_Humanoid_CreateAvatar.fbx` | subasset incorporado | Avatar criado no arquivo | Variante técnica de recepção; não novo movimento |
| `Soccer Spin.fbx` + `_Humanoid_Test.fbx` | `mixamo.com` | Humanoid válido na cópia | Giro/rotação de corpo. Pode informar turn, mas não prova turn L/R com deslocamento |
| `Soccer Trip.fbx` + `_Humanoid_Test.fbx` | `mixamo.com` | Humanoid válido na cópia | Tropeço/queda; não stop ou deceleration controlada |
| `Stall Soccerball.fbx` + `_Humanoid_Test.fbx` | `mixamo.com`/subasset | Cópia Humanoid válida | Controle/parada com bola; não stop running |
| `Stall_Humanoid_Test.fbx` | subasset incorporado | Humanoid válido | Variante técnica de stall; duplicação funcional do grupo |

## Duração, loop e Root Motion

- Os quatro pares de locomoção possuem relatório técnico com 1.000 s e 30 FPS na cópia Humanoid.
- Para os demais externos, os relatórios existentes registram clip/Avatar, mas não uma tabela confiável de duração, loop e curvas de root para cada arquivo. Esses campos continuam **não medidos** nesta auditoria estática.
- `visualStatus=PENDENTE` aparece nos relatórios de testes externos. Logo, não é possível aprovar loop, foot sliding, postura, transição ou root motion apenas a partir do nome/Avatar.
- `applyRootMotion=false` no laboratório não significa que o FBX não possua curvas de root; significa que a posição mundial não será aplicada pelo Animator.

## Duplicações e variantes

1. Cada par `Original.fbx` / `Original_Humanoid_Test.fbx` representa a mesma captura ou uma conversão técnica, não dois movimentos distintos.
2. `Receive`, `Receive_Humanoid_Test`, `Receive_Humanoid_CopyPlayerAvatar` e `Receive_Humanoid_CreateAvatar` são variantes de import/Avatar da mesma ação de recepção.
3. `Kneeing Soccerball` e `Kneeing` são variantes de controle com joelho, não coberturas P0 distintas.
4. `Stall Soccerball`, `Stall Soccerball_Humanoid_Test` e `Stall_Humanoid_Test` são variantes técnicas do mesmo grupo.
5. `Jog Forward Diagonal`, `Jog Strafe Right` e `Jog Backward Diagonal` não devem ser renomeados para walk, strafe esquerdo ou backward direto; a direção real precisa ser validada visualmente.

## Compatibilidade com o laboratório

As cópias `_Humanoid_Test` com `avatarValid=true` e `avatarIsHuman=true` são compatíveis tecnicamente com o pipeline de preview Humanoid, desde que o Avatar do `Player_Sandbox` seja usado/validado. Isso não comprova:

- mesma escala e proporção do `Player.prefab`;
- ciclo fechado;
- ausência de foot sliding;
- pose de transição para `Soccer Idle`/`Strike Foward Jog`;
- root in-place;
- licença comercial dos FBXs.

Os arquivos originais reportados como Generic não devem ser ligados diretamente a um Animator Humanoid de produção. As cópias Humanoid são testes de compatibilidade e permanecem fora da pasta de produção.

## Validação visual separada

**Comprovado estaticamente:** existência dos 38 FBXs, pares original/Humanoid, clips reportados, Avatar Humanoid válido nas cópias documentadas e os quatro candidatos de locomoção com 1 s/30 FPS nos relatórios.

**Não comprovado visualmente:** conteúdo corporal exato de cada clip, walk/run/sprint real, direção de strafe, qualidade dos apoios, loop, foot sliding, transições, escala e root motion original. Os relatórios existentes marcam a validação visual como pendente para os testes relevantes.

Para fechar a auditoria visual, cada candidato deve ser reproduzido no `Chapter1_AnimationLab` contra `Soccer Idle` e `Strike Foward Jog`, com captura quadro a quadro e medição de pés/root. A aprovação mínima deve ser individual para `Run_sprint_Humanoid_Test` e `Jog Strafe Right_Humanoid_Test`; o backward diagonal não deve ser aprovado como backpedal sem um teste específico de direção.

## Conclusão

### Aproveitáveis após validação visual

- `Run_sprint_Humanoid_Test.fbx`: candidato a sprint.
- `Jog Strafe Right_Humanoid_Test.fbx`: candidato a strafe direito.
- `Move_get_up_from_the_ground_Humanoid_Test.fbx`: candidato a recovery, fora das 13 lacunas locomotoras.

### Apenas provisórios

- `Jog Forward Diagonal_Humanoid_Test.fbx`: jog diagonal, não walk/run.
- `Jog Backward Diagonal_Humanoid_Test.fbx`: recuo diagonal, não backward direto.
- `Soccer Spin_Humanoid_Test.fbx`: giro, não turn de locomoção aprovado.
- Todos os pares de ações de goleiro/bola para qualquer tentativa de preencher locomoção.

### Permanecem ausentes

Walk, run dedicado confirmado, start running, stop running, acceleration, deceleration, turn left, turn right, strafe left, backpedal direto e direction change. Sprint e strafe right continuam sem aprovação até a validação visual e técnica no laboratório.

Nenhum arquivo original foi alterado, copiado para produção ou removido.
