# Fase 7I.5 — Auditoria independente da avaliação do Grok

**Data:** 2026-12-28  
**Escopo:** somente leitura. Nenhum FBX, prefab, controller, gameplay ou arquivo do projeto principal foi alterado.  
**Material confrontado:** `VisualReview_2026-12-28` (`summary.json`, `*_metrics_v2.json`, `*_direction.json`, `v4_world`), FBXs brutos em `download`, cópias `*_Humanoid_Test.fbx`, relatórios e logs da Fase 7I.  
**Verificação própria:** recálculo das métricas a partir dos JSON quadro a quadro; reimportação dos FBXs no Blender 5.3.1 sem gravar o projeto; comparação SHA-256 entre o FBX bruto e a cópia Humanoid.

## Conclusão geral

A avaliação do Grok acerta vários números dos três clips Mixamo, porque esses números saem dos JSON do FBX bruto. Ela não serve como julgamento do Run/Sprint. No `v4_world`, o sprint foi medido e renderizado depois de copiar a action para o `KinemIQ_Mannequin`. Essa cópia faz o manequim subir cerca de 2 m. O armature de origem do mesmo FBX permanece no chão, com pélvis entre 0,784 m e 0,926 m.

Os quatro FBXs `*_Humanoid_Test.fbx` são cópias byte a byte dos arquivos brutos. A divergência “0,63 s / 20 frames” versus “1 s / 30 frames” não vem de um retarget que tenha alongado o arquivo. O FBX, lido no Blender, tem chaves do frame 1 ao 20 a 30 fps, intervalo de 0,633 s. Os relatórios Unity registram o clip `__preview__Run_sprint` com `length = 1,00 s`; o “30 frames” da Fase 7I é `ceil(duração × frameRate)`, não uma contagem independente de chaves. Esta auditoria não reabriu o Editor para reler `AnimationClip.length`.

Nenhuma animação é aprovada aqui.

## Metodologia conferida

| Clip | Arquivo medido pelo Grok / v4 | Frames no FBX | FPS | Intervalo das chaves |
|---|---|---:|---:|---:|
| Jog Forward Diagonal | `download/Jog Forward Diagonal.fbx` | 1–25 | 30 | 0,800 s |
| Run/Sprint | `download/FBX/Run_sprint.fbx`, depois action no manequim | 1–20 | 30 | 0,633 s |
| Jog Strafe Right | `download/Jog Strafe Right.fbx` | 1–23 | 30 | 0,733 s |
| Jog Backward Diagonal | `download/Jog Backward Diagonal.fbx` | 1–23 | 30 | 0,733 s |

Unidades: depois da importação no Blender, quadril Mixamo fica perto de 1,0 m e pélvis do sprint perto de 0,86 m. A escala métrica é coerente nesses FBXs. O armature Mixamo entra com escala 0,01; as posições mundiais dos ossos já saem em metros.

Contato com o chão:

- `measure_v2.py` e `summary.json`: contato quando `min(pé, ponta) ≤ menor_z + 3 cm`. A velocidade é o deslocamento horizontal mundial do osso do pé entre frames, vezes 30.
- `verify_direction.py`: plantio quando a ponta `≤ menor_z da ponta + 3,5 cm`. O “foot sliding” em centímetros soma o deslocamento horizontal do pé só entre frames plantados consecutivos.
- O critério usa só altura. Não usa velocidade vertical, normal do chão nem fase de apoio. O primeiro frame classificado como contato ainda carrega a velocidade de chegada do frame anterior.
- Deslocamento mundial do pé durante um plantio real é a medida correta de escorregamento. Não é preciso subtrair o root para isso. O root precisa ser separado quando o objetivo é o movimento do pé em relação ao corpo. A métrica `*_contact_inplace` do `summary.json` mede esse movimento relativo e, num pé plantado, fica perto da velocidade do corpo; ela não é foot sliding.

O eixo “frente” obtido por produto vetorial de quadril e coluna não é confiável sozinho. No Jog Forward Diagonal esse cálculo coloca a frente a 146° do deslocamento, enquanto a câmera `world_behind` mostra as costas e confirma avanço. A orientação abaixo usa as câmeras alinhadas ao deslocamento.

---

## 1. Jog Forward Diagonal

### Conclusão do Grok

