# FUTPRO VISUAL MASTER SPEC

**Documento:** padrão visual definitivo da partida  
**Produto:** FutPro Mobile  
**Identidade:** Meridiano FC — VÉRTICE  
**Motor alvo:** Unity 6000.7.1f1, URP  
**DCC alvo:** Blender, 1 unidade = 1 metro  
**Data:** 28 de dezembro de 2026  
**Status:** especificação e direção de arte. **Nenhum modelo 3D de produção foi entregue nesta etapa.** As pranchas em `ArtDirection/FutPro_Match/boards/` são imagens conceituais.

Este documento é o padrão que estádio, gramado, jogadores, uniformes, bola, iluminação e câmera devem seguir. Jogadores, kits e bola já têm pacote complementar em `ArtDirection/FutPro_Players/`. Em conflito de identidade, vale a paleta e a nomenclatura deste master spec. Em conflito de malha de atleta, vale o pacote de produção dos jogadores, desde que a escala de partida deste documento seja respeitada.

Referência de qualidade: leitura de câmera, materiais e iluminação de futebol 3D mobile contemporâneo. **Não copiar** estádios, kits, bolas, HUD, câmeras proprietárias, tipografia ou marcas de eFootball, EA SPORTS FC, clubes reais ou federações.

---

## 0. Como ler este documento

| Tipo | Significado |
|---|---|
| Medida oficial | Número a executar em Blender e Unity |
| Alvo visual | Aparência a atingir; a prancha ilustra a intenção |
| Estado atual | O que a captura e o código mostram hoje |
| Conceito | Imagem gerada para direção; não é asset de jogo |

Unidade de mundo: **1 Unity unit = 1 metro**.  
Eixo: **Y para cima**, **X no comprimento do campo**, **Z na largura**.  
Origem do estádio: **centro do campo**, círculo central em `(0, 0, 0)`, gramado em `Y = 0`.

---

## 1. Diagnóstico da captura atual

A captura de partida analisada é `apk_match.png` e `apk_move.png`, copiadas para `ArtDirection/FutPro_Match/current/`. Não chegou um anexo novo distinto dessas capturas. O estádio em sandbox (`FutPro_StadiumSandbox/shots/`) entra como evidência complementar de geometria, sem alterar esse trabalho.

### 1.1 O que a tela mostra

| Problema | Evidência na captura | Causa técnica observada |
|---|---|---|
| Campo artificial | Faixas verde-néon e verde-escuro, chapadas, sem fibra | 18 cubos `GrassStripe` com cores `(0.18, 0.58, 0.26)` e `(0.08, 0.36, 0.15)` |
| Gramado sem natureza | Sem variação de lâmina, desgaste, sujeira ou resposta de luz | Material URP Lit só com cor, smoothness `0.06`, reflexo e specular desligados |
| Arquibancada deslocada | Blocos cinza/vermelho empilhados, cobertura solta, vãos | `Stands()` monta caixas; sandbox mostra fragmentos vermelhos flutuando e runoff cinza |
| Jogadores pequenos | Figuras roxas mínimas, pose ilegível | Câmera alta e distante; malha de bloco ou leitura insuficiente no enquadramento |
| Proporção incoerente | Bola grande demais perto do jogador; campo parece maquete | Visual da bola `localScale = 0.72` (diâmetro 0,72 m); física `BallRadius = 0.22` (diâmetro 0,44 m) |
| Iluminação inadequada | Luz plana, céu sólido, sombra fraca, sem volume | Directional `1.15`, ambient chapado, fog off, clear color sólido |
| Longe de futebol profissional | HUD cobre o gramado; estádio de primitive; kits sem tecido | Fallback de estádio + UI de partida em cima da área útil |

### 1.2 Números do estado atual

Fonte: `unity/FutProMobile/Assets/Scripts/FutPro.Stadium.cs`, `FutPro.App.cs`, `FutPro.Match.cs`.

| Item | Valor atual | Valor oficial deste spec |
|---|---|---|
| Comprimento jogável | 100 m (`HalfLength = 50`) | **105 m** visual e de produção; gameplay deve ser alinhado |
| Largura | 68 m | 68 m |
| Linhas | 100 × 68, algumas marcas aproximadas | Lei do jogo, tabela da seção 4 |
| Bola visual | esfera Unity escala 0,72 → **Ø 0,72 m** | **Ø 0,22 m** |
| Bola física | raio **0,22 m** | raio **0,11 m** |
| Altura da bola no chão | `ballY` mínimo 0,36 no visual; física 0,22 | **0,11 m** |
| Jogador fallback | cubos + esfera, ~1,74 m | atleta 1,68–1,96 m, média 1,80 m |
| Câmera inicial | `(-10, 13.5, 19)`, FOV 42 | ver seção 9 |
| Câmera de jogo | offset `(-10, 20, 26)`, FOV 42 | mais baixa e mais próxima |
| Sol | Euler `(48, -28, 0)`, intensidade 1,15 | seção 8 |
| Céu | cor sólida | skybox ou gradient URP, sem clear chapado |

