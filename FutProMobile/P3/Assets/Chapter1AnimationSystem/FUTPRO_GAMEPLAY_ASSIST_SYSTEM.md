# FutPro Mobile — Sistema de Assistências de Gameplay

Status: planejamento conceitual. Nenhum sistema foi integrado.

## Princípios

O jogador sempre fornece a intenção; a assistência apenas interpreta entrada, contexto e atributos dentro de limites mensuráveis. Nenhuma assistência pode teleportar um jogador, inverter uma ação já iniciada ou ignorar colisões.

As referências oficiais demonstram valor em filtros de acessibilidade, configurações de assistência, indicadores visuais e treinamento ([EA FC 27](https://www.ea.com/pt-br/games/ea-sports-fc/fc-27/accessibility)), além de controles responsivos, troca de formação durante a partida e seleção contextual de ações ([EA FC Mobile](https://www.ea.com/games/ea-sports-fc/fc-mobile)). O eFootball documenta seleção contextual de alvos, alteração situacional do tipo de passe, assistência defensiva e suporte a controle Bluetooth em partidas ([eFootball](https://www.konami.com/efootball/pt-br/page/overview)).

## Perfis

| Perfil | Intenção assistida | Limite de correção | Uso recomendado |
|---|---|---|---|
| Assistido | Direção, alvo, força e ação contextual | Alto, sempre limitado por tempo, ângulo e ocupação | Iniciantes e acessibilidade |
| Semiautomático | Alvo e pequenas correções de força | Médio; direção principal vem do jogador | Padrão recomendado |
| Manual | Direção, força e alvo sob controle direto | Mínimo; apenas validações físicas | Jogadores avançados |
| Personalizado | Cada eixo configurável | Definido por opção | Treino, acessibilidade e preferências |

Cada perfil deve expor claramente: assistência de passe, chute, domínio, drible, defesa, troca de jogador e goleiro. As configurações são dados, não ramificações específicas do touch.

## Domínio e recepção

`ReceptionResolver` recebe velocidade da bola, direção, altura, pé disponível, pressão, atributos de controle e intenção do jogador. Ele escolhe uma pose/ação contextual — recepção rasteira, aérea, amortecimento ou proteção — e calcula o primeiro toque dentro de um cone e uma distância máximos.

- Passes rasteiros: amortecimento proporcional à velocidade e ao ângulo de chegada.
- Bolas aéreas: previsão do ponto de queda, tempo de preparação e controle vertical.
- Pressão: janela de recepção menor e maior chance de toque afastado, conforme equilíbrio, controle e reação.
- Direção do primeiro toque: preferência do input, espaço livre e orientação corporal; nunca reposicionamento instantâneo.

## Passe

`PassResolver` separa intenção de execução. Seleciona alvos elegíveis por distância, linha de passe, pressão, velocidade e corrida do companheiro. O cálculo de força combina distância desejada, velocidade do receptor, atributo de passe e perfil de assistência.

Tipos: curto, longo, profundidade, aéreo e cruzamento. A assistência pode sugerir alvo e ajustar a força, mas a bola continua sujeita à física, interceptação e erro do atleta. Passe em profundidade usa lead distance limitado pela velocidade e pela orientação do receptor.

## Finalização

`ShotResolver` recebe tipo solicitado, orientação, distância, perna dominante, equilíbrio, técnica, potência, pressão e posição do goleiro. Chute normal, colocado, potente, primeira, cabeceio e variantes aéreas compartilham uma saída física, mas têm envelopes próprios de força, elevação, curva e tempo de contato.

A assistência corrige apenas dentro do cone definido pelo perfil. Pressão, postura e animação de contato reduzem precisão e potência; atributos não devem apenas alterar UI, mas distribuição estatística de resultado. A animação escolhida deve confirmar o tipo de finalização realmente aplicado.

## Drible e proteção

O controle da bola usa distância relativa ao pé, velocidade do jogador, direção de input e estado de contato. Toques curtos reduzem separação em baixa velocidade; aceleração com bola aumenta risco de toque longo. Mudança de direção respeita raio de giro, apoio e animação disponível. Proteção corporal usa orientação, força e posição do oponente, sem atravessar colisores.

## Defesa

Troca automática usa distância à bola, ameaça, linha defensiva e direção da jogada. A troca deve ser previsível e permitir confirmação manual. Marcação, interceptação e desarme são ações com janela temporal, alcance, orientação e atributos; não são correções instantâneas.

O afastamento automático só pode ocorrer em ameaça classificada, com ação de clearance física, animação compatível e direção segura calculada. Deve existir telemetria da razão da assistência.

## Goleiro

O goleiro combina posicionamento geométrico, antecipação, reflexos, alcance, altura, encaixe e rebote. O sistema primeiro calcula a trajetória física, depois escolhe a família de defesa e finalmente solicita a animação. O resultado pode ser encaixe, desvio, rebote ou gol; nunca uma defesa garantida por assistência.

## Contrato comum

Todos os resolvers retornam `ActionIntent`, `TargetSelection`, `ExecutionWindow` e `AssistTrace`. A camada de input só produz intenção; o núcleo decide o resultado. `AssistTrace` registra alvo, correção, atributo usado, limite aplicado e motivo para depuração e testes.

## Riscos

- Assistência excessiva remove habilidade: medir taxa de correção e sucesso por perfil.
- Seleção de alvo imprevisível: mostrar alvo opcional no treino e registrar o ranking.
- Ação e animação divergentes: bloquear execução até existir pose compatível.
- Física ignorada: nenhum resolver pode escrever posição mundial da bola fora do solver físico.

