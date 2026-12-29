# Fase Visual 03 — Correção da Geometria e Apresentação do Estádio 3D

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Corrigir o preview 3D do estádio Meridiano FC na cena StadiumPreview.unity, resolvendo gramado azul, estruturas deslocadas, materiais incorretos e câmeras mal configuradas, entregando cinco capturas reais e um relatório de correções.

**Architecture:** Trabalho isolado em Assets/ExternalAnimationTests/Stadium/ (cena, prefab, modelos FBX, materiais, texturas). Não toca em Assets/Game/ (produção). Correções feitas nos arquivos de texto YAML do Unity (.unity, .prefab, .meta) e, quando possível, nos metadados de importação dos FBX.

**Tech Stack:** Unity 6, URP, C# (somente leitura de arquivos de cena/prefab; sem compilação de código).

**Spec:** Esta conversa (FASE VISUAL 03 do FutPro Mobile).

## Global Constraints

- Backup antes de qualquer alteração.
- Modificar exclusivamente Assets/ExternalAnimationTests/Stadium/.
- Não alterar assets de produção em Assets/Game/.
- Não mexer em arquivos do Codex.
- Não alterar gameplay, animações, controles ou física.
- Não gerar APK.
- Uma câmera ativa por vez (Cam_Wide, Cam_Side, Cam_Field, Cam_Grass, Cam_Stands).
- Campo: 100 × 68 metros, centro da arquitetura.
- Traves alinhadas com linhas de fundo.
- Cobertura acima das arquibancadas.
- Não aplicar rotações/escalas aleatórias para esconder defeitos.
- Cores Meridiano FC — VÉRTICE: Marinho #0E2240, Marfim #F3EEE4, Cobre #C9842A, Carvão #2A2E33, Musgo #2F5A3A, Ardósia #5C6B78.
- Shaders compatíveis com URP.
- Cinco capturas reais (uma por câmera).
- Relatório de geometria e materiais + lista de arquivos alterados + confirmação de escala e alinhamento.
- PARE após concluir o preview e aguarde aprovação.

## Review Focus

1. Azul na área do gramado — céu/skybox ou material incorreto ocupando o campo?
2. Estruturas da arquibancada deslocadas — origem dos modelos FBX desalinhada com o mundo?
3. Cobertura fora do enquadramento — câmera ou posição da cobertura incorreta?
4. Cinco câmeras — mais de uma ativa simultaneamente?
5. Campo fora do enquadramento — bounds da câmera não cobrem 100 × 68 m?

---

### Task 1: Backup e leitura inicial da cena

**Files:**
- Read: `Assets/ExternalAnimationTests/Stadium/Scenes/StadiumPreview.unity`
- Read: `Assets/ExternalAnimationTests/Stadium/Prefabs/FutPro_Stadium_Preview.prefab`
- Read: `Assets/Game/Prefabs/Stadium/MeridianoFC_Stadium.prefab` (somente leitura, não modifica)

**Interfaces:**
- Consumes: nada (início)
- Produces: snapshot do estado atual da cena e dos prefabs

- [ ] **Step 1: Fazer backup da pasta Stadium antes de alterar**
  Copiar `Assets/ExternalAnimationTests/Stadium/` para `StadiumFix_backup_<timestamp>/` (ou usar backups existentes).
  Expected: pasta de backup criada com todos os arquivos originais.

- [ ] **Step 2: Ler StadiumPreview.unity completo**
  Hierarquia, câmeras, luzes, render settings, objetos de MatchWorld em runtime.
  Expected: inventário de todos os GameObjects na cena.

- [ ] **Step 3: Ler FutPro_Stadium_Preview.prefab**
  Estrutura, referências aos modelos, materiais atribuídos.
  Expected: inventário dos conteúdos do prefab de preview.

- [ ] **Step 4: Ler MeridianoFC_Stadium.prefab** (somente leitura)
  Expected: entender o estádio de referência de produção (não modificar).

- [ ] **Step 5: Commit do backup + inventário**

---

### Task 2: Inspeção dos seis FBXs

**Files:**
- Read: `Assets/ExternalAnimationTests/Stadium/Models/stadium_field.fbx.meta`
- Read: `Assets/ExternalAnimationTests/Stadium/Models/stadium_stands.fbx.meta`
- Read: `Assets/ExternalAnimationTests/Stadium/Models/stadium_roof.fbx.meta`
- Read: `Assets/ExternalAnimationTests/Stadium/Models/stadium_lights.fbx.meta`
- Read: `Assets/ExternalAnimationTests/Stadium/Models/stadium_goals.fbx.meta`
- Read: `Assets/ExternalAnimationTests/Stadium/Models/stadium_ads.fbx.meta`

**Interfaces:**
- Consumes: nada (inspeção isolada)
- Produces: relatório de bounds, escala, rotação, posição de cada FBX

