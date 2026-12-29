# FutPro Mobile — Direção de arte dos jogadores, uniformes e bola

**Status:** proposta visual e especificação de produção.  
**Não é entrega de modelo 3D.** As pranchas desta pasta são imagens conceituais. Nenhum mesh, rig, textura PBR ou prefab de jogo foi produzido nesta etapa.

**Motor alvo:** Unity 6000.7.1f1, URP.  
**Escopo desta pasta:** `ArtDirection/FutPro_Players/`. O projeto Unity principal, os arquivos de animação e o estádio não foram alterados.

Referências de qualidade, sem cópia de elementos proprietários: leitura de câmera, materiais e iluminação de jogos mobile de futebol contemporâneos. Uniformes, escudos, bola, tipografia e marcas abaixo são originais do FutPro.

---

## 1. Direção de arte

O FutPro deve parecer futebol profissional visto de uma câmera de transmissão mobile: atletas reais, tecido legível, gramado e refletores, silhueta clara a 15–40 metros.

Pilares:

1. **Realismo 3D.** Proporção humana, anatomia natural, pele e tecido com resposta de luz crível.
2. **Leitura de jogo.** Número, cor do kit e silhueta precisam separar os dois times mesmo em tela pequena.
3. **Identidade própria.** Marinho tinta, marfim e cobre. Nada de kits, escudos ou bolas de clubes e marcas reais.
4. **Mobile moderno.** Detalhe concentrado onde a câmera chega perto: rosto, chuteira, costura, bola. Longe, o kit e o número carregam a leitura.

Iluminação de partida: key light de refletor, fill frio baixo, rim suave no ombro e na bola. Evitar look plástico, outline de desenho e personagem toy.

O que evitar: proporção Roblox, cabeça grande, mão em bloco, uniforme chapado sem costura, bola lisa sem painel, celebridade reconhecível.

---

## 2. Padrão visual dos atletas

### Proporção

| Medida | Padrão de produção |
|---|---|
| Altura de jogo | 1,68 m a 1,96 m, média 1,80 m |
| Cabeças | 7,5 a 7,8 |
| Ombros | largura natural de atleta, sem exagero de fisiculturista |
| Mãos e pés | tamanho real; chuteira cobre o pé sem deformar o tornozelo |
| Pescoço | visível acima da gola em V |

Silhueta: tronco atlético, coxa e panturrilha de jogador, joelho e cotovelo com volume. Em vista lateral, a cabeça não pode avançar demais nem afundar no peito.

### Cabeça e rosto

- Crânio, mandíbula, orelha e pescoço com anatomia adulta.
- Olhos no terço médio da cabeça.
- Diversidade de tom de pele, cabelo e traço. Os rostos das pranchas são fictícios.
- Sem caricatura e sem semelhança com jogador real.

### Corpo, uniforme e equipamento

- Camisa com volume de tecido, gola, manga e barra.
- Short com barra e leve folga na coxa.
- Meião até abaixo do joelho, com faixa de identidade.
- Chuteira modelada: cabedal, cadarço ou cobertura, solado e travas.
- Goleiro: manga longa, luva com palma e dorso distintos.

A prancha `boards/01_player_turnaround.jpg` define frente, perfil e costas. A prancha `boards/05_faces_diversity.jpg` define o padrão de rosto.

---

## 3. Identidade FutPro e uniformes

Clube de vitrine desta proposta: **Meridiano FC**, fictício.  
Fabricante fictício de material esportivo: **VÉRTICE**.

### Paleta oficial

| Nome | Hex | Uso |
|---|---|---|
| Marinho tinta | `#0E2240` | kit principal, texto escuro |
| Marfim | `#F3EEE4` | kit visitante, números claros |
| Cobre | `#C9842A` | faixa, filete, detalhe de marca |
| Carvão | `#2A2E33` | kit alternativo |
| Musgo | `#2F5A3A` | goleiro 1 |
| Ocre | `#C9842A` | goleiro 2, mesmo cobre em área maior |
| Ardósia | `#5C6B78` | goleiro 3 |
| Pele média | `#8D5A3C` | referência, não é tom único |

### Kits

