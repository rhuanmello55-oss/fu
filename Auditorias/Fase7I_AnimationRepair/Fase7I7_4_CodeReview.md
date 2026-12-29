# Fase 7I.7.4 — Auditoria da nova implementação do Measurement Lab

**Escopo:** somente leitura. Nenhum arquivo Unity foi alterado; nenhuma Unity foi fechada/reiniciada e nenhum BatchMode foi iniciado.

## Veredito

A ferramenta **não está pronta para execução**. A versão em `Assets/Editor/FutPro/AnimationMeasurementLab.cs` melhorou ao usar `AnimationMode.SampleAnimationClip` e `Player_Sandbox` real, mas há problemas de consolidação e erro de compilação inequívoco no `Assets/Editor/MeasurementReportGenerator.cs` da raiz.

## Consolidação

Encontrados: implementação atual em `Assets/Editor/FutPro/AnimationMeasurementLab.cs`; gerador adicional em `Assets/Editor/MeasurementReportGenerator.cs`; gerador anterior em `Assets/Editor/FutPro/MeasurementReportGenerator.cs`; dependências em `Assets/Editor/FutPro/MeasurementDataModels.cs` e `AnimationClipAnalyzer.cs`; cópia `Assets/Editor/AnimationMeasurementLab.cs.disabled`; backups `backup_7I7` e `backup_7I7_v2`.

O `.disabled` normalmente não compila, mas contém outro `MenuItem` e outra implementação. Há dois geradores em locais diferentes. A ausência de duplicações compiladas não foi confirmada pelo Console.

## Erros de compilação prováveis/inequívocos

O gerador raiz usa `ClipMeasurementResult` sem importar `FutPro.AnimationMeasurementLab`. Além disso, `GenerateMarkdownReport` contém chamadas inválidas como `sb.AppendLine(...).` em linhas separadas e chama `sbAppendLine()` sem o argumento exigido pela extensão. Esse arquivo impede uma compilação C# limpa.

## Player e Avatar

O script atual carrega `Assets/ExternalAnimationTests/Player_Sandbox.prefab`, instancia com `PrefabUtility.InstantiatePrefab`, obtém o Animator real por `GetComponentInChildren<Animator>()`, configura `applyRootMotion=false` e destrói o preview temporário com `DestroyImmediate`.

Porém, `FindAvatarInProject()` retorna o primeiro Avatar válido encontrado por `Resources.FindObjectsOfTypeAll<Avatar>`. Não há garantia de que seja o Avatar atribuído ao `Player_Sandbox`. A versão atual não cria Avatar a partir de `AnimationClip`, mas também não valida deterministically `isHuman`, GUID e compatibilidade do Avatar escolhido.

## AnimationMode e amostragem

`AnimationClipAnalyzer` chama `AnimationMode.SampleAnimationClip(previewObject, clip, t)` e lê `Animator.GetBoneTransform()`/`Transform.position`, direção correta para a hierarquia real. Contudo:

- não há ciclo explícito `AnimationMode.StartAnimationMode()`/`StopAnimationMode()`;
- não há `PlayableGraph`/`AnimationClipPlayable` na implementação consolidada;
- `animator.Update(0f)` após `SampleAnimationClip` pode sobrescrever a pose;
- não foi executado teste demonstrando poses diferentes entre frames;
- não há restauração explícita de controller, Avatar e transformações antes da análise terminar.

A abordagem é potencialmente válida no Editor, mas não está comprovada no Unity 6000.7.1f1.

## Matemática

`Transform.position` dos ossos é posição mundial real após avaliar a hierarquia, melhor que `root + local`. Velocidade mundial e relativa ao root também são calculadas. Ainda assim:

- o root medido é o `Animator.transform`; com `applyRootMotion=false`, pode permanecer fixo e não representar o root motion do clip;
- não há separação explícita de delta de root, rotação corporal e deslocamento relativo;
- thresholds de 2,5 cm e 0,15 m/s são heurísticos e não comprovam contato;
- o chão fallback pela menor altura dos pés pode classificar balanço baixo como chão;
- CharacterController/Collider pode representar a base do personagem, não necessariamente o piso real;
- sliding durante apoio pode incluir rotação corporal ou root incorreto;
- fechamento de ciclo deve comparar pose relativa ao root, não apenas posições mundiais.

## Run/Sprint

O analisador registra `clip.length`, `frameRate`, GUID e FBX, mas não há relatório produzido nesta auditoria que confirme os valores reais de `Run_sprint_Humanoid_Test.fbx`. A busca por nome não garante unicidade do subasset. A divergência 0,633 s bruto versus 1,000 s Humanoid continua sem verificação direta no Unity.

## Automação futura

Um botão único para configurar o Player e medir quatro clips é viável, mas só depois de corrigir compilação, resolver o Avatar por caminho/GUID, controlar explicitamente Animation Mode, comprovar mudança de pose e exportar resultados reais.

## Validação

| Item | Resultado |
|---|---|
| Código inspecionado | Sim |
| Compilação Unity comprovada | Não; há erro no gerador raiz |
| Menu confirmado no Editor | Não |
| Execução real no Editor | Não |
| Quatro clips efetivamente medidos | Não confirmado |
| Relatórios realmente gerados | Não confirmado |
| Métricas confiáveis | Não aprovadas |

## Recomendação

Não usar esta versão para aprovar foot sliding ou animações. É necessário corrigir o gerador duplicado/quebrado, consolidar os arquivos ativos, garantir o Avatar do `Player_Sandbox`, controlar Animation Mode e executar validação real no Editor. Qualquer correção aguarda autorização.
