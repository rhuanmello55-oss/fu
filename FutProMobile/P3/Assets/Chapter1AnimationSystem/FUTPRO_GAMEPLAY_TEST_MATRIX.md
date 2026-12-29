# FutPro Mobile — Matriz de Testes de Gameplay

Status: plano de validação. Nenhum teste executado nesta etapa.

## Convenções

Cada caso deve registrar build, aparelho, seed, perfil de assistência, atributos, input, tick, resultado esperado, replay e métricas. Regressão exige 30 repetições por cenário; testes estatísticos usam 300 repetições quando o resultado for probabilístico.

| ID | Área | Cenário | Métrica | Critério inicial |
|---|---|---|---|---|
| PAS-01 | Passe | curto sem pressão | erro final, alvo | 90% dentro do corredor assistido |
| PAS-02 | Passe | longo com pressão | alcance e direção | distribuição coerente com passe/pressão |
| PAS-03 | Passe | profundidade para corrida | lead distance, interceptação | sem alvo impossível ou teleporte |
| PAS-04 | Passe | cruzamento | zona de queda | trajetória reproduzível |
| DOM-01 | Domínio | rasteiro frontal | separação bola-pé | contato sem atravessar corpo |
| DOM-02 | Domínio | bola aérea | tempo e altura | recepção ou erro explicável |
| DOM-03 | Domínio | sob pressão | perda e primeiro toque | pressão reduz controle sem script fixo |
| DRB-01 | Drible | mudança de direção | raio, velocidade | aceleração e giro naturais |
| DRB-02 | Drible | proteção | distância do marcador | sem interpenetração |
| SHO-01 | Chute | normal sem pressão | direção/força | erro conforme atributos |
| SHO-02 | Chute | colocado/potente | curva, velocidade | tipos distinguíveis |
| SHO-03 | Chute | primeira/cabeceio | janela de contato | animação corresponde ao contato |
| DEF-01 | Defesa | troca automática | tempo e alvo | previsível, sem troca excessiva |
| DEF-02 | Defesa | interceptação | alcance e orientação | resultado depende da trajetória |
| DEF-03 | Defesa | desarme | janela e falta | sem atravessar ou roubar à distância |
| GK-01 | Goleiro | chute próximo | reação e posicionamento | taxa ajustada por distância |
| GK-02 | Goleiro | chute difícil | alcance e rebote | não defender tudo |
| GK-03 | Goleiro | encaixe/rebote | retenção/segunda bola | física mantém disputa |
| MOV-01 | Movimento | aceleração/parada | tempo, overshoot | sem foot sliding visível |
| MOV-02 | Movimento | mudança de direção | giro e transição | pose e deslocamento coerentes |
| AST-01 | Assistência | mesmo input em 4 perfis | correção, sucesso | diferença mensurável e ordenada |
| AST-02 | Assistência | alvo bloqueado | seleção e transparência | motivo rastreável |
| ATTR-01 | Atributos | passe alto vs baixo | erro e consistência | diferenças reais, não binárias |
| ATTR-02 | Atributos | velocidade/equilíbrio | aceleração e domínio | efeito reproduzível |
| AI-01 | IA | apoio ofensivo | distância e linha | sem teleporte |
| AI-02 | IA | cobertura defensiva | forma e recomposição | limites físicos respeitados |
| PERF-01 | Android | 22 jogadores | FPS, CPU, memória | dentro da meta do aparelho |
| PERF-02 | Android | input contínuo | latência | sem perda de comando |
| NET-01 | Replay | mesma seed/input | divergência por tick | zero divergência no modo determinístico |

## Testes de perfis

Para cada cenário PAS/DOM/SHO/DEF, executar Assistido, Semiautomático, Manual e Personalizado com configurações extremas e intermediárias. Comparar: taxa de sucesso, correção angular, correção de força, tempo até ação, escolhas de alvo e satisfação em teste humano. Assistido não deve produzir resultados impossíveis; Manual não deve ser punido por correções ocultas.

## Testes de animação e contato

Validar pose de preparação, frame de contato, continuidade, pés, orientação corporal e recuperação. Falhar o caso quando a ação física não corresponde à animação, quando a bola muda de posição sem contato válido ou quando o jogador atravessa um colisor.

## Testes de equilíbrio

Usar jogadores sintéticos com atributos isolados e grupos de controle. Alterar uma variável por vez, depois testar combinações. Reportar tamanho do efeito, intervalo e casos em que o atributo não produz diferença observável.

## Evidência e gates

Um recurso só avança quando: passa os testes determinísticos, possui replay reproduzível, não gera teleporte, respeita o perfil de assistência, mantém animação coerente e cumpre orçamento de desempenho. Testes visuais devem incluir gravação ou captura; compilação isolada não valida gameplay.

