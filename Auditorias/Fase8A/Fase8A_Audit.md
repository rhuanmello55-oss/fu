# FUTPRO MOBILE — FASE 8A

## Auditoria técnica de física, disputas, defesa e ataque

**Escopo:** somente leitura do projeto principal `unity/FutProMobile`. O sandbox não foi alterado.

**Arquivos auditados:** `Assets/Scripts/FutPro.BallContact.cs`, `FutPro.Match.cs`, `FutPro.Actor.cs` e `FutPro.App.cs`.

## Sumário executivo

O projeto possui uma simulação determinística própria, baseada em estado (`MatchState`) e atualização por passo (`MatchSim.Step`), sem evidência de um Rigidbody como autoridade da bola. Já existem passes diferenciados, chutes com variações de altura e curva, gravidade, atrito, quique, colisão geométrica com postes/travessão e detecção contínua por segmento para contatos. A arquitetura é reaproveitável para mobile.

As principais limitações são: o contato de passe/chute ainda depende de fallback temporal porque não há eventos de animação confirmados; a posse durante condução usa posicionamento cinemático da bola; a recepção é uma resolução determinística de proximidade/segmento com probabilidades, não uma colisão física completa; desarmes não aplicam impulso corporal nem separação; a locomoção visual de campo ainda converge para o estado/clip `Run`; e não há comprovação de execução visual nesta auditoria.

## 1. Física da bola — estado real

`MatchState` mantém posição horizontal, altura, velocidades horizontal/vertical, proprietário, curva, receptor pretendido, fase, placar e tokens de contato. `MatchSim.Step` atualiza ações, jogadores, contatos pendentes e então escolhe `CarryBall` ou `FreeBall`.

### Já implementado no código

- **Passe rasteiro/curto:** velocidades e elevação próprias em `Kick`.
- **Passe longo, em profundidade, elevado e cruzamento:** ramos distintos, com alvo, avanço (`lead`), velocidade e `lift` diferentes.
- **Chute normal, forte, colocado, folha seca e cavadinha:** ramos distintos; curva e elevação são gravadas no estado.
- **Curva:** aceleração lateral decrescente em `FreeBall`, via `ballCurve`.
- **Gravidade/atrito/quique:** integração de `ballY/ballVy`, gravidade, drag no chão e no ar e quique limitado.
- **Postes/travessão:** `HitPosts` faz teste geométrico e reflexão/redução de velocidade.
- **Contato contínuo:** `ResolveBallContact` usa o segmento da posição anterior à atual, evitando parte do tunneling.
- **Goleiros:** captura/parry e reposição são tratados por caminhos específicos, inclusive contato pendente de `reposicao`.

### Parcial ou não verificado

- **Contato de pé sincronizado com animação:** parcial. `BallContactDefinitions` deixa `NormalizedTime=-1` e `Confirmed=false`; o fallback dispara por limiar temporal. Não há confirmação de Animation Events nos clips.
- **Recepção/domínio:** implementada como resolução determinística com altura, velocidade, raio, receptor pretendido e chance baseada em atributos; não é uma colisão física de membros.
- **Interceptação:** existe como tentativa de contato em `ResolveBallContact`, mas não foi validada visualmente nesta auditoria.
- **Rebotes:** existem em falhas de contato e colisões com estruturas; comportamento de jogo real não foi executado aqui.
- **Disputa aérea/cabeceio:** há estado/ação `cabeceio` e limiares de altura, mas não foi validado em runtime.
- **Curva/finalizações:** o vetor de trajetória existe, porém intensidade, leitura de curva e resposta visual não foram calibradas em dispositivo.

## 2. Fluxo da bola

`App` traduz o comando de UI para `Kick(kind)` → `MatchSim.Kick` calcula alvo/potência/elevação/curva → `BeginPendingKick` registra ação individual e contato pendente → `PollBallContact` no `Actor` tenta confirmar o contato (ou usa fallback) → a bola passa a `FreeBall` → integração de velocidade/gravidade/curva → `HitPosts` e limites → `ResolveBallContact` escolhe captura, posse, domínio, desvio ou rebote.

Quando há posse, `CarryBall` posiciona a bola à frente do proprietário e verifica rivais próximos para `TryTackle`. Isso é deliberadamente cinemático e não deve ser duplicado por Rigidbody sem uma decisão arquitetural explícita.

## 3. Disputas físicas entre jogadores

**Encontrado:** `TryTackle` usa distância, atributos de defesa/drible, bônus de carrinho e sorte; em sucesso troca o proprietário. Não há massa, impulso, torque, deslocamento de separação ou estado de desequilíbrio corporal.

**Necessário:** um módulo de resolução determinística de contato, separado da animação, com cápsulas simplificadas, impulso limitado, prioridade de posse, cooldown e recuperação. A animação deve refletir o resultado (jockey, contato, stumble, tackle), nunca decidir sozinha o vencedor. Disputas aéreas devem usar janela de salto, alcance e direção da bola, com desempate por atributos e momento.

## 4. Defesa e ataque

`Drive` e `Think` já possuem controle do jogador, sprint, posições-base, pressão do jogador mais próximo, passes e chutes simples da IA. Isso é uma base, não uma IA tática completa.