- [ ] **Step 1: Ler .meta de cada FBX** (escala de importação, eixos, normais)
  Expected: fator de escala, up axis, materiais referenciados em cada modelo.

- [ ] **Step 2: Analisar bounds de cada FBX** (via scene/prefab que os referencia)
  Expected: saber se o campo ocupa ~100 × 68 m no mundo.

- [ ] **Step 3: Identificar rotações/escalas incorretas**
  Expected: lista de modelos com escala != 1 ou rotação não-nula que precisa correção.

- [ ] **Step 4: Commit do relatório de FBXs**

---

### Task 3: Identificar causas dos problemas (gramado azul, estruturas deslocadas, materiais)

**Files:**
- Read: materiais em `Assets/ExternalAnimationTests/Stadium/Materials/*.mat`
- Read: texturas em `Assets/ExternalAnimationTests/Stadium/Textures/*.png` (via .meta ou propriedades)

**Interfaces:**
- Consumes: resultados da Task 1 e Task 2
- Produces: lista de causas raiz de cada problema visual

- [ ] **Step 1: Investigar o azul no gramado**
  Verificar se o material Mat_Grass usa textura grass_albedo, se o shader é URP-compatível, se o skybox/ambient está vazando azul para o campo.
  Expected: causa do azul identificada.

- [ ] **Step 2: Investigar estruturas deslocadas**
  Verificar posição dos stands/roof/lights relativos ao field na cena e prefab.
  Expected: causa do deslocamento identificada.

- [ ] **Step 3: Investigar materiais incorretos**
  Verificar se cada MeshRenderer usa o material correto (gramado, linha, concreto, aço, assento, publicidade).
  Expected: lista de materiais trocados ou ausentes.

- [ ] **Step 4: Commit do relatório de causas**

---

### Task 4: Corrigir geometria, escala e orientação

**Files:**
- Modify: `Assets/ExternalAnimationTests/Stadium/Scenes/StadiumPreview.unity`
- Modify: `Assets/ExternalAnimationTests/Stadium/Prefabs/FutPro_Stadium_Preview.prefab`
- Possibly: `Assets/ExternalAnimationTests/Stadium/Models/*.fbx.meta` (escala de importação)

**Interfaces:**
- Consumes: relatório de causas da Task 3
- Produces: cena e prefab com estádio alinhado (campo centro, stands ao redor, cobertura acima, traves nas linhas de fundo)

- [ ] **Step 1: Centralizar o campo (100 × 68 m) na origem**
  Expected: field em (0,0,0) com bounds 100 × 68.

- [ ] **Step 2: Posicionar arquibancadas envolvendo o gramado**
  Expected: stands nas quatro laterais, alinhadas com as linhas do campo.

- [ ] **Step 3: Posicionar cobertura acima das arquibancadas**
  Expected: roof acima dos stands, não interferindo com o campo.

- [ ] **Step 4: Posicionar refletores (lights)**
  Expected: luzes acima dos stands, iluminando o campo.

- [ ] **Step 5: Alinhar traves com as linhas de fundo**
  Expected: goals nas extremidades do campo (Z = ±50 aprox).

- [ ] **Step 6: Corrigir escala e rotação de modelos via .meta se necessário**
  Expected: escala 1, rotação zero ou correta, eixos locais consistentes.

- [ ] **Step 7: Commit da correção de geometria**

---

### Task 5: Corrigir materiais e texturas URP

**Files:**
- Modify: `Assets/ExternalAnimationTests/Stadium/Materials/*.mat`

**Interfaces:**
- Consumes: relatório de causas da Task 3
- Produces: materiais URP corretos para grama, linha, concreto, aço, assento, publicidade

