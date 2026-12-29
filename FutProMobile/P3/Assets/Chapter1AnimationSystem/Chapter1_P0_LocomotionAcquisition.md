# FutPro Mobile — Fase 1 — Lote P0 de Locomoção

## Resumo executivo

O lote P0 deve completar a locomoção básica sem duplicar os assets existentes. Dos 16 FBXs auditados, `Strike Foward Jog.fbx` é o único clip principal adequado para deslocamento contínuo para frente; ele cobre jog e está sendo reutilizado provisoriamente como run. `Soccer Idle.fbx` cobre idle, mas não é locomoção. Walk, run dedicado, sprint, aceleração, desaceleração, start, stop e direction change precisam ser produzidos ou adquiridos. Strafe e backward existem apenas como testes externos Humanoid e não devem ser promovidos automaticamente para produção.

Ordem de execução:

1. Walk, run natural e sprint.
2. Start, stop, aceleração e desaceleração.
3. Strafe esquerdo/direito e backward.
4. Turn left/right e direction change.
5. Validação visual de transições e foot planting no laboratório.

Nenhum asset deve ser integrado ao jogo principal antes de passar pelo inventário e pelos critérios de aprovação deste documento.

## Estado atual confirmado

| Movimento | Clip existente | Decisão |
|---|---|---|
| Idle | `Assets/Game/Animations/Players/Soccer Idle.fbx` | Adequado; não adquirir outro idle para este lote |
| Jog para frente | `Assets/Game/Animations/Players/Strike Foward Jog.fbx` | Adequado como jog; preservar |
| Run natural | `Strike Foward Jog.fbx` | Apenas substituto provisório; adquirir run dedicado |
| Walk | Nenhum | Adquirir/produzir |
| Sprint | Nenhum no conjunto principal | Adquirir/produzir |
| Start running | Nenhum | Adquirir/produzir |
| Stop running | Nenhum | Adquirir/produzir |
| Aceleração | Nenhum | Adquirir/produzir |
| Desaceleração | Nenhum | Adquirir/produzir |
| Strafe direita | `Assets/ExternalAnimationTests/Jog Strafe Right.fbx` | Teste externo; não promover sem revisão de licença, rig e qualidade |
| Strafe esquerda | Nenhum | Adquirir/produzir; espelhamento só após validação |
| Backward | `Assets/ExternalAnimationTests/Jog Backward Diagonal.fbx` | Teste externo diagonal; não é backward direto de produção |
| Turn left/right | Nenhum | Adquirir/produzir |
| Direction change | Nenhum | Adquirir/produzir |

Os quatro clips externos de locomoção (`Jog Forward Diagonal_Humanoid_Test`, `Run_sprint_Humanoid_Test`, `Jog Strafe Right_Humanoid_Test`, `Jog Backward Diagonal_Humanoid_Test`) têm Avatar Humanoid válido, mas os relatórios existentes deixam foot sliding, alinhamento lateral, direção e qualidade visual detalhada como pendentes. Eles são referências/testes, não substitutos aprovados.

## Lote P0 — especificação por movimento

| ID | Movimento | Arquivo de destino sugerido | Rig | Duração | Loop | Requisitos de produção |
|---|---|---|---|---:|---|---|
| LOC-P0-01 | Walk forward | `Player_Walk_Forward.fbx` | Player Humanoid | 0.90–1.20 s | Sim | Ciclo fechado, passada natural, velocidade baixa sem foot sliding |
| LOC-P0-02 | Run forward | `Player_Run_Forward.fbx` | Player Humanoid | 0.70–1.00 s | Sim | Run claramente mais rápido que jog; mesma postura-base do walk |
| LOC-P0-03 | Sprint forward | `Player_Sprint_Forward.fbx` | Player Humanoid | 0.60–0.90 s | Sim | Inclinação e amplitude maiores; ciclo estável em velocidade alta |
| LOC-P0-04 | Start running | `Player_Run_Start.fbx` | Player Humanoid | 0.35–0.70 s | Não | Começa em idle/jog e termina na pose de contato do run |
| LOC-P0-05 | Stop running | `Player_Run_Stop.fbx` | Player Humanoid | 0.35–0.70 s | Não | Freia sem salto de quadril; termina em idle estável |
| LOC-P0-06 | Acceleration | `Player_Run_Acceleration.fbx` | Player Humanoid | 0.45–0.80 s | Não | Aumenta amplitude/frequência de forma progressiva; combina com run |
| LOC-P0-07 | Deceleration | `Player_Run_Deceleration.fbx` | Player Humanoid | 0.45–0.80 s | Não | Reduz velocidade sem deslizar; combina com stop e idle |
| LOC-P0-08 | Strafe right | `Player_Strafe_Right.fbx` | Player Humanoid | 0.70–1.00 s | Sim | Corpo orientado ao gameplay; deslocamento lateral real, não diagonal disfarçado |
| LOC-P0-09 | Strafe left | `Player_Strafe_Left.fbx` | Player Humanoid | 0.70–1.00 s | Sim | Paridade de passada com direita; espelho só se pés e quadril permanecerem naturais |
| LOC-P0-10 | Backward | `Player_Backward.fbx` | Player Humanoid | 0.80–1.10 s | Sim | Recuo direto; não usar diagonal como se fosse backward |
| LOC-P0-11 | Turn left | `Player_Turn_Left.fbx` | Player Humanoid | 0.35–0.65 s | Não | Apoio claro, rotação controlada e pose final reutilizável |
| LOC-P0-12 | Turn right | `Player_Turn_Right.fbx` | Player Humanoid | 0.35–0.65 s | Não | Simetria funcional com turn left |
| LOC-P0-13 | Direction change | `Player_Direction_Change.fbx` | Player Humanoid | 0.45–0.80 s | Não | Versão de 45°/90° ou família de clips; entrada e saída definidas |