**Ausente/parcial:** jockey contextual, contenção, fechamento de linhas, marcação por zona, cobertura, corrida curva, ultrapassagem, ataque ao espaço, desmarcação coordenada, reação à linha defensiva e recuperação após bote. O risco atual é vários agentes convergirem para a bola ou retornarem abruptamente à posição-base.

## 5. Domínio e proteção

Há estados de `receive`, `controle`, `cabeceio` e `dribble`, e a resolução considera altura/velocidade. Não foi encontrada, nesta leitura, uma cadeia comprovada e separada para peito, coxa, sola, parte interna, primeiro toque orientado, amortecimento, proteção corporal e giro. Devem ser tratados como classificadores/ações distintos somente após clips e janelas de contato confirmados.

## 6. Finalizações e cabeceios

O cálculo da trajetória já diferencia potência, elevação e curva. A animação corporal e o contato físico ainda estão desacoplados por fallback temporal. Voleio, primeira finalização, chapada e cabeceio direcionado não podem ser considerados completos apenas pela existência de `kind`; precisam de regras de seleção, contato e testes visuais.

## 7. Goleiros

Existem caminhos de posicionamento, captura/parry e reposição. Mergulhos, defesas rasteiras/aéreas, recuperação no chão e escolha contextual de técnica não foram comprovados em execução. Devem reutilizar a mesma bola autoritativa e o mesmo sistema de contato, com volumes/alcances específicos.

## 8. Arquitetura e desempenho para 22 jogadores

Recomenda-se manter `MatchState` como autoridade, usar consultas espaciais simples (grade/células ou broad-phase por distância), limitar resolução detalhada aos jogadores próximos da bola e separar: (1) integração da bola, (2) resolução de contato, (3) decisão tática, (4) apresentação/animação. `Animator.applyRootMotion=false` já evita dupla movimentação. Evitar 22 Rigidbody dinâmicos; usar volumes determinísticos e eventos de contato com cooldown.

## 9. Princípios públicos de referência

As notas públicas da EA descrevem princípios que podem ser adaptados sem copiar código: resposta/controle contextual, personalização por atributos/PlayStyles e movimentação coletiva orientada por papéis táticos. O FC 24 cita Precision Pass, Effort Dribble, Controlled Sprint, PlayStyles e dados de movimento real ([EA FC 24 Gameplay Deep Dive](https://www.ea.com/en-gb/games/ea-sports-fc/pitch-notes/news/fc-24-gameplay-deepdive)). O FC 25 descreve FC IQ, Player Roles, movimento coletivo mais realista e passes influenciados pelos atributos ([EA FC 25 Gameplay Deep Dive](https://www.ea.com/games/ea-sports-fc/fc-25/news/pitch-notes-fc-25-gameplay-deep-dive)). São referências de princípios, não evidência de equivalência técnica.

## 10. Matriz de estado

| Área | Situação | Evidência | Validação pendente |
|---|---|---|---|
| Bola/gravidade/drag/quique | Implementado | `FreeBall` | teste visual e métricas |
| Passes variados | Implementado no cálculo | `Kick` | trajetória e recepção em runtime |
| Chutes variados | Parcialmente implementado | ramos de `Kick` | contato, curva e goleiro |
| Postes/travessão | Implementado geometricamente | `HitPosts` | casos extremos |
| Contato contínuo | Implementado | segmento em `ResolveBallContact` | tunneling em alta velocidade |
| Eventos de animação | Não confirmado | tokens sem `Confirmed` | inspeção de clips |
| Recepção/domínio | Parcial | resolução por limiares/probabilidade | avaliação por tipo |
| Disputa corporal | Não desenvolvido | `TryTackle` só troca posse | módulo de contato |
| IA defensiva/ofensiva | Parcial | `Think`, formação/pressão | testes coletivos |
| Cabeceio | Parcial | estado e limiar de altura | salto/direção |
| Goleiro | Parcial | catch/parry/reposição | mergulhos/recuperação |

## 11. Roadmap recomendado

1. **Fase A — Instrumentação:** testes determinísticos de bola, replay do estado, métricas e logs; sem alterar a autoridade.
2. **Fase B — Contato de ação:** confirmar janelas de passe/chute/cabeceio/reposição por clip ou marcador seguro; remover fallback apenas por ação, com compatibilidade.
3. **Fase C — Domínio:** classificador de recepção (rasteira, aérea, peito, coxa, sola, interno) e testes de limites.
4. **Fase D — Disputa corporal:** volumes, separação, impulso limitado, desequilíbrio e recuperação; testes de invariantes.
5. **Fase E — Defesa:** jockey, contenção, cobertura, marcação e decisão de bote.
6. **Fase F — Ataque:** desmarcação, corridas ao espaço, apoio, ultrapassagem e transições.
7. **Fase G — Goleiro/cabeceio:** posicionamento, defesas, quedas, saltos e reposições contextualizadas.
8. **Fase H — Otimização Android:** profiling com 22 jogadores, broad-phase, LOD de decisão e testes em aparelhos reais.

Cada fase deve ter testes unitários de transição, testes determinísticos da simulação, cenários de 22 jogadores e inspeção visual separada. A integração de novos clips deve ocorrer somente depois da validação no sandbox.

## Limitações desta auditoria

Foi uma inspeção estática e de leitura. Não houve Play Mode, teste visual, build Android, medição de FPS ou confirmação de comportamento em aparelho. Portanto, nenhuma funcionalidade foi declarada aprovada em runtime.
