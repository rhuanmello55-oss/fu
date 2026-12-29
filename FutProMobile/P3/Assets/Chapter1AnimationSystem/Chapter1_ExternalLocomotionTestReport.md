# Chapter 1 — External Locomotion Visual Review

## Escopo

Cena isolada criada para testar candidatos externos sem alterar `Chapter1_AnimationLab`, o bootstrap, controllers, prefabs ou os FBXs originais.

Cena:

`Assets/Chapter1AnimationSystem/Chapter1_ExternalLocomotionReview.unity`

O teste usa `Assets/Resources/Player.prefab` e um `PlayableGraph` independente. A lista inclui as referências `Soccer Idle.fbx` e `Strike Foward Jog.fbx`, além dos três candidatos externos.

## Classificação atual

| Movimento | FBX | Classificação | Base da classificação |
|---|---|---|---|
| Idle de referência | `Assets/Game/Animations/Players/Soccer Idle.fbx` | APROVADO COM RESSALVAS | Clip principal Humanoid válido; usado somente como referência |
| Jog de referência | `Assets/Game/Animations/Players/Strike Foward Jog.fbx` | APROVADO COM RESSALVAS | Jog válido, mas não é run/sprint dedicado |
| Sprint candidato | `Run_sprint_Humanoid_Test.fbx` | APROVADO COM RESSALVAS | Humanoid válido e duração/FPS reportados; foot sliding, loop e transição ainda precisam ser observados nesta cena |
| Strafe direito candidato | `Jog Strafe Right_Humanoid_Test.fbx` | APROVADO COM RESSALVAS | Humanoid válido e direção sugerida pelo teste; alinhamento lateral e apoio dos pés ainda precisam de validação visual |
| Backward diagonal candidato | `Jog Backward Diagonal_Humanoid_Test.fbx` | REPROVADO para Backpedal P0 | O movimento é identificado como diagonal; não comprova recuo direto. Pode permanecer como referência, não como cobertura P0 |

Essas classificações não promovem nenhum asset para produção. `APROVADO COM RESSALVAS` significa candidato técnico para inspeção, não aprovação de qualidade final.

## Checklist visual por candidato

### `Run_sprint_Humanoid_Test.fbx`

- Pose realmente representa sprint: **pendente de inspeção Play Mode**.
- Foot sliding: **pendente**.
- Saltos/deformações: **pendente**.
- Loop: **pendente**.
- Transição Idle/Jog: **pendente**.
- Compatibilidade com `Player.prefab`: Avatar Humanoid reportado como válido; reprodução na cena deve confirmar.

### `Jog Strafe Right_Humanoid_Test.fbx`

- Pose realmente representa strafe direito: **pendente de inspeção Play Mode**.
- Corpo mantém orientação coerente: **pendente**.
- Foot sliding: **pendente**.
- Loop: **pendente**.
- Transição Idle/Jog: **pendente**.
- Compatibilidade com `Player.prefab`: Avatar Humanoid reportado como válido; reprodução na cena deve confirmar.

### `Jog Backward Diagonal_Humanoid_Test.fbx`

- Pose representa recuo diagonal, não backward direto: **indicação estática**.
- Foot sliding: **pendente**.
- Loop: **pendente**.
- Transição: **pendente**.
- Decisão P0: não aprovar como `Backpedal` sem clip dedicado ou evidência visual de recuo direto.

## Como executar a validação

1. No Unity, execute `FUT PRO > Chapter 1 > Build External Locomotion Review`.
2. Abra `Chapter1_ExternalLocomotionReview.unity`.
3. Pressione Play.
4. Selecione cada botão individualmente.
5. Use `PAUSAR / RETOMAR` para observar poses e apoios quadro a quadro.
6. Use `REINICIAR` para repetir o ciclo desde o frame inicial.
7. Compare cada candidato com Idle e Jog de referência.
8. Registrar captura/observação para pose, pés, root, loop e transições antes de mudar qualquer classificação.

## Resultado da cena

A cena foi preparada, mas a validação visual final depende da execução no Unity Editor. Nenhum candidato deve ser copiado para `Assets/Game/Animations/Players` ou conectado a controller de produção com base apenas neste relatório.

## Integridade

- FBXs originais preservados.
- Nenhum candidato copiado para produção.
- `Chapter1_AnimationLab` não alterado.
- `FutProApp` e bootstrap não alterados.
- Animador do teste é independente.