A bola atual tem três escalas ao mesmo tempo: física 0,44 m, visual 0,72 m, real 0,22 m. Isso sozinho quebra a leitura profissional.

### 1.3 Critério de saída do estado atual

A partida só entra no padrão FutPro quando, na mesma câmera de transmissão:

1. o gramado lê como grama, não como plástico listrado;
2. o estádio é um bowl contínuo, sem peça flutuando;
3. um jogador de 1,80 m e uma bola de 0,22 m cabem na mesma foto de escala;
4. o número da camisa é legível no jogador controlado;
5. há sombra de contato sob pé e bola;
6. o centro do gramado permanece jogável, sem HUD no miolo.

---

## 2. Identidade visual da partida

### 2.1 Paleta oficial

| Nome | Hex | Uso na partida |
|---|---|---|
| Marinho | `#0E2240` | assentos, kit principal, céu noturno profundo, UI de estádio |
| Marfim | `#F3EEE4` | concreto claro, linhas de kit visitante, bola, texto claro |
| Cobre | `#C9842A` | filete de cobertura, metal de refletor, acento de kit, costura da bola |
| Carvão | `#2A2E33` | estrutura, sombra de arquibancada, solado, rede em contraluz |
| Musgo | `#2F5A3A` | acento de marca e entorno; **não** é o albedo do gramado |
| Ardósia | `#5C6B78` | estrutura secundária, arquibancada distante, névoa |

O gramado **não** usa Musgo chapado. Musgo é cor de identidade. A grama usa a família da seção 4.

### 2.2 Nome do estádio

**Estádio Meridiano.** Bowl profissional compacto, original. Sem copiar Maracanã, Bernabéu, Allianz ou qualquer estádio de jogo licenciado.

Capacidade visual alvo: leitura de casa média-grande, cerca de 28–36 mil lugares na silhueta. Não é obrigatório modelar cada assento no LOD de partida.

### 2.3 O que a partida deve parecer

Futebol profissional visto de transmissão mobile: gramado natural, atletas em escala real, estádio contínuo, luz com direção, bola pequena e pesada no olhar.

Evitar: campo de mesa, listra néon, jogador cápsula, estádio de cubos, céu de cor única, bola de praia, outline de desenho, look toy.

---

## 3. Arquitetura do estádio profissional

Prancha: `ArtDirection/FutPro_Match/boards/02_stadium_architecture.jpg`  
Alvo de partida: `ArtDirection/FutPro_Match/boards/01_broadcast_target.jpg`

A prancha de arquitetura é conceito. A volumetria real deve seguir as medidas abaixo, mesmo que a imagem gerada tenha comprimido o comprimento do campo.

### 3.1 Planta

```
                    Z+  arquibancada norte (lateral)
        +--------------------------------------------------+
        |  runoff 4.0 m                                    |
        |     +--------------------------------------+     |
        |     |           CAMPO 105 x 68             |     |
 X- gol |     |                                      |     | X+ gol
        |     +--------------------------------------+     |
        |  runoff 4.0 m                                    |
        +--------------------------------------------------+
                    Z-  arquibancada sul (câmera principal)
```

| Zona | Medida |
|---|---|
| Campo | 105,00 × 68,00 m |
| Runoff de grama além da linha | 3,50 m nas laterais, 4,50 m atrás do gol |
| Faixa técnica / boards | 0,90–1,20 m de altura, a 1,00 m do runoff |
| Distância da linha lateral à primeira fila | 8,50–11,00 m |
| Distância da linha de fundo à primeira fila | 10,00–13,00 m |
| Envelope externo do bowl | cerca de 180 × 140 m, sem cidade obrigatória no mobile |

Origem no centro. Linha de fundo leste em `X = +52,50`. Lateral norte em `Z = +34,00`.

### 3.2 Bowl

O estádio é **um volume contínuo**. Quatro arquibancadas se encontram nos cantos. Proibido fragmento solto, arquibancada flutuando, cobertura sem pilar ou vão de céu entre setores.

