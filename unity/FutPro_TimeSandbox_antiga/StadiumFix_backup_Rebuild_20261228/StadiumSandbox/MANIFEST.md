# Manifesto de Origem e Licença — Estádio FutPro Mobile

## Visão Geral

Este pacote contém assets visuais 3D originais criados exclusivamente para o projeto **FUTPRO MOBILE**, fase VISUAL 01 — Estádio e Gramado.

## Estrutura do Pacote

```
FutPro_StadiumSandbox/
├── blender/stadium_set.blend          # Projeto Blender (fonte)
├── scripts/build_stadium.py           # Script de construção (reconstruível)
├── fbx/                               # Modelos exportados para Unity
│   ├── stadium_field.fbx
│   ├── stadium_stands.fbx
│   ├── stadium_roof.fbx
│   ├── stadium_lights.fbx
│   ├── stadium_goals.fbx
│   └── stadium_ads.fbx
├── textures/                          # Texturas PBR (1024², PNG)
│   ├── grass_albedo.png
│   ├── grass_normal.png
│   ├── grass_roughness.png
│   ├── concrete_albedo.png
│   ├── concrete_normal.png
│   ├── concrete_roughness.png
│   ├── steel_albedo.png
│   └── steel_roughness.png
├── shots/                             # Renders de apresentação
│   ├── shot_wide.png
│   ├── shot_side.png
│   └── shot_field.png
├── report.md                          # Relatório técnico
├── polygon_budget.md                  # Orçamento de polígonos
├── unity_compatibility.md             # Compatibilidade Unity
└── MANIFEST.md                        # Este documento
```

## Origem dos Recursos

| Recurso | Tipo | Origem | Licença | Observações |
|---------|------|--------|---------|-------------|
| stadium_set.blend | Projeto Blender | Criado neste projeto | Original (FutPro) | Fonte editável |
| build_stadium.py | Script Python | Criado neste projeto | Original (FutPro) | Reconstruível |
| *.fbx | Modelos 3D | Gerado a partir do .blend | Original (FutPro) | Pronto para Unity |
| *.png (texturas) | Imagens PBR | Geradas processualmente (numpy) | Original (FutPro) | Sem ativos externos |
| *.png (shots) | Renders | Gerados no Blender Cycles | Original (FutPro) | Apresentação |

## Declaração de Licença

Todos os arquivos neste pacote são **trabalhos originais** criados especificamente para o FUTPRO MOBILE. Não foram utilizados:

- Modelos de terceiros (eFootball, EA SPORTS FC, ou qualquer outro jogo)
- Texturas fotográficas ou escaneadas
- Assets de mercado (Unity Asset Store, Sketchfab, TurboSquid, etc.)
- Modelos gerados por IA (Meshy, etc.)
- Recursos com licença desconhecida ou restrita

O uso desses assets é restrito ao projeto FUTPRO MOBILE. Redistribuição ou uso em outros projetos requer autorização escrita.

## Ferramentas Utilizadas

| Ferramenta | Versão | Uso |
|------------|--------|-----|
| Blender | 5.3.1 | Modelagem, texturas, render, exportação FBX |
| NumPy | (via Blender) | Geração de texturas processuais |
| Unity | 6000.7.1f1 | Alvo de importação (URP, Mobile) |

## Contato

Projeto: FUTPRO MOBILE  
Fase: VISUAL 01 — Estádio e Gramado  
Não modificar arquivos do projeto principal Unity sem autorização.
