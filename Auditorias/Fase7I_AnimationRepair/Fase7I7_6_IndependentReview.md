# Fase 7I.7.6 — Auditoria independente da entrega do OpenCode

**Escopo:** somente leitura. Nenhum arquivo foi alterado, nenhuma Unity foi fechada/reiniciada e nenhum BatchMode foi iniciado.

## Conclusão

A versão atual melhorou o fluxo: instancia o Player Sandbox real, obtém o Avatar do Animator, inicia/encerra `AnimationMode` em `try/finally`, amostra com `AnimationMode.SampleAnimationClip` e compara poses. Compilação e execução, porém, não foram comprovadas; foot sliding continua heurístico.

## Arquivos e duplicações

O ativo é `Assets/Editor/FutPro/AnimationMeasurementLab.cs`; o gerador ativo é `Assets/Editor/FutPro/MeasurementReportGenerator.cs`. O gerador raiz está como `Assets/Editor/MeasurementReportGenerator.cs.disabled`; também existem `AnimationMeasurementLab.cs.disabled` e backups `backup_7I7`/`backup_7I7_v2`. O `.disabled` normalmente não compila. O único menu relevante no script ativo é `Tools/FutPro/Animation Measurement Lab`.

## Avatar e Player

O código carrega exatamente `Assets/ExternalAnimationTests/Player_Sandbox.prefab`, instancia com `PrefabUtility.InstantiatePrefab`, obtém o Animator real, exige o Avatar atribuído por ele, verifica `isValid`/`isHuman`, obtém `Hips`, `LeftFoot` e `RightFoot` por `Animator.GetBoneTransform()` e valida a hierarquia. Não constrói Avatar a partir de AnimationClip. Os valores reais do Avatar e GUID não podem ser confirmados sem Unity.

## Amostragem

O fluxo usa `AnimationMode.StartAnimationMode()`, `AnimationMode.SampleAnimationClip(previewObject, clip, t)` por amostra e `AnimationMode.StopAnimationMode()` em `finally`. Não usa `PlayableGraph`, `AnimationClipPlayable` ou `AnimationPlayableOutput`. Não chama `Animator.Update(0f)` após a amostragem, evitando sobrescrever a pose. A leitura dos ossos ocorre depois de `SampleAnimationClip`, mas não há prova de execução no Editor.

## Prova de movimento

`DetectPoseChange` compara quadril e pé esquerdo entre primeiro, intermediário e último frame, marcando mudança acima de 1 mm. Não compara rotações, pé direito ou pose completa e não interrompe a análise quando as poses permanecem iguais; somente registra uma limitação.

## Root e foot sliding

Pontos corretos: posições mundiais por `Transform.position`, velocidades mundial/relativa ao root, root motion do clip separado quando há curvas, intervalos de apoio e confiança.

Limitações: `applyRootMotion=false` pode deixar `Animator.transform` parado; sliding durante apoio ainda é deslocamento mundial do pé e não decompõe completamente root, rotação e movimento corporal; root rotation/escala não são removidos explicitamente; thresholds de 2,5 cm e 0,15 m/s são heurísticos; chão estimado pela menor altura dos pés pode confundir balanço com contato; collider/CharacterController pode ter folga; fechamento início/fim pode rejeitar ciclos com root motion legítimo.

## Run/Sprint

O código possui campos para length, frameRate, GUID, FBX e Avatar, mas nenhum relatório novo foi localizado para confirmar os valores do `Run_sprint_Humanoid_Test.fbx`. Caminhos e GUIDs reais não podem ser inventados. A divergência 0,633 s bruto versus 1,000 s Humanoid permanece **inconclusiva** até leitura direta do subasset no Unity.

## Validação

| Item | Status |
|---|---|
| Código inspecionado | Confirmado |
| Player/Avatar no fluxo | Confirmado no código |
| AnimationMode iniciado/encerrado | Confirmado no código |
| Poses comparadas | Confirmado no código; não executado |
| Compilação Unity | Não confirmada |
| Menu no Editor | Não confirmado |
| Execução no Editor | Não confirmada |
| Quatro clips medidos | Não confirmado |
| Relatórios gerados | Não confirmado |
| Métricas aprovadas | Não |

## Recomendação final

A implementação está mais próxima do caminho correto, mas continua **não validada**. Antes da Fase 7I.8, executar no Editor, confirmar os quatro clips, registrar GUID/length/frameRate reais, demonstrar poses diferentes e revisar o apoio usando chão independente. Nenhuma animação deve ser aprovada só pelo código.
