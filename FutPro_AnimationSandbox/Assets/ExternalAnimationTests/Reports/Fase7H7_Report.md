# Fase 7H.7 - Descoberta de clips

## Causa identificada

O Contact Lab pesquisava modelos FBX, mas dependia exclusivamente de LoadAllAssetsAtPath para obter subassets. A atualização não forçava reimportação síncrona e não havia fallback para LoadAssetAtPath<AnimationClip>. Isso podia deixar a lista antiga ou vazia após cópias/reimportações.

## Correção aplicada

- Busca mantida recursiva em Assets/Game/Animations/Players e Assets/ExternalAnimationTests.
- Suporte a FBX e .anim.
- AssetDatabase.Refresh(ForceSynchronousImport) no botão de atualização.
- Fallback para carregar diretamente o AnimationClip.
- Os nomes continuam incluindo o arquivo de origem.

## Verificação dos três assets

| Arquivo | Clip | Avatar | Player Sandbox | Status |
|---|---|---|---|---|
| Kneeing Soccerball_Humanoid_Test.fbx | subasset incorporado | válido/Humanoid | carregável | TECNICAMENTE VÁLIDA |
| Stall Soccerball_Humanoid_Test.fbx | subasset incorporado | válido/Humanoid | carregável | TECNICAMENTE VÁLIDA |
| Receive_Humanoid_Test.fbx | subasset incorporado | válido/Humanoid | carregável | TECNICAMENTE VÁLIDA |

A avaliação visual permanece pendente.