| Peça | Especificação |
|---|---|
| Lateral principal (câmera) | 2 anéis; anel inferior 18–22 filas; anel superior 12–16 filas |
| Lateral oposta | mesma família, pode perder 1 anel no LOD baixo |
| Fundos | 1 ou 2 anéis, cantos preenchidos |
| Inclinação | 28–34° no anel inferior |
| Assento | marinho `#0E2240`, variação ±6% de valor; sem vermelho aleatório |
| Circulação | marfim sujo / ardósia, não branco puro |
| Cobertura | cantilever sobre as duas laterais; profundidade 18–24 m; face inferior carvão; filete cobre na borda |
| Fundos | podem ficar descobertos |
| Refletores | integrados na cobertura, 4 clusters por lateral, ou 4 mastros de canto se a cobertura não fechar |
| Bancos | dois dugouts na lateral da câmera, fora do runoff |
| Túnel | no eixo, lado da câmera ou fundo, leitura simples |
| Placas | LED contínuo, altura 0,90–1,00 m; arte original Meridiano / VÉRTICE / FutPro; sem marca real |

### 3.3 Materiais do estádio

| Superfície | Albedo | Metallic | Smoothness | Normal |
|---|---|---|---|---|
| Concreto | `#C9C2B4` a `#8E8A82` | 0 | 0,18–0,28 | leve, 1024 |
| Assento | `#0E2240` | 0 | 0,22 | quase liso |
| Aço / cobertura | `#2A2E33` | 0,55–0,70 | 0,35–0,45 | mínima |
| Filete cobre | `#C9842A` | 0,70 | 0,40 | mínima |
| Vidro camarote | `#5C6B78` com alpha | 0,05 | 0,75 | nenhuma |
| LED | unlit ou emission baixa | 0 | 0,4 | nenhuma |
| Rede do gol | marfim 70% alpha clip | 0 | 0,15 | fio no alpha |

### 3.4 Multidão

Mobile não renderiza 30 mil meshes.

| LOD | Método | Custo |
|---|---|---|
| Perto, anel inferior da câmera | cards ou impostors 2 planos, 8–12 silhuetas | baixo |
| Longe | atlas de arquibancada pintado, variação marinho/marfim/ardósia | muito baixo |
| Proibido | cubo vermelho por “torcedor”, capsule crowd, foto de torcida real |

A multidão nunca compete com o kit. Saturação baixa. Sem rosto reconhecível.

### 3.5 LODs do estádio

| LOD | Distância típica | Conteúdo |
|---|---|---|
| LOD0 | câmera de replay / apresentação | cobertura com espessura, dugout, bancos, LED, rede com volume |
| LOD1 | partida | bowl + cobertura + placas + impostors |
| LOD2 | tática alta | bowl simplificado, multidão no atlas, sem dugout fino |

Orçamento de triângulos do estádio em partida, LOD1, câmera de transmissão: **80 000 a 140 000** no frustum, estádio inteiro **≤ 220 000**. Draw calls do cenário: **≤ 35**.

### 3.6 Blender — estádio

- Unidade métrica, origem no centro do campo.
- Coleções: `COL_Pitch`, `COL_Goals`, `COL_Stands`, `COL_Roof`, `COL_Lights`, `COL_Ads`, `COL_Crowd`, `COL_Collision`.
- Pivot de cada setor no chão do setor, não no centro do mundo, exceto `COL_Pitch`.
- Aplicar scale antes do export. Sem scale negativo.
- FBX: `-Z Forward`, `Y Up`, apply transform.
- Nome: `SM_Meridiano_Stands_LOD1`.
- Sem luz bakeada na albedo. Luz fica no Unity.

### 3.7 Unity URP — estádio

- Prefab único `MeridianoFC_Stadium` com origem no centro, campo em Y=0.
- Static batching ou SRP Batcher; materiais compartilhados.
- Lightmap só se o custo mobile fechar; senão probes + directional + sombras.
- Collider de gameplay só no gramado e nas traves, não na arquibancada.
- O prefab **não** pode nascer com peça fora do bowl. Qualquer offset de importação é bug de origem/eixo, não de “arte”.

---

## 4. Gramado: geometria e materiais

Prancha de material: `ArtDirection/FutPro_Match/boards/03_pitch_materials.jpg`  
Essa prancha vale para fibra, tinta e desgaste. **Não vale para escala da bola** — no close gerado a bola ficou grande demais em relação à chuteira. A escala oficial está na seção 5 e na prancha `04_scale_player_ball_goal.jpg`.

