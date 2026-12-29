# Requisitos de rigging Humanoid

**Status:** requisitos. Nenhum rig foi criado nesta etapa.  
**Unity:** 6000.7.1f1, Avatar Humanoid.

Esta pasta não altera os sistemas de animação. O rig só precisa ser compatível com um Avatar Humanoid válido.

## 1. Bind pose

- A-pose, igual à prancha frontal e ao turnaround.
- Pés no chão, origem no meio dos pés.
- Escala 1,80 m no corpo base.
- Sem pose de chute, corrida ou defesa no arquivo de bind.

## 2. Ossos mínimos

Obrigatórios para Humanoid:

- Hips, Spine, Chest, Neck, Head
- Left/Right Shoulder, UpperArm, LowerArm, Hand
- Left/Right UpperLeg, LowerLeg, Foot, Toes

Dedos: pelo menos proximal de polegar, indicador e médio no LOD0/LOD1, para a mão não parecer luva rígida. LOD2 pode reduzir dedos.

Nomes sugeridos, estáveis:

`Hips`, `Spine`, `Chest`, `Neck`, `Head`, `LeftUpperArm`, `LeftLowerArm`, `LeftHand`, e os equivalentes direitos e das pernas.

## 3. Skin

- Máximo 4 influências por vértice no mobile.
- Ombro e axila sem candy-wrapper extremo na A-pose e numa elevação de braço de teste.
- Quadril e virilha estáveis no agacho curto.
- Joelho com volume, sem colapso.
- Camisa e short seguem o mesmo esqueleto do corpo.

## 4. Importação Unity

- Rig: Humanoid
- Avatar Definition: Create From This Model
- Validar Avatar antes de qualquer prefab
- Scale Factor 1
- Animation Type não pode ficar Generic se o destino for o Avatar Humanoid do jogo

O teste de rig é técnico: o Avatar fica verde e o mesh não explode em T-pose de configuração. A aprovação de movimento pertence ao trabalho de animação, fora deste pacote.

## 5. Root e pés

- Root no chão, entre os pés.
- Sem root motion embutido no mesh.
- Altura dos olhos e do quadril coerente com 1,80 m.

## 6. Entrega futura do rig

Quando existir, o pacote de rig deverá incluir o FBX, o Avatar validado e uma captura da A-pose. Até lá, este documento é só requisito.
