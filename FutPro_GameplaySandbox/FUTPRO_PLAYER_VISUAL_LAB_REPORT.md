# FutPro Player Visual Lab — Relatório

## Escopo

Laboratório isolado criado em `FutPro_GameplaySandbox`. O projeto principal `FutProMobile` não foi modificado. O jogador temporário do GameplaySandbox não foi substituído.

## Recursos copiados

Origem: `C:/Users/rhuan/Desktop/futebol pro mobile/unity/FutProMobile`

- `Assets/Resources/Player.prefab` → `Assets/FutProVisualLab/Source/Player.prefab`
- `Assets/Resources/Player.controller` → `Assets/FutProVisualLab/Source/Player.controller`
- `Assets/Game/Animations/Players/Soccer Idle.fbx` → `Assets/FutProVisualLab/Source/Soccer Idle.fbx`
- Os respectivos arquivos `.meta` foram copiados para preservar as referências do prefab dentro do sandbox.

O `Player.prefab` referencia diretamente o `Soccer Idle.fbx` para a malha/Avatar e o `Player.controller` para o Animator. Não foram encontrados materiais/texturas externos separados referenciados pelo prefab; os materiais estão incorporados nas dependências importadas do FBX.

## Cena criada

`Assets/FutProVisualLab/Scenes/FutPro_PlayerVisualLab.unity`

Menu de construção:

`FUT PRO > Visual Lab > Build Player Visual Lab`

A cena instancia o prefab humano real, usa um fundo neutro, câmera de apresentação, luz direcional, ambiente controlado e botões para visualização frontal, lateral e traseira. O `Soccer Idle.fbx` é reproduzido apenas como idle compatível; o Sprint reprovado não é utilizado.

## Diagnóstico registrado em Play Mode

O runtime registra:

- modelo carregado;
- quantidade de renderers ativos;
- existência do Animator;
- Avatar associado;
- RuntimeAnimatorController associado.

## Estado de validação

A auditoria de arquivos e referências foi concluída estaticamente. A inspeção visual, deformações, proporções e funcionamento real do Animator ainda dependem da execução no Unity Editor.

Não declarar aprovação antes de observar frontal, lateral e traseira em Play Mode.

## Diagnóstico visual atualizado

O prefab original e a cópia isolada têm o mesmo hash de arquivo; a cópia não foi deformada ou alterada. O prefab referencia o `Soccer Idle.fbx`, que contém a malha/Avatar importados, e o `Player.controller`. A aparência pequena na primeira execução era causada principalmente pela câmera fixa a 3,2 unidades, sem cálculo dos `Renderer.bounds`. A câmera agora calcula distância pelo bounds combinado e enquadra o modelo para ocupar aproximadamente 65% da altura.

Na cena visual, os `MonoBehaviour` herdados da instância são desabilitados antes da inspeção para impedir que scripts de gameplay alterem a pose. O Animator é então controlado somente pelo PlayableGraph do idle. O runtime registra cada Renderer, bounds, escala, Avatar, controller e estado do Animator.

Não há evidência estática de que a cópia do prefab tenha hierarquia diferente. A silhueta aparentemente deformada ainda requer observação visual no Unity; se persistir com os scripts desabilitados e o idle controlado pelo Graph, o problema pertence ao retarget/Avatar ou à própria pose importada, não à câmera.

## Recomendação preliminar

Reutilizar o `Player.prefab` como base de validação é tecnicamente viável, mas não aprovar o modelo visual ainda. Primeiro confirmar malha completa, materiais, rosto, uniforme, chuteiras, proporções e deformação em frontal/lateral/traseira. Produzir um novo personagem somente se essas verificações revelarem lacunas reais do asset.

## Backup

`FutPro_GameplaySandbox/Backups/BeforePlayerVisualLab_20261229`

## Próximas necessidades

- Confirmar visualmente a malha e materiais no Unity.
- Registrar problemas de proporção, textura, Avatar ou deformação.
- Só depois criar o adaptador visual independente para `PlayerMovementController`.
- Uniformes, chuteiras, meias, LODs e variantes Android ainda não foram produzidos nem adquiridos.
