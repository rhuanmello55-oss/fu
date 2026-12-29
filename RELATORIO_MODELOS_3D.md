# RELATORIO_MODELOS_3D.md — Football Legends / Futebol Pro Mobile

## 1. Modelos já disponíveis no projeto
- **Em `Assets/Game/` (raiz)**:
  - Nenhum arquivo `.fbx`, `.glb` ou `.gltf` foi importado ainda em `Assets/Game/Art/Characters/`, `Assets/Game/Art/Stadium/` ou `Assets/Game/Art/Cards/`.
- **Em `unity/FutProMobile/Assets/Game/Animations/Players/`** (16 animações FBX de futebol já presentes):
  - `Dribble.fbx`, `Soccer Idle.fbx`, `Offensive Idle.fbx`, `Strike Foward Jog.fbx`, `Standing Up.fbx`
  - `Soccer Pass.fbx`, `Kick Soccerball.fbx`, `Receive Soccerball.fbx`, `Header Soccerball.fbx`, `Soccer Tackle.fbx`
  - `Goalkeeper Idle.fbx`, `Goalkeeper Sidestep.fbx`, `Goalkeeper Catch.fbx`, `Goalkeeper Diving Save.fbx`, `Goalkeeper Body Block.fbx`, `Goalie Throw.fbx`
- **Em `download/mocap/iClone/`**: clipes de captura de movimento adicionais (drible e embaixadinha).

## 2. Modelos que faltam
- **Jogador 3D com Rigging Humanoide** (`playerPrefab` em `Assets/Game/Art/Characters/`): malha humana proporcional com esqueleto Humanoid compatível com as animações FBX.
- **Uniformes / Variações de Kit**: texturas/materiais de camisa, calção, meião e chuteira para os 20 clubes.
- **Estádio 3D Completo** (`stadiumPrefab` em `Assets/Game/Art/Stadium/`): arquibancadas, cobertura, túneis, refletores, telões, placas publicitárias e traves com rede.
- **Bola 3D oficial**: modelo `.fbx`/`.glb` com textura PBR.

## 3. Animações necessárias
- **Já disponíveis**: Idle (`Soccer Idle`, `Offensive Idle`), Corrida/Drible (`Dribble`, `Strike Foward Jog`), Passe (`Soccer Pass`), Chute (`Kick Soccerball`), Recepção (`Receive Soccerball`), Cabeceio (`Header Soccerball`), Carrinho (`Soccer Tackle`) e Goleiro (6 clipes).
- **Faltando**:
  - Comemoração de gol (ex.: corrida + salto/punho).
  - Pose de destaque para a Home Screen 3D (integrada ao `AnimatorController`).

## 4. Materiais necessários
- `pitchMaterial` (`Assets/Game/Art/Materials/`): material PBR para gramado com faixas de corte e textura de grama.
- `stadiumMaterial`: material para concreto/estrutura e arquibancada.
- Materiais de uniforme (camisa, calção, meião) e pele com suporte a `Standard` / URP Lit.

## 5. Problemas de importação
- As animações FBX estão atualmente em `unity/FutProMobile/Assets/Game/Animations/Players/`, enquanto `Assets/Game/Animations/Players/` na raiz está vazio.
- Sem um modelo de personagem com **Rig = Humanoid** importado em `Assets/Game/Art/Characters/`, o `Animator` não consegue reproduzir os clipes FBX no `ShowcasePlayer3D_Model`.
- `HomeScene3DBuilder.cs` já possui os campos `[SerializeField]` (`stadiumPrefab`, `playerPrefab`, `playerAnimatorController`, `pitchMaterial`, `stadiumMaterial`) prontos para receber os assets reais assim que importados no Unity Editor.

## 6. Próximas etapas
1. Importar o modelo FBX/GLB do jogador humanoide em `Assets/Game/Art/Characters/` com **Rig > Animation Type = Humanoid**.
2. Importar o modelo FBX/GLB do estádio em `Assets/Game/Art/Stadium/`.
3. Criar o `AnimatorController` ligando `Soccer Idle.fbx` (e demais clipes) e atribuir em `playerAnimatorController`.
4. Arrastar os prefabs e materiais para `playerPrefab`, `stadiumPrefab`, `pitchMaterial` e `stadiumMaterial` no Inspector do `HomeManager` em `Main.unity`.
