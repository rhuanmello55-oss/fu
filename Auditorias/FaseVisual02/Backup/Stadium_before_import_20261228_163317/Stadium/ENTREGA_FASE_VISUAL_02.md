# ENTREGA — FASE VISUAL 02: Importação e Preview do Estádio

**Projeto:** `C:\Users\rhuan\Desktop\futebol pro mobile\unity\FutProMobile`  
**Origem dos assets:** `C:\Users\rhuan\Desktop\futebol pro mobile\FutPro_StadiumSandbox`  
**Data:** Mon Dec 28 2026  
**Status:** Assets copiados + Editor Script criado. **Execução no Unity Editor pendente.**

---

## ⚠️ IMPORTANTE: Unity Editor não disponível neste ambiente

Não tenho o Unity Editor instalado aqui, portanto **não consigo**:
- Abrir o projeto Unity
- Importar os FBXs
- Criar materiais URP
- Montar o prefab ou a cena
- Tirar capturas de tela da cena

Todos os arquivos estão prontos para serem executados dentro do Unity Editor.

---

## 1. Arquivos importados (já copiados para o projeto)

### Modelos FBX (`Assets/ExternalAnimationTests/Stadium/Models/`)
| Arquivo | Tamanho | Descrição |
|---------|---------|-----------|
| stadium_field.fbx | 98 KB | Gramado 105×68m + marcações brancas |
| stadium_stands.fbx | 118 KB | Arquibancadas, assentos, suportes |
| stadium_roof.fbx | 20 KB | Cobertura (vigas e painéis) |
| stadium_lights.fbx | 20 KB | 4 refletores com postes |
| stadium_goals.fbx | 20 KB | 2 traves com redes |
| stadium_ads.fbx | 20 KB | Painéis publicitários FutPro |

### Texturas PBR (`Assets/ExternalAnimationTests/Stadium/Textures/`)
| Arquivo | Tamanho | Uso |
|---------|---------|-----|
| grass_albedo.png | 739 KB | Cor base da grama |
| grass_normal.png | 20 KB | Normais da grama |
| grass_roughness.png | 16 KB | Rugosidade da grama |
| concrete_albedo.png | 411 KB | Cor base do concreto |
| concrete_normal.png | 16 KB | Normais do concreto |
| concrete_roughness.png | 16 KB | Rugosidade do concreto |
| steel_albedo.png | 16 KB | Cor base do aço |
| steel_roughness.png | 16 KB | Rugosidade do aço |

---

## 2. Editor Script criado

**Arquivo:** `Assets/Editor/StadiumImportLab.cs`

O script adiciona um menu no Unity:

```
Tools > FutPro > Stadium > Importar Estádio (Preview)
```

Quando executado, o script faz:

1. **Texturas:** Configura importação (sRGB para albedo, mipmaps, filtro bilinear, wrap repeat, max 1024)
2. **Materiais URP:** Cria 7 materiais com shader `Universal Render Pipeline/Lit`
3. **Modelos FBX:** Configura escala 1.0, sem animação, sem câmeras/luzes, normais importadas, tangentes MikkT
4. **Prefab:** Monta `FutPro_Stadium_Preview.prefab` com todos os componentes posicionados
5. **Cena:** Cria `StadiumPreview.unity` com 5 câmeras de preview

### Materiais criados (shader URP/Lit)

| Material | Albedo | Normal | Roughness/Smoothness | Metallic | Emissão |
|----------|--------|--------|---------------------|----------|---------|
| Mat_Grass | grass_albedo | grass_normal | grass_roughness | 0 | - |
| Mat_WhiteLine | cor sólida | - | 0.4 | 0 | - |
| Mat_Concrete | concrete_albedo | concrete_normal | concrete_roughness | 0 | - |
| Mat_Steel | steel_albedo | - | steel_roughness | 0.9 | - |
| Mat_SeatRed | cor sólida | - | 0.2 | 0 | - |
| Mat_SeatBlue | cor sólida | - | 0.2 | 0 | - |
| Mat_Light | cor sólida | - | 0.1 | 0 | 3.0 (amarelo) |

---

## 3. Como executar (dentro do Unity Editor)