### 4.1 Geometria

O gramado é **um plano** (ou malha com subdivisão baixa), não 18 cubos.

| Item | Valor |
|---|---|
| Superfície de jogo | 105,00 × 68,00 m |
| Extensão visual com runoff | 114,00 × 75,00 m |
| Espessura visual | 0,00 m no plano de jogo; saia lateral até −0,08 m se precisar |
| Subdivisão | 1 quad basta para o plano; detalhe vem de textura |
| Colisor | plano ou box fino, Y=0 |
| Caimento | nenhum. Campo plano |

Linhas: geometria fina **ou** máscara no shader. Preferência mobile: linhas pintadas no albedo/máscara, largura 0,12 m, ligeiramente gastas. Se forem mesh, Y = 0,005 a 0,008, sem z-fight.

### 4.2 Marcas oficiais (Lei do Jogo)

Origem no centro. Unidades em metros.

| Marca | Medida |
|---|---|
| Linha | 0,12 m de largura, marfim `#F3EEE4` a 92–96% |
| Círculo central | raio 9,15 m |
| Marca central | diâmetro 0,22 m |
| Grande área | 16,50 m da linha de fundo; 40,32 m de largura |
| Pequena área | 5,50 m da linha de fundo; 18,32 m de largura |
| Marca penal | 11,00 m da linha de fundo, diâmetro 0,22 m |
| Arco penal | raio 9,15 m a partir da marca penal, fora da grande área |
| Arco de escanteio | raio 1,00 m |
| Trave | 7,32 m entre faces internas; altura 2,44 m até a face inferior do travessão |
| Poste / travessão | seção 0,12 m, branco `#F4F6F5` |
| Rede | profundidade 2,00 m no topo, 2,40 m na base |

Estado atual a corrigir na produção visual: comprimento 100 m, várias marcas em cubos, círculo em LineRenderer, rede em palitos.

### 4.3 Corte e faixas

| Item | Valor |
|---|---|
| Direção do corte | faixas paralelas à linha de fundo, ou seja, perpendiculares ao comprimento |
| Largura da faixa | **5,25 m** (105 / 20) |
| Contraste claro/escuro | **8–12%** de valor, nunca o salto néon atual |
| Variação interna | ruído de lâmina 2–4%, sem mancha de camuflagem |

### 4.4 Albedo do gramado

| Papel | Hex alvo | Nota |
|---|---|---|
| Faixa clara | `#4F7A3C` | verde natural, saturado com controle |
| Faixa escura | `#3E6430` | mesma família, mais fechada |
| Desgaste centro / pênalti | `#6A7040` misturado a 15–25% | terra e fibra baixa |
| Runoff | `#456B36` | um pouco mais irregular |
| Linha | `#F3EEE4` | marfim, não branco estourado |

Proibido: `#00FF66`, faixa 40% mais escura, checker, textura de carpete, tiling visível a 8 m.

### 4.5 Shader URP do gramado

Shader alvo: **URP Lit** ou Shader Graph simples compatível com URP mobile.

| Canal | Spec |
|---|---|
| Base Map | 2048 na partida alta; 1024 no perfil baixo. Tiling da fibra: 8–12 repetições por 10 m |
| Máscara de faixa | pode ser UV do plano 0–1 no campo inteiro, para as 20 faixas não dependerem de tiling |
| Normal | fibra sutil, força 0,25–0,40 |
| Smoothness | 0,12–0,22. Grama molhada fora deste spec |
| Metallic | 0 |
| Occlusion | leve nas linhas e no desgaste |
| Recebe sombra | sim |
| Cast sombra | não |

Dois materiais no máximo: `MAT_Pitch` e `MAT_Runoff`. Linhas no mesmo material do pitch, via máscara.

Compressão Android: ASTC 6x6 no albedo do campo; ASTC 4x4 só se a linha serrilhar. Mip maps ligados. Aniso 2–4.

### 4.6 Blender — gramado

- Plano 105 × 68, UV 0–1 cobrindo o campo inteiro para marcas e faixas.
- Runoff em mesh separado.
- Sem displacement real. Sem geometry nodes de lâmina no mobile.
- Export do pitch junto com um empty `PITCH_CENTER`.

### 4.7 Aceite do gramado

A 12 m de câmera, a faixa se lê como corte de manutenção. A 30 m, o campo lê como gramado contínuo. Close de 2 m mostra fibra, não texel quadrado.

---

