# FutPro Mobile — Arquitetura de Gameplay de Partida

Status: planejamento técnico. Não implementado e não integrado ao jogo principal.

## Regra arquitetural

Um núcleo determinístico de intenção, simulação e resultado atende touch, Bluetooth, IA e replay. Adaptadores de entrada convertem comandos em um contrato comum; nenhum adaptador chama diretamente animação, física ou cena.

```text
Touch/Bluetooth/IA -> Input Intent -> Assist Pipeline -> Match Simulation
                                      |                    |
                              Action/Animation        Ball/Contacts
                                      |                    |
                              Presentation + Camera <- Match Events
```

## Módulos

| Módulo | Responsabilidade | Dependências |
|---|---|---|
| Input Adapter | Stick, botões, gestos, Bluetooth, remapeamento | Input System |
| Match Clock | Tick fixo, pausas, tempo de jogo | nenhuma |
| Player Motor | Velocidade, aceleração, giro, colisão | atributos, animação |
| Ball Simulation | Trajetória, quique, contato, curva | física determinística |
| Possession | Dono, disputa, recepção, soltura | player/bola |
| Contact Solver | jogador-jogador, jogador-bola, desarme | volumes e estados |
| Action Resolver | passe, chute, drible, domínio | assistência, atributos |
| Animation Context | pose, transição, evento de contato | Chapter 1 |
| Team AI | apoio, cobertura, pressão, linha | match state |
| Goalkeeper | posicionamento e defesa | trajetória, animação |
| Referee/Rules | faltas, impedimento, laterais, gols, cartões | eventos |
| Camera | acompanhamento, prioridade e limites | match state |
| Telemetry | métricas e replay de testes | todos |

## Input e Bluetooth

O contrato `PlayerCommand` deve conter direção, intensidade, ação desejada, modificadores e timestamp/tick. Touch e Bluetooth usam o mesmo contrato. O Bluetooth deve ser aceito durante partidas sem exigir que menus dependam dele, comportamento compatível com a referência oficial do eFootball ([suporte a controles](https://www.konami.com/efootball/pt-br/page/overview)). Remapeamento, dead zones, haptics e acessibilidade ficam acima dos adaptadores.

## Movimento e animação

Movimento mundial é simulado pelo `PlayerMotor`; Root Motion permanece desativado quando a simulação controla a posição. A velocidade real, direção, contato e intenção alimentam a máquina de animação. Cada ação deve declarar janela de início, contato e recuperação. Nenhuma animação pode criar deslocamento que a simulação não autorizou.

## Bola, posse e contatos

A bola usa estado físico contínuo com trajetória, massa, arrasto, quique e contatos. Posse é uma relação temporária com distância, orientação e janela de controle; não é parentear permanentemente a bola ao jogador. Contatos geram eventos classificados: toque, bloqueio, desarme, falta, rebote e desvio.

## Passes e finalizações

Resolvers recebem intenção e contexto, selecionam alvo e produzem parâmetros físicos. O `BallSimulation` executa a trajetória. Interceptações e erros são consequências da mesma simulação, não resultados pré-escritos. O estado da animação deve confirmar o instante de contato.

## IA

A IA usa percepção, planejamento e controle de movimento. Ofensiva: ocupar espaço, oferecer linha, atacar profundidade e reagir à posse. Defensiva: manter forma, pressionar, cobrir, temporizar e recompor. A IA nunca teleporta; toda correção passa pelo `PlayerMotor` e respeita aceleração, colisão e animação.

## Goleiros

Pipeline: posicionamento base → previsão da trajetória → decisão de sair/ficar → escolha de defesa → contato → recuperação. O goleiro pode falhar por alcance, tempo, postura e pressão. Rebotes permanecem na física e podem ser disputados.

## Arbitragem e regras

`RuleEngine` deve ser independente da apresentação e processar eventos do tick: gol, saída, escanteio, tiro de meta, faltas, vantagem, impedimento, cartões, substituições e reinícios. Cada decisão deve possuir evidência de eventos para replay e depuração.

## Câmera

Prioridade: bola e jogador em ação, com antecipação limitada e amortecimento. A câmera não deve revelar informação proibida nem corrigir a jogada. Perfis de câmera, zoom, altura, tremor e contraste são configuráveis; a referência de acessibilidade do EA inclui opções visuais, contraste e indicadores ([EA FC 27](https://www.ea.com/pt-br/games/ea-sports-fc/fc-27/accessibility)).

## Android

Usar tick fixo e render desacoplado, pooling, colisores simples, LOD, animação culling controlado, jobs apenas após perfilamento e telemetria de CPU/GPU/memória. Meta inicial: 60 FPS em aparelho-alvo médio e degradação controlada para 30 FPS. Determinismo deve ser testado separadamente de otimizações gráficas.

## Dependências e riscos

Dependências críticas: conclusão da Fase 1, contrato de atributos, modelo de colisão, definição de tick, input abstraction e harness de replay. Riscos principais: custo de 22 agentes, sincronização animação-contato, variação de dispositivos, assistência dominante e bugs de regra. Mitigações: cenários pequenos, replay determinístico, métricas e gates de qualidade.