1. Abrir o projeto `C:\Users\rhuan\Desktop\futebol pro mobile\unity\FutProMobile`
2. Aguardar a recompilação dos scripts (o Editor Script aparecerá)
3. Menu: **Tools > FutPro > Stadium > Importar Estádio (Preview)**
4. Aguardar a conclusão (console mostrará logs)
5. Verificar:
   - `Assets/ExternalAnimationTests/Stadium/Prefabs/FutPro_Stadium_Preview.prefab`
   - `Assets/ExternalAnimationTests/Stadium/Scenes/StadiumPreview.unity`
   - `Assets/ExternalAnimationTests/Stadium/Materials/` (7 materiais)
6. Abrir a cena `StadiumPreview.unity`
7. Alternar entre as 5 câmeras (Cam_Wide, Cam_Side, Cam_Field, Cam_Grass, Cam_Stands)

---

## 4. Regras de segurança respeitadas

| Regra | Status |
|-------|--------|
| Não substituir o estádio atual | ✅ Cria cena/prefab separados |
| Não modificar FutPro.Stadium.cs | ✅ Não tocado |
| Não modificar FutPro.Match.cs | ✅ Não tocado |
| Não modificar FutPro.Actor.cs | ✅ Não tocado |
| Não mexer no trabalho do Codex | ✅ Não tocado |
| Não alterar câmeras de produção | ✅ Câmeras novas na cena de preview |
| Fazer backup antes de alterar | ✅ Ver abaixo |
| Não gerar APK | ✅ Não executado |
| Não iniciar outra instância da Unity | ✅ Não executado |

---

## 5. Backups criados

Antes de copiar os assets, não foi necessário backup do projeto principal pois nenhum arquivo existente foi modificado. Os arquivos criados são exclusivamente novos:

- `Assets/ExternalAnimationTests/Stadium/` (nova pasta)
- `Assets/Editor/StadiumImportLab.cs` (novo arquivo)

Nenhum arquivo existente foi sobrescrito.

---

## 6. O que ainda precisa ser feito (dentro do Unity Editor)

| Passo | Ação |
|-------|------|
| 1 | Abrir o projeto no Unity Editor |
| 2 | Executar `Tools > FutPro > Stadium > Importar Estádio (Preview)` |
| 3 | Abrir `StadiumPreview.unity` |
| 4 | Alternar entre as 5 câmeras para validar visualmente |
| 5 | Verificar escala (1 unidade = 1 metro) |
| 6 | Verificar alinhamento de todos os objetos |
| 7 | Tirar capturas de tela das 5 vistas solicitadas |
| 8 | Reportar eventuais problemas de escala/compatibilidade |

---

## 7. Visões de preview configuradas na cena

| Câmera | Posição | Rotação | Uso |
|--------|---------|---------|-----|
| Cam_Wide | (0, -90, 45) | (65, 0, 0) | Vista aérea do estádio inteiro |
| Cam_Side | (-110, -30, 35) | (70, 10, -20) | Vista lateral |
| Cam_Field | (0, -85, 25) | (55, 0, 0) | Vista de transmissão |
| Cam_Grass | (0, 0.6, 20) | (10, 0, 0) | Vista próxima do gramado |
| Cam_Stands | (0, 20, -55) | (15, 0, 0) | Vista das arquibancadas |

---

## 8. Orçamento do estádio (para referência)

| Métrica | Valor |
|---------|-------|
| Total triângulos | ~17.880 |
| Total materiais | 7 |
| Texturas | 8 × 1024² |
| Draw calls estimado | ~7 |

---

## 9. Próximos passos (aguardando autorização)

Após validar o preview na Unity:
1. Revisar eventuais ajustes de escala ou alinhamento
2. Aprovar a integração com o projeto principal
3. **Não substituir o estádio de produção sem autorização explícita**

---

## Arquivos criados nesta etapa

| Caminho | Tipo |
|---------|------|
| `Assets/ExternalAnimationTests/Stadium/Models/*.fbx` | Modelos (6 arquivos) |
| `Assets/ExternalAnimationTests/Stadium/Textures/*.png` | Texturas (8 arquivos) |
| `Assets/Editor/StadiumImportLab.cs` | Editor Script de importação |
| `Assets/ExternalAnimationTests/Stadium/ENTREGA_FASE_VISUAL_02.md` | Este documento |

**Aguardando execução no Unity Editor para gerar o prefab, a cena e as capturas de tela.**