## 5. Proporção dos jogadores em relação ao campo

Prancha oficial de escala: `ArtDirection/FutPro_Match/boards/04_scale_player_ball_goal.jpg`

### 5.1 Tabela de escala

| Elemento | Medida | Relação |
|---|---|---|
| Jogador médio | 1,80 m | 1,00 |
| Faixa de elenco | 1,68–1,96 m | — |
| Bola tamanho 5 | Ø 0,22 m | 0,122 da altura do jogador |
| Trave | 2,44 m | 1,356 jogador |
| Largura do gol | 7,32 m | 4,07 jogadores |
| Largura do campo | 68 m | 37,8 jogadores |
| Comprimento | 105 m | 58,3 jogadores |
| Círculo central | Ø 18,30 m | 10,2 jogadores |
| Faixa de corte | 5,25 m | 2,9 jogadores |

Um jogador em pé ao lado da bola: a bola chega pouco acima do tornozelo / sola alta, nunca no joelho.  
Um jogador no gol: a trave passa cerca de 0,64 m acima da cabeça média.

### 5.2 Escala no Unity

| Objeto | Scale |
|---|---|
| Root do jogador | `(1,1,1)` |
| Diferença de altura | mesh ou scale uniforme 0,93–1,09 |
| Bola visual | diâmetro 0,22; se a mesh tiver Ø 1, scale `0.22` |
| Bola física | raio `0.11` |
| Trave | medidas da seção 4.2, scale 1 |

Proibido compensar câmera alta diminuindo o campo ou aumentando o jogador. A correção é câmera + malha real + bola real.

### 5.3 Leitura em tela

No enquadramento padrão, 1920×1080 de referência, jogador controlado a ~16–22 m da câmera:

| Medida de tela | Alvo |
|---|---|
| Altura do jogador controlado | **9–13%** da altura da viewport |
| Altura da bola | **1,1–1,7%** da altura da viewport |
| Número da camisa | legível no controlado; no fundo, a cor do kit ainda separa os times |

Se o jogador cair abaixo de 7% da altura da tela, a câmera está longe ou alta demais. Esse é o defeito da captura atual.

---

## 6. Modelos e uniformes

Pacote de produção: `ArtDirection/FutPro_Players/production/`.  
Pranchas de atleta: `ArtDirection/FutPro_Players/production/boards/`.  
Esta seção fixa o que a **partida** exige.

### 6.1 Atleta

| Item | Padrão |
|---|---|
| Altura base | 1,80 m |
| Cabeças | 7,5–7,8 |
| Bind | A-pose, origem nos pés |
| Silhueta | adulto atleta; sem cabeça grande, sem mão em bloco |
| LOD partida | LOD1, 7 000–10 000 tris |
| LOD close | LOD0, 16 000–22 000 tris |
| LOD fundo | LOD2, 2 500–4 000 tris |
| Rig | Humanoid Unity |
| Sombra | cast e receive ligados |

A captura atual falha porque o corpo não tem anatomia, kit, número nem chuteira legíveis no enquadramento.

### 6.2 Uniforme Meridiano — VÉRTICE

| Kit | Camisa | Short | Meião |
|---|---|---|---|
| Principal | marinho `#0E2240`, filete cobre vertical | marinho ou marfim, conforme prancha de produção | marinho |
| Visitante | marfim `#F3EEE4` | marinho | marfim |
| Alternativo | carvão, faixa cobre | carvão | carvão |
| Goleiro 1 | musgo | musgo | musgo |

Cortes: manga curta, gola V. Escudo original no peito esquerdo de quem veste. Marca VÉRTICE pequena no peito direito. Número contrastante nas costas, altura 22–26 cm.

Tecido: roughness alto, normal de trama leve, sem plástico. Gola e barra com espessura.

Na partida, os dois times precisam separar por valor: marinho contra marfim. Sem tint genérico azul/vermelho de primitive.

### 6.3 O que o modelo precisa mostrar a 18 m

- silhueta de ombro, short e meião;
- cor do kit;
- número do controlado;
- chuteira distinta da meia;
- sombra no gramado.

Rosto detalhado é para close e replay, não para a câmera tática.

---

## 7. Bola profissional

Prancha de produção: `ArtDirection/FutPro_Players/production/boards/09_ball_views.jpg`