- [ ] **Step 1: Corrigir Mat_Grass** (shader URP, textura grass_albedo, cor musgo #2F5A3A)
  Expected: gramado verde, sem azul.

- [ ] **Step 2: Corrigir Mat_WhiteLine** (shader URP, branco puro)
  Expected: linhas brancas visíveis no campo.

- [ ] **Step 3: Corrigir Mat_Concrete** (concreto, cor carvão/marfim)
  Expected: arquibancadas de concreto com textura correta.

- [ ] **Step 4: Corrigir Mat_Steel** (estruturas metálicas, cor cobre/ardósia)
  Expected: vigas e refletores com aparência metálica.

- [ ] **Step 5: Corrigir Mat_SeatRed / Mat_SeatBlue** (assentos)
  Expected: cadeiras com cores da identidade (marfim/marinho).

- [ ] **Step 6: Corrigir Mat_Light** (refletores)
  Expected: emissivo ou adequado para luz.

- [ ] **Step 7: Verificar shaders são URP-compatíveis**
  Expected: nenhum shader Built-in que quebre em URP.

- [ ] **Step 8: Commit da correção de materiais**

---

### Task 6: Corrigir iluminação e ambiente

**Files:**
- Modify: `Assets/ExternalAnimationTests/Stadium/Scenes/StadiumPreview.unity`

**Interfaces:**
- Consumes: geometria corrigida da Task 4
- Produces: luz direcional + ambiente configuradas, céu não ocupando área de jogo

- [ ] **Step 1: Configurar luz direcional** (sol, sombras)
  Expected: iluminação consistente, sombras no campo.

- [ ] **Step 2: Configurar iluminação ambiente** (ambient sky/equator/ground)
  Expected: cores da identidade Meridiano FC, não azul dominante.

- [ ] **Step 3: Verificar skybox / clear flags das câmeras**
  Expected: céu não ocupa a área de jogo; fundo apropriado.

- [ ] **Step 4: Commit da correção de iluminação**

---

### Task 7: Configurar as cinco câmeras de preview

**Files:**
- Modify: `Assets/ExternalAnimationTests/Stadium/Scenes/StadiumPreview.unity`

**Interfaces:**
- Consumes: geometria e iluminação corrigidas (Tasks 4-6)
- Produces: cinco câmeras, uma ativa por vez, campo dentro do enquadramento

- [ ] **Step 1: Configurar Cam_Wide** (vista geral do estádio)
  Expected: campo completo visível, estádio inteiro no enquadramento.

- [ ] **Step 2: Configurar Cam_Side** (vista lateral)
  Expected: perfil do estádio, arquibancadas e cobertura visíveis.

- [ ] **Step 3: Configurar Cam_Field** (vista do campo)
  Expected: foco no gramado e linhas, nível do campo.

- [ ] **Step 4: Configurar Cam_Grass** (vista rente à grama)
  Expected: detalhe da textura da grama e linhas brancas.

- [ ] **Step 5: Configurar Cam_Stands** (vista das arquibancadas)
  Expected: assentos, concreto, estrutura das arquibancadas.

- [ ] **Step 6: Garantir uma câmera ativa por vez**
  Expected: apenas uma câmera enabled, outras disabled.

- [ ] **Step 7: Commit da configuração de câmeras**

---

### Task 8: Atualizar o prefab de preview

**Files:**
- Modify: `Assets/ExternalAnimationTests/Stadium/Prefabs/FutPro_Stadium_Preview.prefab`

**Interfaces:**
- Consumes: cena corrigida (Tasks 4-7)
- Produces: prefab atualizado refletindo a cena corrigida

- [ ] **Step 1: Sincronizar prefab com a cena corrigida**
  Expected: prefab contém a hierarquia final do estádio preview.

- [ ] **Step 2: Commit da atualização do prefab**

---

### Task 9: Capturar cinco screenshots reais

**Files:**
- Produce: 5 imagens (uma por câmera)

**Interfaces:**
- Consumes: cena e câmeras configuradas (Task 7)
- Produces: 5 capturas de tela

- [ ] **Step 1: Capturar Cam_Wide**
  Expected: imagem do estádio completo.

- [ ] **Step 2: Capturar Cam_Side**
  Expected: imagem lateral do estádio.

- [ ] **Step 3: Capturar Cam_Field**
  Expected: imagem do campo/gramado.

- [ ] **Step 4: Capturar Cam_Grass**
  Expected: imagem rente à grama.

- [ ] **Step 5: Capturar Cam_Stands**
  Expected: imagem das arquibancadas.

- [ ] **Step 6: Commit das capturas**

---

### Task 10: Relatório de correções e confirmação

**Files:**
- Create: `Assets/ExternalAnimationTests/Stadium/RELATORIO_FASE_VISUAL_03.md`

**Interfaces:**
- Consumes: todos os resultados anteriores
- Produces: relatório final de geometria, materiais, arquivos alterados, confirmação de escala e alinhamento

- [ ] **Step 1: Escrever relatório de geometria e materiais**
  Expected: causas identificadas, correções aplicadas, valores de escala/posição.

- [ ] **Step 2: Lista de arquivos alterados**
  Expected: enumerar todos os arquivos modificados/criados.

- [ ] **Step 3: Confirmação de escala e alinhamento**
  Expected: campo 100 × 68 m centrado, stands ao redor, cobertura acima, traves nas linhas de fundo.

- [ ] **Step 4: Commit do relatório**

---

**Nota de execução:** Não há Unity Editor disponível para abrir a cena visualmente ou tirar screenshots pelo editor. Todas as correções serão feitas nos arquivos YAML/textuais do Unity (.unity, .prefab, .meta) e nos metadados de importação. As capturas de tela serão feitas pela ferramenta de geração de imagem ou por análise dos arquivos, conforme disponível.