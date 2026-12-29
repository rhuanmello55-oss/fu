# Materiais e texturas — FutPro Mobile

**Status:** especificação. Nenhuma textura PBR foi pintada ou importada nesta etapa.  
**Shader:** URP Lit. Sem Standard shader novo.

## 1. Conjuntos compartilhados

| Atlas | Conteúdo | Tamanho partida | Tamanho menu |
|---|---|---|---|
| `T_Skin_Atlas` | pele, variação de tom por máscara | 1024 | 2048 |
| `T_Kit_Atlas` | camisa, short, meião, máscaras de cor | 1024 | 2048 |
| `T_Head_Atlas` | rostos modulares | 1024 | 2048 |
| `T_Boot_Atlas` | chuteira e luva | 512 | 1024 |
| `T_Ball_Atlas` | bola | 1024 | 2048 |
| `T_Number_Atlas` | números e nomes | 1024 | 1024 |

Não criar 22 materiais únicos de jogador. A escalação troca máscara, atlas de cabeça e texto.

## 2. Mapas PBR

Cada material de jogo usa, no mínimo:

- Base Map, sRGB
- Normal Map
- Mask Map ou Metallic + Smoothness, linear

Pele: metallic 0, smoothness baixo a médio, subsurface fraco se o shader mobile aguentar.  
Tecido: metallic 0, smoothness baixo, normal de trama leve.  
Chuteira: cabedal mais liso que o tecido; solado mais rugoso; trava com metallic baixo e smoothness médio.  
Bola: microgranulado, smoothness médio, clear coat baixo.

## 3. Máscaras de kit

O atlas de kit reserva canais para recolorir:

- R: cor dominante
- G: cor de apoio
- B: acento cobre ou metal do clube
- A: tecido / costura

Assim o mesmo UV gera principal, visitante, alternativo e kits futuros.

Números e nomes entram depois, em material ou decal separado, com contraste contra a camisa.

## 4. Compressão Android

- ASTC 6x6 para pele, kit, cabeça e bola de partida.
- ASTC 4x4 só em retrato de menu, se o custo de memória couber.
- Mip maps ligados.
- Read/Write desligado.
- sRGB correto no albedo; normal e mask em linear.

## 5. Cabelo

Cards ou helmet curto com alpha clip. Strand hair fica fora do orçamento de partida.

## 6. Origem

As pranchas de material desta pasta são imagens conceituais geradas para o FutPro. Não são mapas PBR. Nenhum texture pack externo foi incorporado.