| Item | Valor |
|---|---|
| Tipo | campo, tamanho 5 |
| Diâmetro visual | **0,22 m** |
| Raio físico | **0,11 m** |
| Circunferência | 0,68–0,70 m |
| Massa de referência | 0,41–0,45 kg |
| Centro no chão | Y = 0,11 m |
| Painéis | layout original marfim / marinho, costura cobre |
| Marca | monograma FP |
| Material | sintético, microgranulado, smoothness 0,38–0,48, clear coat baixo |
| Tris | 800–1 500 |
| Textura | 1024 partida |

A bola gira. O highlight acompanha a luz. Sem disco branco. Sem pentágono clássico preto e branco. Sem escala 0,72.

Anel de posse, se existir, fica no gramado com diâmetro ~0,70–0,90 m, fino, sem cobrir a bola.

---

## 8. Iluminação e sombras

Prancha: `ArtDirection/FutPro_Match/boards/05_lighting_day_night.jpg`  
A prancha vale para direção de luz, temperatura e sombra. O enquadramento dela é close de conceito, não a câmera de partida.

### 8.1 Dois climas oficiais

**Dia — padrão de apresentação e primeira partida**

| Item | Valor URP |
|---|---|
| Key | Directional, Euler `(42, -35, 0)` a `(50, -28, 0)` |
| Cor da key | `#FFF3DC` |
| Intensidade | 1,15–1,35 |
| Fill | ambient sky, `#8EA4B8` no horizonte, intensidade baixa |
| Bounce do gramado | probe ou ambient `#3E6430` bem fraco |
| Sombras | Soft, strength 0,72–0,82 |
| Céu | gradient ou skybox; horizonte ardósia clara, zênite azul acinzentado |

**Noite — partida sob refletor**

| Item | Valor URP |
|---|---|
| Key | Directional frio `#E4EEF8`, intensidade 1,05–1,25, Euler alto `(62, -20, 0)` |
| Refletores | 4 a 8 Spot Lights baked/fake; no mobile, preferir cookies + emission na luminária, **sem** 8 sombras realtime |
| Temperatura | key fria, bounce do gramado ainda verde |
| Sombras | uma directional com sombra; spots sem sombra ou só 1–2 |
| Céu | marinho `#0E2240` a carvão, sem preto puro |
| Kits | marinho ainda separado do fundo; usar rim leve |

### 8.2 Sombras

| Item | Valor |
|---|---|
| Shadow distance | 42–55 m |
| Cascades | 2 no mobile |
| Resolução | 1024 padrão; 2048 só em aparelho alto |
| Contact shadow | obrigatória sob pé e bola; blob 0,35–0,55 m se o cascade não chegar |
| Jogador | cast + receive |
| Gramado | receive, não cast |
| Arquibancada | receive; cast só LOD próximo se o custo fechar |
| Acne / peter-panning | bias ajustado para pé colado no chão |

A captura atual não ancora o jogador no gramado. Sem sombra de contato, o atleta flutua.

### 8.3 Volume e pós

| Recurso | Partida mobile |
|---|---|
| Fog | linear ou exponential baixo, start 70 m, cor ardósia; ajuda o fundo |
| Bloom | só noite, threshold alto, intensity ≤ 0,25 |
| Color grading | contraste moderado, saturação do gramado controlada |
| Vignette | 0,08–0,15 |
| Motion blur | off |
| SSAO | off no perfil baixo; on leve no alto |

Evitar look lavado da captura: ambient 0,55–0,62 cinza + specular off + céu sólido.

### 8.4 Unity lighting setup

- URP Asset: HDR on, MSAA 2x no médio, shadows on.
- Main Light Shadows on.
- Additional Lights: per-pixel limitado a 2 no mobile.
- Reflection probe no centro do campo, 128 ou 256, atualização on-demand.
- Light probes em grade 6 × 4 sobre o gramado, altura 1,2 m, para o jogador não ficar chapado.

---

## 9. Câmera de transmissão

Prancha: `ArtDirection/FutPro_Match/boards/06_camera_sideline.jpg`  
Alvo de partida com estádio: `boards/01_broadcast_target.jpg`

A câmera oficial é **lateral de transmissão**, no lado `Z-`, olhando o campo. Não é terceira pessoa atrás do jogador. Não é top-down. Não é a câmera alta da captura atual.

### 9.1 Rig padrão — CAM_BROADCAST

