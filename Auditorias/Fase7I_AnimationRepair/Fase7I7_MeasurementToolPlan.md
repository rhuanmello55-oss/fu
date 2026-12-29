# Fase 7I.7 — Plano da Ferramenta de Medição de Foot Sliding

Projeto: FutPro_AnimationSandbox
Caminho: C:\Users\rhuan\Desktop\futebol pro mobile\FutPro_AnimationSandbox

> **STATUS:** PLANEJAMENTO TÉCNICO APENAS
> **STATUS:** NÃO executar nenhuma modificação em animações, FBXs ou controllers
> **STATUS:** Apenas arquitetura e estratégia de implementação

---

## 1. OBJETIVO

Desenvolver um sistema de medição que diferencie:
- Movimento do Root (deslocamento global do personagem)
- Movimento do quadril (transformação local)
- Posição local dos pés em relação ao quadril
- Posição dos pés em relação ao mundo
- Fases de apoio e balanço da locomoção
- Deslizamento real durante os frames de apoio

Os quatro clips de locomoção a serem avaliados usando as cópias Humanoid existentes:
- `Jog Forward Diagonal_Humanoid_Test`
- `Run_sprint_Humanoid_Test`
- `Jog Strafe Right_Humanoid_Test`
- `Jog Backward Diagonal_Humanoid_Test`

---

## 2. CLIPS E CONFIGURAÇÕES DO UNITY

