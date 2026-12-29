# FutPro Mobile — integração Meridiano FC: estado da implementação

**Projeto:** `C:\Users\rhuan\Desktop\futebol pro mobile\unity\FutProMobile`  
**Unity:** 6000.7.1f1  
**Resultado:** integração preparada no código e nos assets, mas **não validada em Play Mode**. Nenhum APK foi gerado.

## Inspeção técnica

- O fluxo real é `FutProApp.StartMatch()` → `BuildWorld()` → `Stadium.Build(out cam)`. `MatchSim` usa `HalfLength = 50`, `HalfWidth = 34`, `GoalHalf = 3.66` e `GoalHeight = 2.44`.
- Os seis FBXs da entrega foram inspecionados em Blender 5.3.1: `stadium_field`, `stadium_stands`, `stadium_roof`, `stadium_lights`, `stadium_goals` e `stadium_ads`. Os limites das linhas do campo são ±52.5 no eixo longitudinal e ±34 no eixo lateral; o mesh de campo tem 105 × 68 m de linhas. As traves têm abertura de 7.56 m e altura de 2.56 m.
- O prefab de preview não contém câmeras ou componentes `Light`, mas tem 35 `MeshCollider`s. Os cinco objetos de câmera estão na cena `StadiumPreview.unity`, não no prefab.
- Problema de material confirmado no preview: os 35 `MeshRenderer`s apontavam para `Mat_Concrete`; assim, o gramado e as marcações não recebiam seus materiais de grama e linha. O FBX de refletores é uma malha, importada com `importLights: 0`; não fornece componentes de luz.
- A nota de entrega aponta origem local em `FutPro_StadiumSandbox`, mas não contém licença. Direitos de redistribuição/comerciais permanecem não confirmados.

## Alterações preparadas

- Criado `Assets/Game/Prefabs/Stadium/MeridianoFC_Stadium.prefab`, sem câmera, luz ou collider. O campo recebeu escala longitudinal `0.95238096`, levando os gols de gameplay a ±50 m sem alterar os 68 m de largura. A malha de gol recebeu escala vertical `0.953125` e lateral `0.96825397`, para 2.44 × 7.32 m.
- Copiados para `Assets/Game/Art/Environment/Stadium/MeridianoFC/` os seis FBXs e as oito texturas com GUIDs próprios. Os mapas normais da cópia de produção usam `TextureImporterType.NormalMap`; os FBXs de origem não foram alterados.
- Criadas cópias URP/Lit dos materiais usados, com atribuição por peça no prefab: grama, linhas, arquibancada, concreto/publicidade e aço. Os materiais/arquivos do preview foram preservados.
- Criado `Assets/Resources/Stadium/MeridianoStadiumPrefabReference.asset` e sua classe de referência.
- Modificado `Assets/Scripts/FutPro.Stadium.cs`: `Build()` tenta carregar a referência de produção e instancia apenas o Meridiano; se não carregá-la, cai no builder antigo. A câmera de partida e a luz direcional continuam criadas com os valores anteriores. Nenhuma mudança foi feita em `FutPro.App.cs`, `FutPro.Match.cs`, controles, IA ou física.

## Verificações realizadas

- O prefab de produção tem 35 renderers, 0 colliders, 0 câmeras e 0 componentes `Light`.
- Todos os GUIDs de dependências do prefab resolvem para assets existentes; o asset de `Resources` aponta para o script e prefab criados.
- O prefab de preview permanece byte a byte igual ao backup. Os seis FBXs originais também foram comparados com o backup anterior e permanecem byte a byte iguais.
- Backup de `FutPro.Stadium.cs` e do prefab de preview: `Auditorias/FaseVisual02/Backup/IntegracaoMeridiano_20261228_164917/`.

## Validação pendente

Não consegui executar a compilação atual, abrir `Main` em Play Mode nem capturar a partida. A janela Unity aparece ativa para o projeto, mas a automação reportou `Accessibility state unavailable for window 1312630` e capturou o navegador em vez do Editor. O `Logs/Editor.log` não recebeu registros depois das mudanças (última gravação observada: 16:37:58; os arquivos foram alterados depois), então ele não comprova importação nem compilação desta implementação. Não abri outra Unity e não encerrei processos.

Por esse motivo, não afirmo que o estádio está carregando na partida, que as referências foram importadas com sucesso, que a aparência está aprovada ou que os sistemas de gol/reinício foram testados. **Não gerei APK**, pois isso seria anterior à validação solicitada.

Também não foram criados emissores de luz nos refletores: por enquanto, a cena de partida mantém a luz direcional anterior. O modelo de publicidade não traz uma textura/identidade visual dedicada documentada.

## Próximo passo necessário

A validação deve ocorrer no Editor já aberto: importar/recompilar os novos assets, abrir `Assets/Game/Scenes/Main.unity`, entrar em Play Mode e iniciar uma partida. Confirmar um único `MatchWorld`, um `MeridianoFC_Stadium`, uma câmera de partida, campo/gols alinhados e iluminação antes de gerar um APK com nome novo. A avaliação visual e a integração continuam **pendentes** até essa execução.