| Parâmetro | Valor |
|---|---|
| FOV vertical | **40°** (faixa 38–42) |
| Altura | **13,5–15,5 m** |
| Recuo além da linha `Z-` | **16–20 m** além de `Z = -34`, ou seja Z câmera ≈ **−50 a −54** quando o foco está no centro |
| Distância ao foco | 22–28 m |
| Pitch da câmera | **24–30°** para baixo |
| Near / Far | 0,20 / 260 |
| Follow | SmoothDamp posição 0,35–0,50 s; look 0,28–0,40 s |
| Foco | 55% bola prevista, 45% jogador controlado |
| Look-ahead | 0–4,5 m na direção da bola |
| Clamp do foco | X ±46, Z ±28 |

Offset atual `(-10, 20, 26)` deixa a câmera alta e o jogador pequeno. O novo rig baixa a altura de 20 m para ~14,5 m e reduz o FOV de 42 para 40, aproximando a leitura.

### 9.2 Modos

| Modo | Uso | Altura | FOV | Nota |
|---|---|---|---|---|
| CAM_BROADCAST | padrão | 14,5 m | 40° | leitura de passe e espaço |
| CAM_WIDE | bola longa / tática | 18,5 m | 42° | mostra mais largura, jogador ainda ≥ 7% da tela |
| CAM_CLOSE | drible / área | 11,5 m | 38° | número e pé; não usar o tempo todo |

O botão CAM cicla esses três. Input permanece no plano da câmera.

### 9.3 Enquadramento

- Linha do horizonte: terço superior, com arquibancada e um filete de céu ou cobertura.
- Gramado ocupa 62–74% da altura da tela.
- Jogador controlado no terço inferior-médio, nunca colado na borda.
- Antecipar 8–12% da tela na direção do ataque.
- Sem roll. Sem FOV acima de 46.

### 9.4 O que a câmera não faz

- Não sobe para 20–22 m no modo padrão.
- Não cola no ombro do jogador.
- Não gira 360° durante o jogo aberto.
- Não usa clear color como céu.

---

## 10. Distância de visualização e composição

### 10.1 Distâncias de leitura

| Distância câmera–jogador | O que precisa ler |
|---|---|
| 8–12 m | rosto simples, chuteira, costura, número |
| 14–22 m | kit, número, pose, bola, sombra — **zona da CAM_BROADCAST** |
| 24–36 m | silhueta, cor do time, direção da corrida |
| 40 m+ | só massa de time e bola; LOD2 |

### 10.2 Composição da tela landscape

Referência 16:9.

```
+--------------------------------------------------+
| placar fino                         CAM   pausa  |  8% topo
|                                                  |
|              ARQUIBANCADA / CÉU                  |
|                                                  |
|                 GRAMADO ÚTIL                     |
|            (miolo livre de HUD)                  |
|                                                  |
| [stick]     radar pequeno          [ações]       |  22% base
+--------------------------------------------------+
```

| Zona | Regra |
|---|---|
| Miolo 50% × 50% | sem botão, sem card, sem radar |
| Nome do controlado | acima da cabeça, 1 linha, sem cobrir o número |
| Radar | canto inferior, ≤ 14% da largura |
| Stick e botões | cantos; opacidade que deixe o gramado aparecer |
| Placar | faixa fina, ≤ 7% da altura |

A captura atual falha aqui: DEF/EQU/ATA, cards de nome, PIQUE/TROCAR, radar e quatro botões comem o campo. A direção visual da partida exige HUD de transmissão, não HUD de menu em cima do gramado.

### 10.3 Safe area mobile

- Margem 48 px em 1280×720 de referência, ou safe area do aparelho.
- Stick e chute não podem cobrir a bola no drible padrão.
- Notch e gesture bar fora da área de ação.

---

## 11. Pipeline Blender

Checklist comum a estádio, pitch, gol, jogador e bola:

1. Scene units: Metric, Unit Scale 1.0, Length meters.
2. Origem do jogador e da bola conforme seus pacotes; origem do estádio no centro do campo.
3. Apply Rotation & Scale.
4. Normals consistentes; gramado com normal +Y.
5. Texel density: jogador 10,24 px/cm no LOD0; gramado conforme seção 4; estádio 2–4 px/cm no LOD1.
6. Materiais nomeados `MAT_*`. Sem material duplicado por cor se a máscara resolve.
7. FBX 7.4 binary, apply transform, Y up.
8. Sem câmera e sem luz no FBX de asset, salvo arquivo de lookdev.

Lookdev mínimo no Blender, antes do Unity:

- HDRI de dia neutro + sun;
- câmera 40°, 14,5 m de altura;
- jogador 1,80 m, bola 0,22 m, gol 7,32 × 2,44 m no mesmo frame.

Se essa foto de lookdev não bater com a seção 5, o asset não entra.

---

## 12. Pipeline Unity URP