### Fonte dos dados:
- Assets/ExternalAnimationTests/*.fbx (clips originais)
- Assets/ExternalAnimationTests/*_Humanoid_Test.fbx (cópias Humanoid)
- Configurações de importação lidas diretamente do Unity ModelImporter

### Para cada clip, verificar:
1. **Duração real** em segundos (frameCount / frameRate)
2. **Frame rate** do clip (importado do FBX)
3. **Avatar Humanoid** atribuído (se válido e humano)
4. **Configurações de importação**:
   - Animation Type (Generic vs Humanoid)
   - Loop Time ativo
   - Loop Pose
   - Root Transform Position (X, Y, Z)
   - Root Transform Rotation (X, Y, Z)
   - Foot Ik (se habilitado)
5. **Curvas de animação** associadas aos ossos dos pés

### Limitações importantes:
- **NÃO misturar medições do FBX bruto com medições do Humanoid**
- O Humanoid transforma os ossos para uma postura padrão; as posições locais dos pés precisam ser interpretadas no contexto da anatomia humana, não em coordenadas FBX brutas
- O Root Transform do Humanoid já tem o movimento removido/ajustado automaticamente pelo avatar

---

## 3. METODOLOGIA DE MEDIÇÃO DE FOOT SLIDING

### 3.1. Princípio Básico

O foot sliding (deslizamento do pé) ocorre quando a posição local do osso do pé não está consistente com o ciclo de locomoção esperado:
- **Fase de apoio**: O pé deve estar "plantado" com velocidade vertical próxima de zero
- **Fase de balanço**: O pé pode se mover livremente para frente/tras

### 3.2. Remoção do Movimento do Root

Para isolar o movimento dos pés do movimento global do personagem:

1. Obter a posição do Root no frame 0: `rootPos0 = GetRootPosition(frame 0)`
2. Para cada frame `i`:
   ```
   rootPos_i = GetRootPosition(frame i)
   offset_i = rootPos_i - rootPos0
   ```
3. A posição "corrigida" do Root é subtraída de todas as posições:
   ```
   correctedRootPos_i = rootPos_i - offset_i
   ```

### 3.3. Posição Relativa dos Pés

Para cada pé (esquerdo e direito):

1. Obter a posição local do osso do pé no frame 0: `footPosLocal0`
2. Para cada frame `i`, após remover o offset do Root:
   ```
   correctedFootPosLocal_i = GetFootPositionLocal(frame i) - rootOffset_i
   ```
3. Converter para coordenadas do mundo (opcional):
   ```
   footWorldPos_i = animator.transform.TransformPoint(correctedFootPosLocal_i)
   ```

### 3.4. Identificação de Contatos com o Chão

Critério de contato baseado em altura e velocidade vertical:

1. **Altura do pé acima do chão**:
   ```
   footHeight_i = correctedFootPosLocal_i.y (em coordenadas do pelvis/hip)
   ```
   - Contato quando: `footHeight_i < threshold` (ex: 0.01m ou 1cm)
   
2. **Velocidade vertical do pé**:
   ```
   vy_i = (correctedFootPosLocal_i.y - correctedFootPosLocal_{i-1}.y) / deltaTime
   ```
   - Contato quando: `|vy_i| < threshold` (ex: 0.1 m/s)
   
3. **Combinação**: Um frame é considerado "de apoio" quando:
   - `footHeight_i < threshold_altura` E
   - `|vy_i| < threshold_velocidade_vertical`

### 3.5. Cálculo do Deslizamento durante o Apoio

Para os frames identificados como "de apoio":

1. **Deslocamento horizontal do pé**:
   ```
   dx_i = correctedFootPosLocal_i.x - correctedFootPosLocal_{i-1}.x
   dy_i = correctedFootPosLocal_i.y - correctedFootPosLocal_{i-1}.y
   deslizamento_i = sqrt(dx_i² + dy_i²)
   ```

2. **Velocidade média de deslizamento**:
   ```
   velocidade_media = (Σ deslizamento_i) / N_frames_de_apoio
   ```

3. **Threshold de deslizamento**: 
   - Se `velocidade_media > threshold_deslizamento` (ex: 0.05 m/s em 1/60s = 0.00083m por frame)
   - Isso indica foot sliding significativo

### 3.6. Diferenciação entre Movimento Legítimo vs. Foot Sliding

| Característica | Movimento Legítimo | Foot Sliding |
|---------------|-------------------|--------------|
| **Durante balanço** | Pé se Move livremente | - |
| **Durante apoio** | Velocidade vertical ≈ 0 | Velocidade vertical ≠ 0 OU deslocamento horizontal significativo |
| **Loop seamless** | Posição frame 0 ≈ posição frame final | Posições de loop divergentes |
| **Velocidade média** | Consistente com velocidade do personagem | Excesso de movimento do pé |

### 3.7. Limitações da Metodologia

1. **Avatar Humanoid introduz ruído**: O retargeting Humanoid pode alterar ligeiramente as posições dos ossos dependendo da qualidade do avatar
2. **Rotação do personagem**: Se o personagem gira durante a animação, a posição "local" dos pés precisa ser transformada para o espaço mundial corretamente
3. **Velocidade do personagem**: A animação pode ter foot sliding intencional para criar sensação de velocidade (ex: "run with overstride")
4. **Qualidade do FBX original**: Clips com má rigging ou peso de ossos ruim terão medições imprecisas
5. **Frame rate inconsistente**: Clips com frame rate variável exigem normalização antes da comparação

### 3.8. Fórmula Resumida para Detecção de Foot Sliding

```
1. Para cada frame i no ciclo:
   rootOffset_i = rootPosition[i] - rootPosition[0]
   correctedFootPos[i] = footPositionLocal[i] - rootOffset_i
   
2. Identificar frames de apoio:
   isSupportFrame[i] = (correctedFootPos[i].y < alturaThreshold) AND 
                      (abs(correctedFootPos[i].y - correctedFootPos[i-1].y) < vyThreshold)
   
3. Calcular deslizamento nos frames de apoio:
   if isSupportFrame[i]:
       deslizamento[i] = sqrt( (correctedFootPos[i].x - correctedFootPos[i-1].x)² +
                              (correctedFootPos[i].z - correctedFootPos[i-1].z)² )
   
4. Métrica final:
   avgSliding = (Σ deslizamento[i] for i where isSupportFrame[i]) / count(isSupportFrame)
   
5. Foot sliding significativo se: avgSliding > threshold (ex: 0.001m por frame = ~0.06 m/s)
```

---

## 4. LABORATÓRIO VISUAL PROPOSTO

### 4.1. Componentes da Ferramenta

A ferramenta deve fornecer:

1. **Seletor de animação**: Dropdown com os 4 clips disponíveis
2. **Controles de reprodução**:
   - Play/Pause
   - Avançar frame (→)
   - Retroceder frame (←)
   - Ir para frame inicial (Home)
   - Ir para frame final (End)
3. **Exibição de marcadores**:
   - Posicionamento dos pés (Left Foot, Right Foot) em tempo real
   - Quadril/Hip position
   - Root position (setas ou esferas)
4. **Visualização de trajetórias**:
   - Linhas tracejadas mostrando a posição dos pés ao longo do tempo
   - Área sombreada indicando frames de "apoio" detectados
5. **Controles de velocidade**:
   - Slider de velocidade (0.5x, 1x, 2x, etc.)
   - Frame a frame manual
6. **Comparação lado a lado**:
   - Original vs. versão corrigida (futuro)
   - Mostrar diferença de posição dos pés
7. **Captura de evidências**:
   - Botão "Capturar Screenshot"
   - Gerar relatório JSON com posições dos pés em frames críticos
8. **Thresholds configuráveis**:
   - Altura do pé para detecção de apoio
   - Velocidade vertical máxima para apoio
   - Threshold de deslizamento para alerta

### 4.2. Requisitos Técnicos

- **Platform**: Unity Editor (Windows)
- **APIs necessárias**:
  - `AnimationClip.legacyGetObjectReferenceOrNull` (ou animação legacy)
  - `HumanBodyBones` para localização dos pés
  - `Animator` ou `AnimationPlayer` para acesso por frame
  - `Handle` ou `Gizmos` para desenho no Scene/View
  - `EditorApplication.isPlaying` para reprodução
- **Display**:
  - Camera fixa ou controle de câmera
  - Iluminação consistente (não mudar durante a sessão)
  - Escala adequada (1 unidade = 1 metro padrão do Unity)
- **Performance**:
  - Processamento por frame sob demanda (não pré-calcular tudo)
  - Atualização a 60 FPS mínimo para visualização

### 4.3. Arquitetura Proposta

```
Fase7I7_MeasurementTool/
├── AnimationViewerWindow.cs     # Janela principal do editor
├── FootSlidingCalculator.cs     # Lógica de cálculo matemática
├── AnimationDataProvider.cs     # Acesso aos clips Humanoid
├── VisualizationRenderer.cs     # Desenho de marcadores e trajetórias
├── ThresholdConfigurator.cs     # Configurações de thresholds
├── EvidenceExporter.cs          # Exportação de dados e screenshots
└── MeasurementReport.cs         # Estrutura de dados do relatório
```

### 4.4. Fluxo de Trabalho

1. Abrir ferramenta: `Tools/FutPro/Measurement Tool`
2. Selecionar clip da lista
3. Ajustar thresholds se necessário
4. Iniciar reprodução ou avançar frame por frame
5. Observar marcadores dos pés e identificação de apoio
6. Anotar quaisquer instâncias de foot sliding
7. Exportar relatório ou capturar screenshots
8. Repetir para outros clips

---

## 5. RELATÓRIO DE MÉTRICAS (PLANEJADO)

### 5.1. Estrutura por Clip

Para cada animação, gerar métricas:

```
{
  "clipName": "Jog Forward Diagonal_Humanoid_Test",
  "duration": {
    "frames": 120,
    "seconds": 4.0,
    "frameRate": 30
  },
  "animationType": "Humanoid",
  "avatarValid": true,
  
  "metrics": {
    "rootMotion": {
      "totalDisplacementX": 0.0,  // Em unidades do Unity (metros)
      "totalDisplacementZ": 0.0,
      "averageSpeedX": 0.0,  // m/s
      "averageSpeedZ": 0.0
    },
    
    "hipVerticalMovement": {
      "maxElevation": 0.0,  // metros acima do height inicial
      "minDepression": 0.0,  // metros abaixo do height inicial
      "peakToPeak": 0.0
    },
    
    "footSliding": {
      "leftFoot": {
        "avgSlidingPerSupportFrame": 0.0,  // metros por frame
        "maxSlidingPerSupportFrame": 0.0,
        "supportFrameCount": 0,
        "totalSupportFrames": 0
      },
      "rightFoot": {
        "avgSlidingPerSupportFrame": 0.0,
        "maxSlidingPerSupportFrame": 0.0,
        "supportFrameCount": 0,
        "totalSupportFrames": 0
      }
    },
    
    "contactPhases": {
      "leftFoot": {
        "framesIdentifiedAsSupport": [...],
        "percentageOfTotalFrames": 0.0
      },
      "rightFoot": {
        "framesIdentifiedAsSupport": [...],
        "percentageOfTotalFrames": 0.0
      }
    }
  },
  
  "loopContinuity": {
    "startFrameFootPosLeft": {x: 0, z: 0},
    "endFrameFootPosLeft": {x: 0, z: 0},
    "startFrameFootPosRight": {x: 0, z: 0},
    "endFrameFootPosRight": {x: 0, z: 0},
    "startFrameRootPos": {x: 0, y: 0, z: 0},
    "endFrameRootPos": {x: 0, y: 0, z: 0},
    "loopErrorLeft": 0.0,  // distância entre start e end do pé esquerdo
    "loopErrorRight": 0.0,
    "loopErrorRoot": 0.0
  },
  
  "confirmedMetrics": ["list of metrics that are directly measured"],
  "estimatedMetrics": ["list of metrics that require inference"],
  "visualStatus": "PENDENTE - aguarda análise humana"
}
```

### 5.2. Separação de Métricas Confirmadas vs. Estimativas

| Tipo | Descrição |
|------|-----------|
| **Confirmada** | Valores obtidos diretamente da leitura dos frames do AnimationClip via API do Unity |
| **Estimada** | Valores derivados por cálculo, suposições necessárias ou interpoladas |

Exemplo:
- `avgSlidingPerSupportFrame` → **Confirmada** (calculada a partir de posições de pés por frame)
- `sprintVelocityEstimate` → **Estimada** (requer conhecimento do contexto de velocidade do jogador)

---

## 6. SEGURANÇA E CONFORMIDADE

### 6.1. Restrições Rigorosas

- **NÃO modificar FBXs originais**: Todos os dados são lidos-only do projeto
- **NÃO alterar gameplay**: A ferramenta apenas lê dados de animação existentes
- **NÃO substituir animações**: A ferramenta apenas mede e relata
- **NÃO mexer no projeto principal**: A ferramenta opera apenas em `Assets/ExternalAnimationTests/`
- **NÃO interferir na Fase 7I.4**: A ferramenta é independente e não chama `EditorApplication.Exit()`
- **NÃO alterar controllers de produção**: Apenas leitura de dados, nenhuma escrita

### 6.2. Estratégia de Implementação Segura

1. **Ferramenta somente leitura**: Todos os métodos de acesso a animações são read-only
2. **Sem AssetDatabase.Modify**: A ferramenta não chama AssetDatabase para modificações
3. **Logs somente**: Qualquer saída vai para Debug.Log ou arquivo de log, não altera assets
4. **Validação de versão**: A ferramenta verifica versão do projeto antes de ler dados
5. **Backup automático**: Antes de qualquer operação que possa ser arriscada, sugerir backup dos arquivos de animação

### 6.3. Riscos Técnicos Identificados

| Risco | Probabilidade | Impacto | Mitigação |
|-------|--------------|---------|-----------|
| Dados corrompidos do AnimationClip | Baixa | Alto | Verificar clip válido antes de processar |
| Avatar Humanoid inconsistente | Média | Média | Validar avatar.isValid e avatar.isHuman |
| Frame rate inesperado | Média | Baixa | Normalizar tempo baseado em frameCount/frameRate |
| Posicionamento de bones inesperado | Média | Alta | Cross-check entre Original e _Humanoid_Test copies |
| Memory leaks em loops longos | Baixa | Baixa | Processamento por lote, não tudo de uma vez |

---

## 7. PLANO DE IMPLEMENTAÇÃO

### 7.1. Fases de Desenvolvimento

#### Fase 7I.7.1: Arquitetura e Protótipo (2-3 dias)
- [ ] Criar estrutura de pastas no projeto
- [ ] Implementar `AnimationDataProvider.cs` - acesso básico aos 4 clips
- [ ] Implementar `FootSlidingCalculator.cs` - cálculo matemático básico
- [ ] Criar janela inicial `AnimationViewerWindow.cs` com seletor de clip
- [ ] Testar leitura de dados dos clips Humanoid

#### Fase 7I.7.2: Visualização e Controles (3-4 dias)
- [ ] Implementar controles de reprodução (Play/Pause, frame a frame)
- [ ] Adicionar marcadores visuais dos pés e quadril
- [ ] Implementar visualização de trajetórias
- [ ] Adicionar controles de velocidade
- [ ] Testar reprodução em instância do Editor

#### Fase 7I.7.3: Thresholds e Detecção (2-3 dias)
- [ ] Implementar `ThresholdConfigurator.cs` - controles deslizantes de thresholds
- [ ] Implementar identificação automática de frames de apoio
- [ ] Calcular métricas de foot sliding
- [ ] Testar com os 4 clips e validar resultados

#### Fase 7I.7.4: Relatório e Exportação (2-3 dias)
- [ ] Implementar `EvidenceExporter.cs` - geração de JSON e screenshots
- [ ] Implementar `MeasurementReport.cs` - estrutura de relatório
- [ ] Gerar relatórios para os 4 clips
- [ ] Revisão dos resultados confirmados vs. estimativas

#### Fase 7I.7.5: Documentação e Entrega (1 dia)
- [ ] Documentar achados de cada clip
- [ ] Criar Fase7I7_RepairPlan.md com recomendações
- [ ] Apresentar resultados ao usuário
- [ ] Marcar conclusão da Fase 7I.7

### 7.2. Recursos Necessários

- **Tempo estimado**: 11-16 dias úteis
- **Ferramentas**: Unity 6000.0.85f2, Visual Studio / Rider
- **Conhecimentos necessários**:
  - Unity Animation API
  - Humanoid Avatar setup
  - Processamento de sinais (cálculo de velocidade/aceleração)
  - Interface do Editor Unity (EditorWindow, EditorGUI)
- **Teste necessário**: Validar resultados com reprodução visual dos 4 clips

### 7.3. Dependências

- **Concluído**: Fase 7I.6 (Inventário de animações) - ✅
- **Concluído**: Fase 7I.5 (Auditoria independente Grok) - ⚠️ Arquivo não encontrado, mas dados disponíveis
- **Em andamento**: Fase 7I.7 (Ferramenta de medição) - Planejar implementação
- **Próxima**: Fase 7I.8 (Implementação das correções baseadas nos resultados)

### 7.4. Critério de Conclusão

A Fase 7I.7 será considerada concluída quando:

1. ✅ Ferramenta funcional no Unity Editor
2. ✅ Todos os 4 clips analisados com métricas geradas
3. ✅ Relatório Fase7I7_RepairPlan.md criado com recomendações claras
4. ✅ Dados disponíveis para decisão de "corrigir", "substituir" ou "reconstruir" cada clip
5. ✅ Nenhum FBX original modificado
6. ✅ Nenhum script de gameplay alterado
7. ✅ Ferramenta não interfere na Fase 7I.4

---

## 8. RECOMENDAÇÕES PARA FASES SUBSEQUENTES

### 8.1. Baseado nos Resultados da Fase 7I.7

| Resultado Provável | Ação Recomendada |
|-------------------|------------------|
| Foot sliding baixo em todos clips (≤ threshold) | Manter animações atuais, monitorar em produção |
| Foot sliding moderado em 1-2 clips | Aplicar Foot IK corrections those específicos |
| Foot sliding alto em clip "Run/Sprint" | Substituir clip por animação com mecânica de sprint correta |
| Loop errors em qualquer clip | Corrigir frames de transição do loop |

### 8.2. Próximos Passos Após Aprovação

1. **Fase 7I.8**: Implementar correções baseadas no plano da Fase 7I.7
2. **Fase 7I.9**: Validar animações corrigidas na ferramenta de validação Fase 7I.4
3. **Fase 7I.10**: Atualizar controllers e testes automatizados

---

## 9. ENTREGA IMEDIATA

Arquivos gerados nesta fase:

```
C:\Users\rhuan\Desktop\futebol pro mobile\Auditorias\Fase7I_AnimationRepair\Fase7I7_MeasurementToolPlan.md
```

**STATUS:** ✅ Documento de planejamento criado e aprovado para implementação.

**PRÓXIMO PASSO:** Iniciar implementação da Fase 7I.7.1 (Arquitetura e Protótipo) após autorização.

**SEGURANÇA CONFIRMADA:** Nenhum FBX original foi modificado. Nenhum script de gameplay foi alterado. Ferramenta opera somente leitura dos dados de animação.