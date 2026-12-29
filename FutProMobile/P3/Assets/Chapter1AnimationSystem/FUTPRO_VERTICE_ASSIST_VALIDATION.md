# Vértice Assist — Plano de Validação

Status: plano; nenhum teste executado. A matriz abaixo integra os 24 testes de gameplay do planejamento existente.

## Registro comum

Cada caso deve registrar build, aparelho, dispositivo de entrada, perfil, 19 configurações, seed, atributos, input por tick, resultado, `AssistTrace`, replay e captura visual. Executar 30 repetições para regressão e 300 quando o resultado for estatístico.

| ID | Validação | Perfis/configurações | Evidência |
|---|---|---|---|
| PAS-01 | Passe curto sem pressão | 4 perfis; 1–3 | erro final e alvo |
| PAS-02 | Passe longo sob pressão | 4 perfis; 1–3 | alcance, direção e interceptação |
| PAS-03 | Passe em profundidade | 4 perfis; 2,4 | lead distance e linha |
| PAS-04 | Cruzamento | 4 perfis; 5 | zona de queda |
| DOM-01 | Domínio rasteiro frontal | 4 perfis; 9,11 | separação bola-pé |
| DOM-02 | Controle aéreo | 4 perfis; 10,11 | ponto de contato e queda |
| DOM-03 | Domínio sob pressão | 4 perfis; 9–11,14 | perda e primeiro toque |
| DRB-01 | Mudança de direção com bola | 4 perfis; 12,13 | raio, velocidade e animação |
| DRB-02 | Proteção corporal | 4 perfis; 12–14 | colisão e distância |
| SHO-01 | Chute normal sem pressão | 4 perfis; 6,7 | direção e força |
| SHO-02 | Chute colocado/potente | 4 perfis; 6–8 | curva, velocidade e tipo |
| SHO-03 | Finalização de primeira/cabeceio | 4 perfis; 8 | frame de contato |
| DEF-01 | Troca automática | 4 perfis; 15 | tempo, alvo e cancelamento |
| DEF-02 | Interceptação | 4 perfis; 16 | alcance e orientação |
| DEF-03 | Desarme | 4 perfis; 16–17 | janela, falta e contato |
| GK-01 | Chute próximo | 4 perfis; 19 | reação e posicionamento |
| GK-02 | Chute difícil | 4 perfis; 19 | alcance, rebote e gol |
| GK-03 | Encaixe/rebote | 4 perfis; 19 | retenção e segunda bola |
| MOV-01 | Aceleração/parada | 4 perfis; 13 | tempo, overshoot e pés |
| MOV-02 | Mudança de direção sem bola | 4 perfis; 13, animação P0 | giro e transição |
| AST-01 | Mesmo input nos 4 perfis | todos | ordenação de correção/sucesso |
| AST-02 | Alvo bloqueado | 1–5,15–18 | seleção, recusa e trace |
| ATTR-01 | Passe alto vs baixo | PAS-01..04 | tamanho do efeito |
| ATTR-02 | Velocidade/equilíbrio | DOM/DRB/MOV | aceleração e controle |

## Critérios de equilíbrio

- Assistido pode apresentar maior consistência, mas nunca resultado fisicamente impossível.
- Semiautomático deve preservar a direção principal do jogador.
- Manual não pode receber correções ocultas.
- Personalizado deve reproduzir exatamente sua configuração no replay.
- A diferença entre atletas deve aparecer em dispersão, tempo, controle, alcance e recuperação, não como estados binários.
- Nenhum teste pode passar se houver teleporte, interpenetração, bola mudando de posição sem contato ou animação incompatível.

## Touchscreen e Bluetooth

Repetir PAS, DOM, DRB, SHO e MOV com touch e Bluetooth quando o aparelho suportar ambos. Registrar latência, perda de input, dead zone, resolução direcional e disponibilidade real do controle. Se o dispositivo não oferecer Bluetooth, marcar `N/A`, não inferir compatibilidade. Os resultados devem ser comparados pelo `PlayerCommand` normalizado, não pelo dispositivo bruto.

## Gates

1. Nenhuma integração antes da aprovação da Fase 1 de animações P0.
2. Nenhum resolver pode executar ação sem `AnimationContext` compatível.
3. Todos os testes determinísticos precisam de replay reproduzível.
4. Testes probabilísticos devem apresentar distribuição e intervalo, não apenas uma média.
5. A validação Android deve incluir CPU, GPU, memória, FPS e latência de input.

## Dependências das animações P0

| Animação P0 | Sistemas dependentes | Testes bloqueados |
|---|---|---|
| Walk Forward | PlayerMotor, seleção de velocidade, domínio | MOV-01/02, DOM-01 |
| Run Forward | PlayerMotor, passe em profundidade, câmera | PAS-03, MOV-01 |
| Sprint Forward | PlayerMotor, aceleração, transição de pressão | PAS-03, MOV-01/02 |
| Start Running | PlayerMotor e transição de posse | MOV-01 |
| Stop Running | PlayerMotor, recepção e finalização | DOM-03, MOV-01 |
| Acceleration | Drible, passe em profundidade, IA ofensiva | PAS-03, DRB-01, MOV-01 |
| Deceleration | Domínio, marcação e parada defensiva | DOM-03, DEF-01, MOV-01 |
| Strafe Left/Right | Marcação, interceptação, goleiro e câmera | DEF-01/02, GK-01, MOV-02 |
| Backpedal | Linha defensiva e cobertura | DEF-01/02, AI-02 |
| Turn Left/Right | Direção, marcação e troca de alvo | DRB-01, DEF-02, MOV-02 |
| Direction Change | Drible, perseguição e IA | DRB-01, AI-01/02, MOV-02 |
| Low Goalkeeper Save | GoalkeeperResolver, física, rebote | GK-01/02/03 |
| Goalkeeper Recovery After Dive | recuperação do goleiro e segunda bola | GK-02/03 |

## Resultado de aprovação

O Vértice Assist só pode avançar quando os 24 casos relevantes passarem nos quatro perfis, nos dispositivos disponíveis, com animação P0 aprovada, replay reproduzível, telemetria completa e sem violação física. A compilação sozinha não é evidência de qualidade de gameplay.

