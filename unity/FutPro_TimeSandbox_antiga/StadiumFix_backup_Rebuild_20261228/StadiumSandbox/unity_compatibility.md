# Compatibilidade com Unity — Estádio FutPro Mobile

## Informações do Projeto Destino

| Item | Valor |
|------|-------|
| Projeto | `C:\Users\rhuan\Desktop\futebol pro mobile\FutPro_AnimationSandbox` |
| Versão Unity | 6000.7.1f1 |
| Render Pipeline | Universal Render Pipeline (URP) |
| Qualidade alvo | Mobile |
| Plataforma | Android |

## Configurações de Importação FBX Recomendadas

Cada arquivo FBX deve ser importado com as seguintes configurações:

| Configuração | Valor |
|--------------|-------|
| File Scale | 1.0 |
| Apply Transform | Ligado |
| Use Custom Properties | Ligado |
| Import BlendShapes | Desligado |
| Import Lights | Desligado (luzes são configuradas no Unity) |
| Import Cameras | Desligado (câmeras são configuradas no Unity) |
| Normals | Calcular |
| Tangents | Calcular |
| Smoothing | Ângulo 60° |
| Materials | Importar (criar materiais baseados no modelo) |

## Organização Sugerida no Projeto Unity

```
Assets/ExternalAnimationTests/Stadium/
├── Models/
│   ├── stadium_field.fbx
│   ├── stadium_stands.fbx
│   ├── stadium_roof.fbx
│   ├── stadium_lights.fbx
│   ├── stadium_goals.fbx
│   └── stadium_ads.fbx
├── Materials/
│   ├── Mat_Grass.mat
│   ├── Mat_WhiteLine.mat
│   ├── Mat_Concrete.mat
│   ├── Mat_Steel.mat
│   ├── Mat_SeatRed.mat
│   ├── Mat_SeatBlue.mat
│   └── Mat_LightYellow.mat
├── Textures/
│   ├── grass_albedo.png
│   ├── grass_normal.png
│   ├── grass_roughness.png
│   ├── concrete_albedo.png
│   ├── concrete_normal.png
│   ├── concrete_roughness.png
│   ├── steel_albedo.png
│   └── steel_roughness.png
└── Prefabs/
    └── Stadium.prefab (montagem dos modelos)
```

## Configuração de Materiais no Unity (URP)

Cada material deve usar o shader **Universal Render Pipeline/Lit** com:

| Material | Albedo Map | Normal Map | Roughness Map | Metallic |
|----------|-----------|------------|---------------|----------|
| Mat_Grass | grass_albedo | grass_normal | grass_roughness | 0 |
| Mat_Concrete | concrete_albedo | concrete_normal | concrete_roughness | 0 |
| Mat_Steel | steel_albedo | (sem normal) | steel_roughness | 0.9 |
| Mat_WhiteLine | (cor sólida) | - | - | 0 |
| Mat_SeatRed | (cor sólida) | - | - | 0 |
| Mat_SeatBlue | (cor sólida) | - | - | 0 |
| Mat_LightYellow | (cor sólida + emissão) | - | - | 0 |

## Escala e Orientação

- Unidades: metros (sistema métrico)
- Campo: 105m (comprimento) × 68m (largura)
- Eixo Y para cima (Unity) — convertido automaticamente na importação FBX do Blender (Z para cima)
- Origem: centro do campo (0, 0, 0)

## Orçamento de Desempenho (Mobile)

| Métrica | Valor | Observação |
|---------|-------|------------|
| Total de triângulos | ~19.000 | Dentro do orçamento mobile |
| Total de materiais | 7 | Desenhos razoáveis para URP |
| Texturas | 8 × 1024² | Comprimir com ASTC no Android |
| Desenhos (draw calls) | ~7 | Um por material |
| Sombras | Realtime | URP com 2 cascatas |

## Compactação de Texturas para Android

Recomendado:
- Formato: ASTC 4x4 ou 6x6
- Com mipmaps: Sim
- Normal maps: formato normal (RGTC ou equivalent)
- Tamanho máximo: 1024² (gramado pode ser 512² para economizar VRAM)

## Limitações Conhecidas

1. Texturas são cores sólidas processuais (não fotografias reais)
2. Redes de gol são planos simplificados, não malha real
3. Assentos são caixinhas geométricas, não modelos individuais
4. Não inclui LOD automático (adicionar no Unity se necessário)
5. Não inclui colisores (adicionar BoxCollider/MeshCollider no Unity)

## Integração com o Projeto Principal

- NÃO modificar arquivos do projeto principal sem autorização
- NÃO modificar FutPro.Match.cs, FutPro.Actor.cs, Animator Controllers
- NÃO modificar câmeras ou prefabs de produção
- O estádio deve ser montado como Prefab separado antes da integração
