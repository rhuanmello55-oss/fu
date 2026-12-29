# Organização recomendada dos assets

**Status:** convenção proposta. Estas pastas ainda não foram criadas dentro do projeto Unity.

Não colocar este pacote de conceito dentro de `Assets` até existir mesh real.

## 1. Fora do Unity, agora

```
ArtDirection/FutPro_Players/
  FutPro_Player_ArtDirection.md
  boards/                  pranchas da direção de arte
  production/
    README.md
    01_Modeling_Spec.md
    02_Materials_Textures.md
    03_Humanoid_Rigging.md
    04_Asset_Organization.md
    boards/                pranchas de produção
```

## 2. Dentro do Unity, quando a modelagem começar

```
Assets/Game/Art/Characters/
  Meshes/
    Player_Body_M_LOD0.fbx
    Player_Body_M_LOD1.fbx
    Player_Body_M_LOD2.fbx
    Ball_Match.fbx
  Textures/
    T_Skin_Atlas.png
    T_Kit_Atlas.png
    T_Head_Atlas.png
    T_Boot_Atlas.png
    T_Ball_Atlas.png
    T_Number_Atlas.png
  Materials/
    M_Skin.mat
    M_Kit.mat
    M_Head.mat
    M_Boot.mat
    M_Ball.mat
  Prefabs/
    Player_Match.prefab
    Player_Menu.prefab
    Ball_Match.prefab
```

Animação e estádio ficam fora desta árvore.

## 3. Nomes

- `Player_Body_M` corpo base 1,80 m
- `Player_Body_L`, `_S`, `_B`, `_G` módulos
- `Kit_Home`, `Kit_Away`, `Kit_Alt`, `Kit_GK1`, `Kit_GK2`, `Kit_GK3` como dados de máscara, não como 6 malhas
- `Ball_Match` bola oficial

## 4. Prefab de partida, futuro

`Player_Match` deverá ter:

- LOD Group com os três níveis
- Animator com Avatar Humanoid
- materiais compartilhados
- ponto de nome/número
- sem luz e sem câmera

`Ball_Match` deverá ter malha visual, collider esférico de 0,22 m e material da bola.

Nada disso foi criado nesta etapa.

## 5. Licenças

| Recurso | Origem | Licença |
|---|---|---|
| Pranchas `production/boards/*.jpg` | geradas nesta sessão para o FutPro | conceito interno; não são assets 3D |
| Pranchas anteriores `../boards/*.jpg` | direção de arte anterior | conceito interno |
| Marcas Meridiano FC, VÉRTICE e bola FP | desenho original do projeto | fictícias |
| Pacotes externos de mesh, textura ou fonte | nenhum foi incorporado | se entrar recurso externo, registrar origem e licença antes do uso |