| Kit | Camisa | Short | Meião |
|---|---|---|---|
| Principal | marinho, gola V marfim, faixa vertical cobre no peito esquerdo de quem veste | marinho | marinho, faixa cobre |
| Visitante | marfim, gola V marinho | marinho | marfim |
| Alternativo | carvão, faixa diagonal cobre do ombro ao quadril | carvão | carvão, faixa cobre |
| Goleiro 1 | musgo, manga longa | musgo | musgo |
| Goleiro 2 | ocre, manga longa | ocre | ocre |
| Goleiro 3 | ardósia, manga longa | ardósia | ardósia |

Regras:

- Escudo Meridiano no peito esquerdo de quem veste.
- Marca VÉRTICE pequena no peito direito. Sem Nike, Adidas, Puma ou similar.
- Nome nas costas, acima do número. Número também no short, lado esquerdo.
- Goleiro nunca usa o kit de linha do próprio time nem um kit que se confunda com o adversário.
- Contraste mínimo: número e fundo da camisa precisam se separar em captura de tela de partida.

Tipografia de camisa: condensada atlética, original. Se a produção usar fonte externa, somente família com licença documentada, por exemplo SIL Open Font License. A prancha `boards/06_crest_brand.jpg` é referência de composição, não arquivo final de vetor.

A prancha oficial de kits é `boards/02_kits_lineup.jpg`.

### Sistema para outros clubes

Cada clube futuro recebe:

- 1 cor dominante, 1 cor de apoio, 1 metal ou acento;
- escudo original com um sinal geométrico próprio;
- os mesmos cortes de gola, manga, short e meião do Meridiano, para o pipeline de malha permanecer único.

---

## 4. Bola

Especificação oficial, independente do texto decorativo da prancha conceitual:

| Item | Valor |
|---|---|
| Tipo | bola de campo, tamanho 5 |
| Diâmetro | 0,22 m |
| Circunferência | 0,68 m a 0,70 m |
| Massa de referência | 0,41 kg a 0,45 kg |
| Geometria | esfera verdadeira; painéis na superfície, sem deformar o volume |
| Painéis | layout original de gomos curvos marfim e marinho, costura cobre |
| Material | sintético com microgranulado, roughness médio, leve clear coat |
| Marca | monograma FP original; sem selo de federação real |

A bola precisa girar com leitura de painel. Em movimento, o highlight acompanha a luz do estádio e não vira um disco branco.

Prancha: `boards/03_ball_concept.jpg`. O desenho da bola no escudo é um ícone simplificado. A bola de jogo segue o layout original da prancha da bola, não o pentágono clássico do ícone.

---

## 5. Paleta de materiais

| Superfície | Shader alvo | Notas |
|---|---|---|
| Pele | URP Lit, ou shader de pele simplificado | subsurface fraco; variação por máscara, sem 22 texturas únicas de 4K |
| Cabelo | cards ou helmet curto + alpha clip | evitar strand hair no mobile de partida |
| Camisa / short / meião | URP Lit | albedo, normal leve de trama, roughness alto |
| Chuteira | URP Lit | cabedal mais liso, solado mais rugoso, travas com metal fosco |
| Luva | URP Lit | palma com grip, dorso fosco |
| Bola | URP Lit + clear coat baixo | costura no normal map |

Prancha: `boards/04_materials_boots.jpg`.

---

## 6. Especificação de modelagem 3D

Ainda não há modelo. Quando a produção começar:

### Jogador

- Malha base única, topologia de deformação em ombro, axila, cotovelo, virilha, joelho e tornozelo.
- Rig Humanoid compatível com os FBX já usados no sandbox de animação.
- Blendshapes mínimos de gameplay: nenhum obrigatório na partida. Retrato de menu pode ter 8 a 12 shapes faciais.
- Roupa no mesmo mesh do corpo, ou mesh de kit separado com o mesmo esqueleto. Preferência mobile: corpo + kit no mesmo FBX, materiais separados.
- UV sem overlap nas áreas de número e nome. Número e nome entram por decal ou máscara, não por 22 camisas modeladas.
- Escala: 1 unidade Unity = 1 metro. Origem nos pés, Y para cima.

### LODs do jogador

| LOD | Distância de uso | Triângulos | Textura |
|---|---|---:|---|
| LOD0 | menu, replay, close | 16 000 a 22 000 | 2048 corpo/kit |
| LOD1 | partida, câmera padrão | 7 000 a 10 000 | 1024 |
| LOD2 | fundo, minimapa 3D se houver | 2 500 a 4 000 | 512 |

