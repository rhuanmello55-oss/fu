# Chapter 1 — Sprint Avatar Comparison — Relatório de Apresentação

## Causa encontrada

A cena contava uma lane quando o `Animator` e o `PlayableGraph` eram criados, mas não verificava se a instância possuía `Renderer` ativo e bounds válidos. Além disso, o FBX Generic original e o `Player.prefab` podiam ter escalas importadas diferentes, causando dois personagens claramente visíveis e um personagem visualmente desproporcional.

Os painéis usavam largura fixa de 150 pixels, insuficiente para os nomes completos dos FBXs e clips em resoluções 16:9.

## Correção aplicada

- Cada lane coleta os `Renderer` descendentes e calcula `Renderer.bounds`.
- A escala é normalizada apenas no GameObject instanciado, usando altura visual de referência de 2,1 unidades. Nenhum asset ou Avatar é alterado.
- O contador só incrementa quando há pelo menos um Renderer ativo e bounds não vazios.
- Cada lane gera log com modelo, quantidade de renderers, bounds, posição, escala e clip.
- A, B e C permanecem independentes e espaçadas em -2,45, 0 e 2,45.
- A câmera enquadra o conjunto completo.
- Os painéis ocupam três colunas responsivas e mostram lane, FBX, clip e quantidade de renderers.
- Pausa, retomada e reinício continuam aplicados aos três PlayableGraphs.

## Arquivo alterado

`Assets/Chapter1AnimationSystem/Runtime/Chapter1SprintAvatarComparisonRuntime.cs`

## Backup

`Backups/Chapter1_SprintAvatarComparisonPresentation_20261229/Chapter1SprintAvatarComparisonRuntime_before_bounds_fix.cs`

## Validação

A validação estática confirmou chaves balanceadas no runtime. A validação visual final deve ser executada no Unity Play Mode. O resultado esperado é:

```text
Lanes rendered with active renderers: 3/3
```

O Console deve conter três logs individuais, um para cada lane, com `renderers` maior que zero e bounds não vazios. Nenhum Sprint foi promovido para produção.

## Interação da interface

Os controles anteriores eram desenhados por `OnGUI`, portanto não eram componentes `UnityEngine.UI.Button` e não participavam do EventSystem. O runtime agora cria um Canvas Screen Space independente com `GraphicRaycaster`, um `EventSystem` e o módulo compatível com `ENABLE_INPUT_SYSTEM` (`InputSystemUIInputModule` ou `StandaloneInputModule`).

Os botões são Unity UI Buttons com `onClick` registrado para `TogglePause` e `Restart`. Ambos percorrem todos os `AnimationClipPlayable`, garantindo que a pausa e o reinício sejam simultâneos.

## Diagnóstico dos PlayableGraphs

O runtime agora mantém um registro por lane contendo modelo, Animator, Graph, Playable, bounds e quantidade de renderers. Cada lane registra no Console `animator`, `avatar`, `graph`, `playing`, clip, duração, renderers, bounds, posição, escala e visibilidade. Heartbeats periódicos registram o tempo de cada Graph; se o tempo não avançar fora de pausa, um aviso específico é emitido.

O FBX A continua sendo `Run_sprint.fbx` Generic e usa o clip original desse arquivo. Se o import do FBX não contiver malha renderizável, a lane A pode possuir Graph válido mas permanecer sem personagem visível; isso é uma limitação real do asset Generic, não deve ser mascarado com um modelo substituto. A aprovação visual da comparação exige `renderers > 0` e tempo avançando nas três lanes.

## Auditoria ponta a ponta

O runtime agora desativa EventSystems preexistentes e cria um EventSystem único da comparação, registra o módulo efetivo (`InputSystemUIInputModule` quando `ENABLE_INPUT_SYSTEM` está definido, caso contrário `StandaloneInputModule`) e confirma o `GraphicRaycaster`. Cada botão tem `Image.raycastTarget=true`, `Button.interactable=true`, um único listener e `EventTrigger` para logar `PointerDown`. Os métodos globais registram `onClick`, pausa/retomada e reinício.

Cada lane também registra Animator habilitado, Avatar, controller, Graph válido/em execução, clip e tempo. A UI atualiza continuamente esses valores. Assim, Graph válido sozinho não é aceito como animação funcional: o tempo precisa avançar, o clip precisa estar conectado e a lane precisa ter renderers ativos.

O diagnóstico do Unity precisa confirmar se o clip exibido no campo `Clip` corresponde à ação esperada e se os heartbeats avançam. Sem esses logs e observação em Play Mode, não é possível declarar a comparação aprovada.