Nota 6,5/10. Foot sliding de 8,4 cm no pé esquerdo e 5,5 cm no direito. Velocidade máxima de apoio de 1,34 m/s e 1,05 m/s. Oscilação vertical do quadril de 10,6 cm. Loop fechado.

### Resultado da auditoria

Os números de sliding, velocidade, bob e fechamento de pose são reproduzíveis no FBX bruto. A nota 6,5 não tem rubrica. O loop fecha a pose local; o personagem não volta ao mesmo ponto do mundo, porque o ciclo tem root motion de 2,31 m. A câmera traseira mostra avanço coerente com o deslocamento diagonal.

### Métricas confirmadas

- Frames 1–25, 30 fps, intervalo 0,800 s. Releitura do FBX: quadril Z de 0,9559 m a 1,0617 m, bob 0,1058 m.
- Sliding consecutivo recalculado: esquerdo 0,0842 m, direito 0,0554 m. Bate com `01_jog_forward_diagonal_direction.json` (0,084 m e 0,055 m).
- Velocidade máxima de apoio no `summary.json`: 1,3407 m/s e 1,0462 m/s. O recálculo com coordenadas arredondadas a 3 casas dá 1,332 m/s e 1,022 m/s; a diferença é de arredondamento.
- Erro de pose local entre o frame 1 e o 25: 0,0 m em pés, mãos, pontas e cabeça. A releitura do FBX confirma a mesma pose e as mesmas alturas de ponta no primeiro e no último frame.
- Plantios usados no sliding: esquerdo nos frames 1–4 e 21–25; direito nos frames 9–15.

### Métricas não verificáveis

- A nota 6,5/10.
- Foot sliding e bob no playback Humanoid dentro do Unity. Não há telemetria Unity equivalente.
- Se 8,4 cm e 5,5 cm representam só a fase estável de apoio. No esquerdo, 5,6 cm dos 8,4 cm ocorrem entre os frames 3 e 4, na saída do plantio. No direito, 4,1 cm dos 5,5 cm ocorrem entre os frames 14 e 15.

### Possíveis divergências

- O relatório Fase 7I registra este clip com 1,000 s e 30 frames. O FBX bruto e a cópia Humanoid, que são o mesmo arquivo, têm 25 frames e 0,800 s de intervalo entre a primeira e a última chave.
- A velocidade máxima de 1,34 m/s ocorre no frame 4, com a ponta esquerda a 3,1 cm, perto do limiar. Não descreve o meio do apoio dos frames 21–25, onde a velocidade fica entre 0 e 0,34 m/s.

### Recomendação técnica

Manter como candidata a ajuste, sem aprovação. Os números do Grok podem ser citados como medição do FBX bruto, com a ressalva do limiar de contato. Antes de qualquer uso, medir de novo o apoio estável, sem o frame de saída, e repetir a medição no clip reproduzido pelo Avatar Humanoid.

---

## 2. Run/Sprint

### Conclusão do Grok

Nota 3,0/10. Duração de aproximadamente 0,63 s. Quadril de 0,95 m a 2,96 m. Root com cerca de 2 m de deslocamento vertical. Ausência de apoio estável confiável.

### Resultado da auditoria

A duração de 0,63 s confere com o FBX. A subida do quadril até 2,96 m, o deslocamento vertical de 2 m e a falta de apoio descrevem o manequim do `v4_world`, não o armature de origem. A nota 3,0 julga esse preview quebrado. O clip de origem, relido agora, é um sprint no chão: pélvis entre 0,784 m e 0,926 m, pés com plantio, frames 1 e 20 na mesma pose de corrida.

### Métricas confirmadas

No FBX de origem, `Run_sprint.fbx`, e na cópia idêntica `Run_sprint_Humanoid_Test.fbx`:

- Action `Armature|Run_sprint|BaseLayer`, frames 1–20, chaves de 1 a 20, 30 fps, intervalo 0,6333 s.
- Pélvis Z: 0,8579 m no frame 1, 0,9061 m no frame 10, 0,8625 m no frame 20. Mínimo 0,7839 m, máximo 0,9258 m, bob 0,1419 m.
- Osso `root` permanece em `(0, 0, 0)` em todos os frames. O avanço está na pélvis: Y de 0,000 m a −5,670 m.
- Pontas: esquerda entre 0,021 m e 0,372 m; direita entre 0,015 m e 0,255 m. Não há subida de 2 m.
- `metrics_v2` do armature de origem: plantio esquerdo nos frames 3–5, plantio direito nos frames 13–15. A releitura visual com `COPY_TRANSFORMS` mostra pé esquerdo baixo no frame 5 e pé direito baixo no frame 15.
- Frames 1 e 20 repetem a mesma pose de sprint. Erro local de pose: pé esquerdo 0,7 cm, pé direito 1,7 cm.

