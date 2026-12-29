# Especificação de modelagem — jogadores e equipamentos

**Status:** guia de produção. Nenhum mesh foi modelado nesta etapa.  
**Alvo:** Unity 6000.7.1f1, URP.  
**Unidade:** 1 unidade = 1 metro. Origem nos pés, Y para cima, Z para a frente do personagem.

## 1. Atleta base

Referência: `boards/01_hero_front_apose.jpg` e `boards/05_turnaround_apose.jpg`.

| Item | Valor |
|---|---|
| Altura | 1,80 m |
| Cabeças | 7,5 a 7,8 |
| Pose de bind | A-pose: braços cerca de 35° do tronco, palmas para dentro, dedos separados |
| Silhueta | atleta profissional, sem cabeça grande e sem mão em bloco |
| Kit de bind | Meridiano principal, para validar volume de tecido |

A vista lateral `boards/03_hero_side_profile.jpg` serve para perfil de cabeça, tronco, short e chuteira. Não usar os braços dessa vista como pose de bind.

### Malha

- Um corpo base reutilizável.
- Topologia em loops no ombro, axila, cotovelo, pulso, virilha, joelho e tornozelo.
- Mãos com cinco dedos separados no LOD0 e no LOD1.
- Rosto com pálpebra, lábio e orelha legíveis no LOD0.
- Roupa com espessura visual: gola, manga, barra da camisa e barra do short.
- Chuteira modelada, não um bloco pintado.

### LODs

| LOD | Uso | Triângulos |
|---|---|---:|
| LOD0 | menu, close, replay | 16 000 a 22 000 |
| LOD1 | partida | 7 000 a 10 000 |
| LOD2 | fundo | 2 500 a 4 000 |

Reduzir primeiro cabelo, dedos internos, cadarço e travas. Manter silhueta, número e cor do kit até o LOD2.

## 2. Base modular

Não modelar 22 corpos únicos. Produzir:

| Módulo | Alvo | Função |
|---|---|---|
| Corpo M | 1,80 m | base padrão |
| Corpo L | 1,90 m | atacante alto |
| Corpo S | 1,72 m | ponta compacto |
| Corpo B | 1,86 m | zagueiro mais largo |
| Corpo G | 1,88 m | goleiro |

Sobre esses corpos, variar cabeça, cabelo, pele e número. A prancha `boards/06_body_modules.jpg` mostra a intenção visual. As alturas da imagem são alvos, não medidas de um modelo existente.

Escala no Unity: o root fica em 1. A diferença de altura vem do mesh ou de um scale uniforme pequeno, nunca de um rig com ossos em escala não uniforme.

## 3. Uniformes

Paleta oficial:

- Marinho `#0E2240`
- Marfim `#F3EEE4`
- Cobre `#C9842A`
- Carvão `#2A2E33`
- Musgo `#2F5A3A`
- Ardósia `#5C6B78`

Cortes únicos para todos os clubes futuros:

- Camisa de linha: manga curta, gola V.
- Goleiro: manga longa, mesmo corpo, luvas.
- Short e meião no mesmo UV de kit.

Escudo no peito esquerdo de quem veste. Marca VÉRTICE pequena no peito direito. Nome e número por máscara ou atlas, não por camisa modelada para cada atleta.

Referência: `boards/07_kit_details.jpg`.

## 4. Chuteiras

Referência: `boards/08_boots_sheet.jpg`.

Modelar um par base com:

- cabedal;
- cadarço ou cobertura;
- lingueta;
- calcanhar;
- solado;
- travas.

Variações de cor, sem malha nova: marinho/cobre, marfim/marinho, carvão/cobre, musgo para goleiro.

No LOD2, cadarço e trava podem simplificar. A silhueta da chuteira permanece.

## 5. Bola

Referência: `boards/09_ball_views.jpg`.

| Item | Valor |
|---|---|
| Diâmetro | 0,22 m |
| Malha visual | 800 a 1 500 triângulos |
| Forma | esfera verdadeira |
| Painéis | layout original marfim, marinho e costura cobre |
| Collider | esfera separada, mesmo diâmetro |

A bola do escudo é um ícone. A bola de jogo segue o layout da prancha da bola.

## 6. Exportação

- Fonte de trabalho: Blender, FBX.
- Apply scale antes do export.
- Forward -Z ou o eixo combinado com o importador Unity, documentado no FBX de teste.
- Sem câmera e sem luz no FBX de jogo.
- Um FBX de corpo+kit por LOD, ou um FBX com os três LODs nomeados `Player_LOD0`, `Player_LOD1`, `Player_LOD2`.

## 7. O que ainda não existe

Mesh, UV final, bake, rig, skin, prefab e integração. As pranchas não substituem um turnaround medido a partir do modelo.
