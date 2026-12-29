# FutPro Mobile — Plano de Produção Visual 3D

Status: plano técnico. Não implementado; nenhum asset foi comprado ou baixado.

## Ordem de produção

### Fase V0 — personagem humano base

1. Criar uma cópia de trabalho isolada do `Player.prefab` dentro do sandbox, sem alterar o original.
2. Confirmar renderer, esqueleto, Avatar Humanoid, escala, orientação e materiais.
3. Separar visual e lógica: um `PlayerVisualRoot` filho recebe malha, materiais, Animator e sockets; o objeto lógico mantém `PlayerMovementController`, `PlayerInputProvider`, `PlayerAttributes`, Vértice Assist, posse e condução.
4. Adicionar uma referência de `Transform` visual ao controlador somente em uma etapa futura, sem fazer o visual controlar a posição física.
5. Validar o personagem parado, em movimento temporário e com a bola.

### Fase V1 — leitura esportiva

- Uniforme original com camisa, shorts e meias coerentes.
- Chuteiras separadas ou integradas à malha, conforme asset realmente disponível.
- Materiais URP Lit com albedo, normal e mask/roughness quando existirem.
- Variação de cor de equipe por material instanciado, sem duplicar malhas.
- Goleiro com silhueta e paleta próprias, reaproveitando `Goalkeeper.prefab` após validação.

### Fase V2 — campo e iluminação

- Reutilizar `stadium_field.fbx`, `stadium_goals.fbx` e `Mat_Grass`/texturas existentes.
- Conferir escala, linhas, traves, redes, colisores e origem do campo.
- Usar iluminação URP com sombra principal, ambiente controlado e perfil mobile.
- Não produzir arquibancadas completas antes do personagem humano passar pelo gate visual.

### Fase V3 — apresentação de gameplay

- Câmera de acompanhamento com foco na bola e no jogador em ação.
- Distância, altura, FOV e amortecimento ajustáveis por perfil de câmera.
- Jogador sempre legível contra o gramado, sem exposição que lave materiais.
- HUD separado do visual 3D e com contraste suficiente.

## Arquitetura de integração

```text
Gameplay Player (posição, colisão, atributos, input, posse)
        |
        +-- PlayerVisualRoot (malha, Animator, materiais, sockets)
        +-- BallContactPoint (referência visual, não posse artificial)
        +-- EquipmentVisuals (uniforme, chuteira, acessórios)
```

O modelo visual não deve conter a lógica de movimentação. `PlayerMovementController` continua controlando o objeto lógico; `PlayerInputProvider`, `PlayerAttributes`, Vértice Assist, física da bola, posse e condução permanecem independentes. A animação futura consulta velocidade/direção reais e não cria posição mundial.

## Materiais e shaders

- Preferir URP Lit para personagens e ambiente.
- Usar instancing e variantes de material por equipe.
- Evitar transparência, shader customizado pesado e texturas excessivas.
- Personagem: atlas de camisa/pele/equipamento quando a produção tiver esses assets.
- Campo: reutilizar albedo, normal e roughness existentes, com tiling controlado.
- Criar fallback mobile com normal reduzida e sombras simplificadas.

## Android

- LOD0 para foco próximo, LOD1/LOD2 para distância.
- Limitar skinned mesh renderers e materiais por jogador.
- Usar GPU skinning e testar custo de animação com 22 jogadores.
- Atlas de textura por conjunto visual.
- Culling por distância e sombras seletivas.
- Perfilar CPU/GPU/memória em aparelho-alvo antes de aumentar detalhe.

## Gates de qualidade

1. Personagem humano existente identificado e renderizando corretamente.
2. Escala e postura coerentes com campo e bola.
3. Material sem branco estourado, z-fighting ou ausência de textura.
4. Movimento lógico continua funcionando sem depender do visual.
5. Bola permanece independente e visível.
6. Animator e Avatar são válidos; nenhum Sprint reprovado é promovido.
7. Captura visual no Unity Editor em 16:9.
8. Perfil Android medido.

## O que ainda precisa ser produzido ou adquirido

- Pacote humano 3D de produção somente se `Player.prefab` não atender ao padrão após auditoria visual.
- Uniformes 3D, chuteiras, meias e acessórios, caso não possam ser modelados internamente com autorização.
- LODs e atlas de personagens.
- Materiais/shaders de personagem compatíveis com URP mobile.
- Redes e detalhes adicionais de campo, se o estádio existente não os contiver com qualidade suficiente.

Nenhum desses itens deve ser comprado ou baixado sem autorização. A próxima ação recomendada é construir uma cena de validação isolada com uma cópia do `Player.prefab`, sem integrar ao GameplaySandbox nem ao jogo principal.