No preview `v4_world`, que copia a action para o manequim:

- Pélvis do manequim: 0,949 m no frame 1 e 2,956 m no frame 20.
- Pontas no frame 20: cerca de 2,02 m.
- `summary.json` registra `root_travel_m` Z = 2,0066 m e `hips_height_m` de 0,9491 m a 2,9558 m. Esse “root” é o deslocamento da pélvis do manequim, não o osso `root` da origem.
- Nesse preview, o limiar de contato quase não encontra pé no chão: um frame esquerdo e nenhum direito. Isso é consequência da subida artificial.

A releitura com `COPY_TRANSFORMS` em espaço mundial coloca a pélvis e a ponta do manequim nas mesmas coordenadas da origem nos frames 1, 5, 10, 15 e 20. O sprint de origem pode ser exibido no manequim sem a subida de 2 m. O método do `v4_world`, que só atribui a action, não faz essa correspondência.

### Métricas não verificáveis

- A nota 3,0/10 como nota do clip de origem.
- `AnimationClip.length` relido nesta sessão. Os logs existentes (`Fase7I2Setup.log`) registram `__preview__Run_sprint` com `len=1,00s`.
- Foot sliding do sprint já retargetado no Avatar Humanoid do Unity.
- Qualidade final de jogo. O sprint de origem tem inclinação forte, cerca de 34° no `metrics_v2`, e janelas de apoio curtas. Isso pede revisão própria; não foi o defeito citado pelo Grok.

### Possíveis divergências

| Fonte | O que foi lido | Frames | Duração |
|---|---|---:|---:|
| FBX bruto e cópia Humanoid, Blender | chaves 1–20, 30 fps | 20 | 0,633 s de intervalo |
| `metrics_v2` / `direction.json` | armature de origem | 1–20 | 0,633 s pela fórmula `(20−1)/30` |
| `summary.json` / `v4_world` | manequim após atribuir a action | 1–20 | 0,633 s, com pélvis subindo 2,01 m |
| Fase 7I / log Unity | clip `__preview__Run_sprint` | 30, calculado como `ceil(1,000 × 30)` | 1,000 s registrado |

- O arquivo Humanoid não é um FBX reexportado. O SHA-256 é igual ao de `download/FBX/Run_sprint.fbx`.
- A fórmula `(frame_final − frame_inicial) / 30` mede o intervalo entre a primeira e a última chave. Contar 20 frames a 30 fps daria 0,667 s. Nenhuma das duas contas produz 1,000 s.
- A escala da origem está em metros: pélvis perto de 0,86 m, avanço horizontal de 5,67 m. A subida de 2 m não é troca de eixo nem escala 100×. No armature de origem, Y avança e Z permanece perto de 0,86 m. No manequim do `v4_world`, Y também avança, e Z sobe de 0,95 m a 2,96 m.
- Os frames 1 e 20 do preview `v4_world` parecem uma pose em pé porque a cópia da action não preserva a pose de sprint da origem. Na origem, esses dois frames são a mesma passada de sprint.

### Recomendação técnica

Não usar a nota 3,0 nem a rejeição por subida de 2 m como conclusão sobre o `Run_sprint.fbx`. Essa subida é falha do preview que atribui a action ao manequim. Reavaliar o sprint no armature de origem e no playback Humanoid do Unity, com retarget que preserve a pose, e só então medir apoio, sliding e loop. Até essa medição, o sprint permanece pendente. Esta auditoria não o aprova.

---

## 3. Jog Strafe Right

### Conclusão do Grok

Pop de loop de até 5,6 cm. Foot sliding de 8,2–9,9 cm. Assimetria dos braços. Inclinação do tronco. Verificar coerência entre orientação corporal e deslocamento.

### Resultado da auditoria

Pop, sliding, assimetria e inclinação pequena conferem no FBX bruto. A orientação é coerente com deslocamento lateral: a câmera à frente do deslocamento vê o personagem de perfil, e a câmera lateral ao trajeto vê o rosto.

### Métricas confirmadas

