# Fase 7I — Galeria de comparação

Cena temporária: `Assets/__TemporaryLocomotionGallery.unity`

## Conteúdo

Quatro cópias de `Player_Sandbox.prefab` são instanciadas com escala, iluminação e câmera compartilhadas:

| Instância | Clip |
|---|---|
| Locomotion_00_JOG | Jog Forward Diagonal_Humanoid_Test.fbx |
| Locomotion_01_SPRINT | Run_sprint_Humanoid_Test.fbx |
| Locomotion_02_LATERAL | Jog Strafe Right_Humanoid_Test.fbx |
| Locomotion_03_BACKWARD | Jog Backward Diagonal_Humanoid_Test.fbx |

O controlador `FutProLocomotionGalleryRuntime` usa um PlayableGraph independente por personagem, desativa Root Motion e mantém os quatro clips simultâneos.

## Controles

- `Play` do Unity inicia a reprodução.
- `Space` pausa/retoma todos os clips.
- `R` reinicia todos no tempo zero.

## Validação realizada

A cena foi criada pelo comando `Tools > FutPro > Build Locomotion Comparison Gallery` e executada em Play Mode. Os quatro personagens apareceram na câmera compartilhada e reproduziram os respectivos clips. A captura confirma a presença visual dos quatro modelos; a qualidade artística detalhada continua sujeita à avaliação humana.

Não foram modificados FBXs, gameplay, prefabs de produção ou o projeto FutProMobile.