### 12.1 Import

| Asset | Scale | Rig | Read/Write |
|---|---|---|---|
| Jogador | 1 | Humanoid | off |
| Bola | 1, mesh já em 0,22 m ou scale 0,22 se Ø 1 | none | off |
| Pitch | 1 | none | off |
| Estádio | 1 | none | off |

### 12.2 Qualidade mobile

| Perfil | Resolução | Sombras | Pitch | Crowd |
|---|---|---|---|---|
| Baixo | 720p | 1024, 1 cascade | 1024 | atlas |
| Médio | 1080p | 1024, 2 cascades | 2048 | atlas + cards no anel baixo |
| Alto | 1080p+ | 2048, 2 cascades | 2048 | cards |

Alvo: 30 fps estáveis no perfil baixo; 60 fps no médio se o aparelho permitir. 22 jogadores LOD1 + bola + estádio LOD1.

### 12.3 Ordem de substituição do fallback

Quando a produção 3D começar, a ordem visual é:

1. escala da bola e do jogador;
2. câmera;
3. gramado e linhas;
4. iluminação e sombra de contato;
5. estádio contínuo;
6. kits e HUD.

Sem os itens 1–4, estádio novo ainda parece maquete.

---

## 13. Critérios de aceite visual

A partida está no padrão FutPro quando uma captura landscape, sem edição, cumpre tudo abaixo.

1. Campo 105 × 68 com marcas da seção 4, linhas marfim, faixas sutis.
2. Gramado com fibra e resposta de luz; faixas com contraste ≤ 12%.
3. Estádio Meridiano contínuo, paleta oficial, sem peça deslocada.
4. Jogador médio 1,80 m; controlado com 9–13% da altura da tela na CAM_BROADCAST.
5. Bola Ø 0,22 m, raio físico 0,11 m, painéis originais.
6. Kits Meridiano / visitante legíveis; número do controlado legível.
7. Sombra de contato sob pés e bola.
8. Céu com profundidade; key com direção.
9. Câmera lateral 13,5–15,5 m, FOV ~40°.
10. Miolo do gramado livre de HUD.
11. Nenhum elemento protegido de outro jogo, clube ou marca.
12. Assets 3D só são declarados prontos depois de mesh, UV, material, LOD e import no Unity. Conceito não conta como entrega 3D.

---

## 14. Índice de pranchas

### 14.1 Estado atual

| Arquivo | Conteúdo |
|---|---|
| `ArtDirection/FutPro_Match/current/01_apk_match.png` | captura de partida |
| `ArtDirection/FutPro_Match/current/02_apk_move.png` | captura com bola e deslocamento |
| `ArtDirection/FutPro_Match/current/03_stadium_sandbox_wide.png` | sandbox: gramado chapado e fragmentos |
| `ArtDirection/FutPro_Match/current/04_stadium_sandbox_field.png` | sandbox: runoff e arquibancada solta |

### 14.2 Conceitos deste master spec

| Arquivo | Uso | Limite |
|---|---|---|
| `boards/01_broadcast_target.jpg` | alvo de partida, estádio, kits, gramado | HUD e textos da imagem não são oficiais; conferir escala da bola pela seção 5 |
| `boards/02_stadium_architecture.jpg` | bowl, cobertura, paleta | conceito; medidas oficiais são as da seção 3 |
| `boards/03_pitch_materials.jpg` | fibra, linha, bola original | **não** usar para escala bola/chuteira |
| `boards/04_scale_player_ball_goal.jpg` | escala 1,80 / 0,22 / 2,44 / 7,32 | referência de proporção |
| `boards/05_lighting_day_night.jpg` | luz dia/noite, kits | close de conceito, não câmera de jogo |
| `boards/06_camera_sideline.jpg` | câmera lateral, leitura de kit | conferir bola pela seção 5 |

### 14.3 Pacote já existente de atletas

`ArtDirection/FutPro_Players/` e `ArtDirection/FutPro_Players/production/` continuam válidos para malha, kit, chuteira e bola. Este master spec manda na partida: estádio, gramado, escala conjunta, luz e câmera.

---

## 15. Fora de escopo desta entrega

- Modelagem 3D final.
- Texturas PBR pintadas.
- Alteração do projeto Unity, da animação ou do sandbox de estádio.
- HUD final de produção.
- Cópia de qualquer asset de eFootball ou EA SPORTS FC.

A próxima etapa de produção deve executar este spec em Blender e Unity URP, começando por escala, câmera, gramado e luz.