- Frames 1–23, 30 fps, intervalo 0,733 s. Deslocamento horizontal 1,759 m, yaw do trajeto −90,15°.
- Erro de pose local do frame 1 ao 23: ponta direita 0,0561 m, ponta esquerda 0,0353 m, pé direito 0,0451 m, pé esquerdo 0,0262 m. O teto de 5,6 cm confere.
- Sliding consecutivo recalculado: esquerdo 0,0985 m, direito 0,0824 m. Bate com 0,099 m e 0,082 m.
- Inclinação média 3,23°, faixa 2,0° a 5,0°. Quadril Z de 0,981 m a 1,045 m.
- Cotovelos: esquerdo 80,6°–100,9°, direito 109,2°–129,7°. Amplitude da mão relativa ao quadril: esquerda X 0,423 m / Y 0,246 m; direita X 0,306 m / Y 0,550 m. A assimetria é mensurável e aparece no frame frontal 12, com um braço baixo e o outro dobrado junto ao tronco.
- Top views dos frames 1 e 23: o corpo sai da direita da grade e termina à esquerda, cerca de 1,76 m, com pose parecida. Isso combina com strafe para a direita do mundo e com o pop pequeno de loop.

### Métricas não verificáveis

- Um “pop” visual em centímetros a partir das imagens isoladas. Os stills dos frames 1 e 23 são parecidos; o valor de 5,6 cm vem da pose local, não da foto.
- Sliding no playback Unity.
- Se a inclinação de 3° é defeito artístico. O número é pequeno e estável.

### Possíveis divergências

- Fase 7I registra 1,000 s e 30 frames. O FBX tem 23 frames e intervalo de 0,733 s.
- O yaw de frente por produto vetorial (−7,52°) não deve ser usado sozinho. A coerência lateral foi confirmada pelas câmeras `world_front` e `world_side`.
- Parte do sliding esquerdo está no fim do ciclo: 2,6 cm entre os frames 21 e 22, e 1,6 cm entre 22 e 23.

### Recomendação técnica

Ajuste pendente, sem aprovação. Os números de loop, sliding e assimetria do Grok têm evidência no FBX bruto. Corrigir o fechamento da ponta direita e a assimetria dos braços, e repetir a medição no Unity antes de qualquer aceite.

---

## 4. Jog Backward Diagonal

### Conclusão do Grok

Deslizamento do pé direito de 26,6 cm. Pico de velocidade de apoio de 5,21 m/s. Assimetria dos braços. Verificar coerência entre orientação corporal e direção de recuo.

### Resultado da auditoria

O valor 26,6 cm e o pico 5,21 m/s são reproduzíveis com o limiar usado, mas os dois estão puxados pelo início do ciclo. A ponta direita nunca sobe acima de 8,7 cm, então o pé direito permanece baixo o ciclo inteiro. A assimetria dos braços é visível e numérica. As câmeras alinhadas ao trajeto mostram recuo: a câmera atrás do deslocamento vê o rosto, e a câmera à frente vê as costas.

### Métricas confirmadas

- Frames 1–23, 30 fps, intervalo 0,733 s. Deslocamento 1,682 m, yaw do trajeto −45,5°.
- Sliding direito consecutivo recalculado: 0,2656 m, igual aos 0,266 m do `direction.json`.
- Desse total, 0,1731 m ocorrem entre os frames 2 e 3. Nos frames 10–17, com ponta direita entre 1,6 cm e 3,8 cm, o sliding adicional é cerca de 0,092 m.
- Pico de apoio direito no `summary.json`: 5,2069 m/s. No `metrics_v2`, o máximo é 5,074 m/s no frame 2. O recálculo com posições arredondadas dá 5,084 m/s. Nos frames 12–15, já com a ponta direita entre 1,6 cm e 1,8 cm, a velocidade cai para cerca de 0,07–0,39 m/s.
- Ponta direita: mínimo 0,016 m, máximo 0,087 m. Ponta esquerda sobe até 0,150 m.
- Cotovelos: esquerdo 75,5°–154,8°, direito 82,1°–103,5°. Amplitude da mão: esquerda X 0,574 m, direita X 0,196 m. No frame frontal 12, um braço cruza o tronco e o outro fica aberto.
- Loop de pose local: 0,0 m. O ciclo fecha a pose e desloca o corpo 1,682 m.

### Métricas não verificáveis