Os nomes acima são requisitos de entrega, não nomes de assets existentes. Não criar arquivos com esses nomes até que o clip seja realmente produzido ou adquirido com autorização.

## Requisitos técnicos comuns

### Rig e escala

- FBX com rig Humanoid compatível com o Avatar do `Player.prefab`.
- Avatar válido e `isHuman=True` no Unity 6000.7.1f1.
- Mesma orientação frontal, unidade e escala do jogador atual.
- Altura e proporções coerentes com `Soccer Idle.fbx` e `Strike Foward Jog.fbx`.
- Sem dependência de um segundo personagem, objeto de captura ou esqueleto não exportado.

### Root e deslocamento

- A simulação continuará controlando a posição mundial; o lote deve ser exportado in-place para locomotion.
- Documentar qualquer deslocamento original de root no relatório de importação.
- Não aplicar Root Motion automaticamente para compensar um clip mal exportado.
- A distância percorrida pela pose deve corresponder à velocidade pretendida sem exigir que os pés deslizem sobre o chão.

### Loop e transições

- Walk, run, sprint, strafe e backward: loop fechado no primeiro/último apoio.
- Start, stop, aceleração, desaceleração, turns e direction change: one-shot.
- Start deve terminar numa pose que possa cruzar para o ciclo correspondente.
- Stop e desaceleração devem terminar em idle sem salto de quadril ou rotação abrupta.
- Todos os one-shots devem ter início e fim compatíveis com crossfade de aproximadamente 0.10–0.15 s, sem depender de reinício repetido.

### FPS e importação

- 30 FPS é suficiente para o perfil mobile atual; 60 FPS é aceitável se necessário para contato e frenagem, desde que o lote seja consistente.
- Resampling e compressão devem ser avaliados junto ao clip, não ajustados para esconder foot sliding.
- Sem Animation Events neste primeiro lote; os tempos de apoio e transição devem ser registrados no relatório técnico para futura ponte de eventos.

## Opções de aquisição e produção

### Opção A — produção original encomendada

Recomendada para os clips P0 críticos. Solicitar captura/produção específica para futebol, com entrega dos 13 movimentos da tabela, revisão por movimento e cessão/licença comercial explícita para FutPro Mobile. O fornecedor deve entregar FBX, rig/Avatar compatível, vídeo ou preview, FPS, escala, orientação, loop flag e declaração de direitos.

### Opção B — biblioteca comercial devidamente licenciada

Pode acelerar walk/run/sprint/strafe/backward, mas cada asset deve ser verificado quanto a licença comercial, redistribuição em jogo mobile, rig Humanoid, política de retarget e ausência de restrições de uso. Não adquirir ou baixar nada sem autorização. O nome do pacote não é evidência de qualidade ou licença.

### Opção C — captura própria/original

Adequada para start/stop, aceleração, desaceleração e direction change, que dependem muito do estilo do jogador. A captura deve ser limpa, editada para ciclos e exportada no mesmo rig Humanoid do jogador de produção.

### Opção D — uso controlado de referências existentes

Os clips em `Assets/ExternalAnimationTests` podem continuar no laboratório como referência técnica. Eles não devem ser promovidos para gameplay ou redistribuição sem confirmação de licença, qualidade visual e revisão de direção/foot planting.

## Critérios de aprovação no laboratório

Cada candidato deve ser testado individualmente no `Chapter1_AnimationLab` e registrado como aprovado, ajustar ou rejeitado:

1. Avatar Humanoid válido e compatível com `Player.prefab`.
2. Pose inicial e final corretas para a transição planejada.
3. Loop sem salto perceptível de quadril, root ou apoio.
4. Pés plantados durante apoio, sem foot sliding excessivo.
5. Direção corporal coerente com o vetor de movimento.
6. Velocidade visual coerente com a velocidade de simulação.
7. Sem travamento, espontaneidade, pose quebrada ou reinício indevido.
8. Start/stop e turns combinam com idle e com o ciclo de locomoção correspondente.
9. Comparação lado a lado com `Soccer Idle.fbx` e `Strike Foward Jog.fbx` para escala/postura.
10. Licença e origem documentadas antes de qualquer integração.

## Saída esperada do primeiro lote

- 13 entregas de locomoção avaliadas, ou uma justificativa documentada para cada item ainda ausente.
- Inventário Unity atualizado somente depois da autorização de importação.
- Registro de FPS, duração, loop, Avatar, root motion e resultado visual por clip.
- Nenhuma alteração nos 16 FBXs atuais.
- Nenhuma alteração no controller ou gameplay até aprovação explícita do lote.

## Decisão atual

Manter `Soccer Idle.fbx` e `Strike Foward Jog.fbx` como base existente. Não duplicar `Strike Foward Jog` para fabricar walk, run e sprint. Não promover os testes externos de strafe/backward sem validação e licença. Iniciar aquisição/produção por `Player_Walk_Forward.fbx`, `Player_Run_Forward.fbx`, `Player_Sprint_Forward.fbx`, `Player_Run_Start.fbx` e `Player_Run_Stop.fbx`; depois completar aceleração/desaceleração e locomoção direcional.