Cabelo, dedos e travas perdem detalhe primeiro. Silhueta, número e cor do kit permanecem até o LOD2.

### Bola

- 800 a 1 500 triângulos.
- UV única, textura 1024 na partida, 2048 só em close de menu.
- Collider esférico separado da malha visual.
- Sem rigidbody visual diferente da escala 0,22 m.

### Chuteira e luva

Modeladas no LOD0 e LOD1. No LOD2, a chuteira pode perder cadarço e manter a silhueta e a cor.

---

## 7. Requisitos técnicos para Unity

- Pipeline: URP, já referenciado em `unity/FutProMobile/ProjectSettings/GraphicsSettings.asset`.
- Import de personagem: Rig Humanoid, Avatar válido, scale 1.
- Materiais: URP Lit. Sem Standard shader novo.
- Compressão Android: ASTC 6x6 para kit e pele de partida; ASTC 4x4 só em retrato.
- Read/Write desligado em mesh de jogo.
- GPU instancing nos materiais de kit quando o shader permitir.
- Sombras: um cascade curto na partida; blob shadow se o aparelho cair de faixa.
- 22 jogadores + bola precisam caber no orçamento sem lightmap novo por atleta.
- Nomes e números: atlas ou render texture compartilhada, atualizada na escalação, não 22 materiais únicos.
- Prefab futuro sugerido, ainda não criado: `Player_Match`, `Player_Menu`, `Ball_Match`.

Integração com animação: o mesh precisa de ombros e quadril estáveis para os clips Humanoid. Esta direção não altera clips, controllers nem o trabalho de reconstrução de movimento.

Integração com estádio: o kit marinho e o marfim foram escolhidos para separar do gramado verde. O goleiro musgo exige short e meião da mesma família, e nunca entra em campo com kit de linha.

---

## 8. Complexidade e otimização mobile

Estimativa para um vertical slice com 2 kits de linha, 2 de goleiro e 1 bola:

| Pacote | Complexidade | Observação |
|---|---|---|
| Malha base + rig + LODs | alta | uma vez; reutilizada por todos os atletas |
| 6 kits Meridiano | média | máscaras de cor sobre o mesmo UV |
| 8 a 12 cabeças | alta | o custo real de variedade |
| Bola | baixa | um asset |
| 20 clubes | média se houver máscara; alta se cada clube ganhar malha própria |

Orçamento de partida, aparelho intermediário:

- 22 × LOD1 ≈ 150 000 a 220 000 triângulos de jogadores.
- Bola abaixo de 2 000.
- Texturas de partida residentes: atlas de pele, atlas de kit, bola, chuteira.
- Meta: 30 fps estáveis no aparelho alvo; 60 fps só se o estádio e a sombra couberem.

Não produzir 22 heróis únicos em 4K. Variar cabeça, pele, cabelo e número sobre o mesmo corpo.

---

## 9. Origem e licença

| Recurso | Origem | Licença / status |
|---|---|---|
| Pranchas `boards/*.jpg` | geradas nesta sessão a partir de prompts originais do FutPro | conceito interno do projeto; não são assets 3D |
| Escudo Meridiano FC | desenho original desta direção | fictício |
| Marca VÉRTICE | desenho original desta direção | fictícia |
| Bola FP | desenho original desta direção | fictícia |
| Capturas `apk_screen.png` e `apk_match.png` | build atual do próprio projeto | só diagnóstico do visual antigo |
| eFootball Mobile e EA SPORTS FC Mobile | citadas só como barra de qualidade | nenhum asset, kit ou marca desses jogos foi usado |
| Fontes externas | nenhuma foi incorporada | se entrar fonte, documentar OFL ou licença comercial antes do uso |

Nenhum uniforme, escudo, bola ou personagem de outro jogo foi copiado.

---

## 10. O que esta etapa não entrega

- Modelo 3D, rig, blendshape ou prefab.
- Textura PBR final.
- Vetor final de escudo.
- Integração no Unity.
- Aprovação para substituir os jogadores atuais da partida.

Próxima produção sugerida: modelar o corpo base LOD0/LOD1, o kit principal do Meridiano e a bola, e só então validar silhueta, skinning e leitura na câmera de partida.