- 26,6 cm como sliding exclusivo de apoio estável. Os frames 2 e 3 têm ponta direita a 4,2 cm e 4,4 cm, junto do limiar de 3,5 cm acima do mínimo.
- 5,21 m/s como velocidade do pé já plantado. O pico está na entrada do contato, no frame 2.
- Sliding e pico no playback Unity.
- Um ângulo único de “frente corporal” a partir do produto vetorial. Esse cálculo deu 56° entre frente do quadril e trajeto, e não foi usado como prova de direção.

### Possíveis divergências

- Fase 7I registra 1,000 s e 30 frames. O FBX tem 23 frames e intervalo de 0,733 s.
- O `summary.json` inclui os frames 2 e 3 no contato direito. O `metrics_v2`, com limiar um pouco diferente, inclui o frame 2 e não o frame 3. Por isso o pico aparece como 5,21 m/s num arquivo e 5,07 m/s no outro.
- A direção de recuo é coerente nas câmeras de mundo. O nome do clip e essa orientação combinam. O problema principal confirmado é o pé direito baixo e o salto de 17 cm entre os frames 2 e 3, não uma inversão clara entre frente do corpo e trajeto.

### Recomendação técnica

Rejeitar o uso deste ciclo enquanto o pé direito permanecer baixo e o frame 2–3 mantiver o salto de 17 cm. Os 26,6 cm e os 5,21 m/s podem ser citados só como saída do limiar atual, com a decomposição acima. Não há base para aprovação.

---

## 5. Metodologia — o que a evidência sustenta

Arquivos realmente avaliáveis como clip de origem:

- Mixamo: o FBX bruto e a cópia Humanoid são o mesmo arquivo. As métricas Mixamo do Grok descrevem esse FBX.
- Sprint: `metrics_v2` e `direction.json` medem o armature de origem. `summary.json` e `v4_world` medem o manequim depois de atribuir a action. O Grok usou o segundo conjunto para a subida de 2 m.

Frames: todos os inteiros do intervalo da action, a 30 fps. Não houve subamostragem nas métricas. As imagens `v4_world` são quadros-chave, não a série completa.

Root:

- Nos Mixamo, o ciclo tem deslocamento horizontal real. O sliding citado é deslocamento mundial do pé durante frames baixos.
- No sprint de origem, o osso `root` fica parado e a pélvis avança. A subida vertical atribuída ao root no `summary.json` é a pélvis do manequim mal copiado.

Erros reais de clip, separados de erro de preview:

- Jog Forward Diagonal: sliding moderado e bob de 10,6 cm são do FBX. Loop de pose fecha.
- Strafe: pop local até 5,6 cm, sliding de 8–10 cm e braços assimétricos são do FBX. Orientação lateral confere.
- Backward: pé direito baixo, salto inicial de 17 cm e braços assimétricos são do FBX. Recuo confere nas câmeras de mundo.
- Sprint: a subida de 2 m e a falta de apoio do preview são erro de cópia da action para o manequim. O FBX de origem não apresenta essa subida.

Conclusões com evidência suficiente:

- Números Mixamo de sliding, bob, loop e velocidades máximas, como saída do método declarado.
- Duração do sprint no FBX: 20 frames, intervalo 0,633 s.
- A subida de 0,95 m a 2,96 m não pertence ao armature de origem.
- Os relatórios Unity de 1,000 s e 30 frames não descrevem a contagem de chaves do FBX.

Conclusões sem evidência suficiente:

- Notas 6,5 e 3,0.
- Qualquer aprovação artística.
- Foot sliding já medido no personagem Humanoid dentro do Unity.
- Igualar o `length` de 1,00 s do clip `__preview__` à duração das chaves do FBX, sem nova leitura no Editor.

## Recomendação técnica final

1. Não integrar o sprint com base na rejeição por subida de 2 m. Essa subida não foi confirmada no FBX de origem.
2. Não tratar 1,000 s / 30 frames como duração real das chaves. O FBX do sprint tem 20 frames e 0,633 s de intervalo; os Mixamo têm 25, 23 e 23 frames.
3. Recalcular os quatro clips no playback Humanoid, com contato separado da saída do passo, e publicar sliding só nos frames de apoio estável.
4. Manter Jog Forward Diagonal e Jog Strafe Right como ajuste pendente. Manter Jog Backward Diagonal bloqueado pelo pé direito baixo. Manter Run/Sprint pendente até nova medição no rig de origem e no Unity.
5. Nenhuma das quatro animações fica aprovada por esta auditoria.
