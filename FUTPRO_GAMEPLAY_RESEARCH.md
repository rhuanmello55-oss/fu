# FUTPRO GAMEPLAY RESEARCH

**Documento:** pesquisa independente de jogabilidade, controles e assistências  
**Produto:** FutPro Mobile  
**Data da pesquisa:** 29 de dezembro de 2026  
**Escopo:** EA SPORTS FC (console/PC), EA SPORTS FC Mobile, eFootball (console/PC), eFootball Mobile  
**Status:** pesquisa e proposta. Nenhum código, arquivo ou projeto Unity foi alterado.

Este relatório usa as referências para construir uma identidade própria do FutPro. Não copia sistemas, nomes de comandos, PlayStyles, Smart Assist, layouts ou algoritmos proprietários.

---

## 0. Método e confiabilidade

### 0.1 Versões de referência

| Jogo | Versão usada como referência atual | Plataforma |
|---|---|---|
| EA SPORTS FC | FC 27, lançamento a partir de 18 set 2026; notas de 29 jul e 30 set 2026 | Console / PC |
| EA SPORTS FC Mobile | Temporada FC Mobile 27, update de 24 set 2026 | iOS / Android |
| eFootball | v6.2.0, 3 dez 2026; temporada v6.0.0, 13 ago 2026 | Console / PC / mobile, conforme a nota |
| eFootball Mobile | Mesma linha v6.x; controles touch documentados em manuais oficiais | iOS / Android |

Quando uma página oficial ainda descreve FC 26, FIFA Mobile ou eFootball 2022/2023, o texto marca a versão. Essas fontes entram como histórico ou como descrição de comando que a Konami ainda publica, não como prova de que nada mudou.

### 0.2 Três tipos de informação

| Marca | Significado |
|---|---|
| **Fato confirmado** | Está escrito em documentação, nota, manual ou vídeo oficial da EA ou da Konami |
| **Observação de gameplay** | Comportamento visível em material oficial de demonstração ou em descrição oficial de “o que o jogador vê”, sem detalhe interno |
| **Hipótese técnica** | Inferência útil para o FutPro. Não é mecanismo documentado da EA ou da Konami |

As empresas não publicam os algoritmos de seleção de alvo, assistência ou física. Qualquer frase do tipo “o jogo calcula X com a fórmula Y” seria invenção. Este relatório não faz isso.

### 0.3 Limite das fontes

Prioridade: documentação oficial, notas oficiais, manuais oficiais, vídeos oficiais.  
Fontes secundárias só entram quando a página oficial não pôde ser lida por completo, e ficam marcadas.

Páginas oficiais que falharam na leitura em 29 dez 2026:

- `https://www.ea.com/able/news/gameplay-guide` — 404. Era o guia de controles do FIFA Mobile.
- `https://www.ea.com/inside-ea/news/basics-tutorial` — 404.

Por isso, o mapa completo de botões do FC Mobile atual não está republicado aqui como tabela oficial vigente. O que está confirmado para 2026 vem dos vídeos oficiais EA Help e das notas oficiais do FC Mobile.

---

## 1. Os quatro jogos, em uma frase

| Jogo | Filosofia observável |
|---|---|
| EA SPORTS FC 27 | Assistências granulares; o online competitivo reduz automação e pede defesa e mira manuais |
| EA SPORTS FC Mobile | Toque + botões; passe assistido; chute depende de mira, contexto e atributo; sem controle Bluetooth oficial |
| eFootball console/PC | Comando explícito de tipo de bola; Smart Assist opcional que automatiza alvo, tipo, força e trajetória |
| eFootball Mobile | Virtual Pad ou Touch & Flick; Smart Assist; controle Bluetooth oficial em modos específicos |

---

## 2. Sistemas de assistência

### 2.1 EA SPORTS FC 27 — console e PC

**Fato confirmado.** A página oficial de acessibilidade do FC 27 lista as assistências abaixo. Fonte: [EA SPORTS FC 27 Accessibility](https://www.ea.com/games/ea-sports-fc/fc-27/accessibility), PC e consoles, versão norte-americana em inglês, consultada em 29 dez 2026.

#### Chute

| Assistência | Níveis | O que a EA documenta |
|---|---|---|
| Auto Shots | On (padrão) / Off | Chute automático quando o tempo de reação é curto dentro da pequena área |
| Assisted Headers | On (padrão) / Off | O jogo pode escolher passar de cabeça para suavizar a jogada |
| Shot Assistance | Assisted (padrão) / Precision / Manual | Assisted garante mira no gol; Precision dá assistência parcial; Manual exige apontar na direção certa |

#### Passe

| Assistência | Níveis |
|---|---|
| Ground Pass Assistance | Assisted (padrão) / Semi / Manual |
| Through Pass Assistance | Assisted / Semi / Manual |
| Lobbed Through Pass | Assisted / Semi / Manual |
| Lob Pass Assistance | Assisted / Semi / Manual |
| Cross Assistance | Assisted / Semi / Manual |
| Auto Flair Pass | On (padrão) / Off |
| Pass Receiver Lock | Late (padrão) / Animation Start / Power Up |
| Precision Pass Sensitivity | Normal (padrão) / High |

**Fato confirmado.** A EA diz que esses níveis decidem quanta assistência de direção e força entra em cada tipo de passe. Receiver Lock define quando o receptor trava: o mais tarde possível, no início da animação, ou no aperto do botão. Sensibilidade High reduz assistência e deixa a mira mais fiel ao analógico.

**Fato confirmado, FC 27.** No deep dive de 29 jul 2026, a EA afirma que through passes rasteiros e lobados deixam de ser fortemente desviados para corredores abertos longe da mira. Passam a seguir o input direcional. Dinked passes rasteiros e em profundidade passam a sistema totalmente manual. Fonte: [FC 27 Gameplay Deep Dive](https://www.ea.com/games/ea-sports-fc/fc-27/news/pitch-notes-fc27-gameplay-deep-dive).

#### Defesa, troca e goleiro

| Assistência | Níveis | Documentado |
|---|---|---|
| Auto Clearances | On / Off | Corte automático em situação adequada |
| Clearance Assistance | Directional (padrão) / Classic | Directional usa a direção do jogador e automatiza força e ponto de contato; Classic automatiza direção, força e contato |
| Jockey | Assisted (padrão) / Manual | Assisted ajusta a velocidade para ficar perto do adversário |
| Defending | Advanced (padrão) / Tactical / Legacy | Advanced: o jogador escolhe o tipo de desarme; Tactical: o jogo escolhe pelo contexto; Legacy: desarme automático no botão, indisponível no preset Competitive |
| Pass Block Assistance | On (padrão) / Off | Com On, jogadores de IA e do usuário tentam interceptar sozinhos |
| Auto Switching | Air Balls and Loose Balls (padrão) / Manual / Only Air Balls / Automatic / Only Loose Balls | Quando a troca automática ocorre |
| Save Assistance | Assisted (padrão no FC 27) / Semi / Manual | Assisted: bolas perto do corpo são defendidas e, nos demais casos, o jogo tenta a defesa, com o posicionamento ainda pesando. Semi: só bolas perto do corpo são automáticas. Manual: só defesas de reflexo são automáticas |

**Fato confirmado.** No FC 26, a mesma página listava Save Assistance com padrão **Semi**. No FC 27, o padrão publicado é **Assisted**. Fonte FC 26: [EA SPORTS FC 26 Accessibility](https://www.ea.com/games/ea-sports-fc/fc-26/accessibility).

#### Presets

**Fato confirmado.** Authentic devolve as assistências ao padrão inicial. Competitive aplica o conjunto obrigatório do online. Custom libera sliders de velocidade, chute, passe, lesão, goleiro, posicionamento, controle de bola e defesa.

**Fato confirmado, FC 26.** Competitive reduz aleatoriedade e assistência: menos defesa da IA, menos desarmes e bloqueios automáticos, passe mais rápido, drible mais justo. Fonte: [FC 26 Pitch Notes](https://www.ea.com/games/ea-sports-fc/fc-26/news/pitch-notes-fc26-gameplay-deep-dive), 22 jul 2025.

**Fato confirmado, FC 27.** Em Competitive, a IA deixa de iniciar desarme automático quando o driblador chega perto. Ainda pode ganhar bola solta ou quando o atacante corre contra o defensor. O alcance de interceptação da IA foi reduzido em relação ao defensor controlado. Fonte: deep dive FC 27, 29 jul 2026.

#### O que a EA documenta por ação pedida

| Ação | O que está documentado | O que não está documentado |
|---|---|---|
| Assistência de domínio / primeiro toque | FC 26: dificuldade do primeiro toque depende de velocidade relativa da bola, altura, ângulo de saída, pressão, parte do corpo, esticada e atributos Ball Control, Interceptions e Composure. Segurar LT/L2 melhora o controle e reduz a velocidade | Fórmula interna do erro |
| Recepção de passes | FC 26: resposta do primeiro toque melhorada; precisão extra com o modificador | Como o receptor é escolhido quadro a quadro |
| Passe curto | Ground Pass; assistência Assisted/Semi/Manual; força pelo tempo de botão no guia de passe | Cone exato de correção |
| Passe longo | Lob Pass; mesma família de assistência | — |
| Passe em profundidade | Through Pass e Lobbed Through; no FC 27 seguem a mira | — |
| Cruzamentos | Cross Assistance; no FC 27 o cruzamento vai mais ao espaço do que ao jogador; mira e força pesam mais | — |
| Chute normal | Shot Assistance + atributos, posição, ângulo e pressão, segundo o guia oficial de chute | — |
| Chute colocado | Finesse Shot: curva até o alvo | — |
| Chute potente | Power Shot: preparação mais longa; Low Driven como modificador | — |
| Cabeceio | Assisted Headers; no FC 27 o contato limpo exige mais precisão | — |
| Drible | Simplified Skill Moves On/Off; FC 26 Dynamic Dribbling; FC 27 Off-Balance Dribbling em plataformas atuais | — |
| Proteção de bola | FC 26: Shield no domínio, na pressão e no ombro | — |
| Mudança de direção | FC 26: Effort Touch em viradas bruscas | — |
| Interceptação | Pass Block Assistance On/Off | — |
| Desarme | Advanced / Tactical / Legacy | — |
| Marcação automática | Jockey Assisted; Teammate Contain no FC 27 marca de mais longe | — |
| Troca automática | Auto Switching com cinco modos | Critério interno do “melhor jogador” |
| Assistência de goleiro | Save Assistance Assisted/Semi/Manual | — |

Guias oficiais de ação: [How to pass](https://help.ea.com/en/articles/ea-sports-fc/how-to-pass/) e [How to shoot](https://help.ea.com/en/articles/ea-sports-fc/how-to-shoot/), atualizados em set 2026, cobrindo FC 26 e FC 27.

**Fato confirmado, chute.** Tipos oficiais: regular, Finesse, Chip, Power, Trivela (exige PlayStyle Game Changer) e Low Driven. Atributos, posição, ângulo e pressão afetam o chute. Low Driven entra com segundo toque no chute, exceto no Chip.

### 2.2 EA SPORTS FC Mobile

O FC Mobile **não publica** uma página equivalente à de acessibilidade do console com Assisted / Semi / Manual por tipo de passe. Isso é uma diferença estrutural, não um detalhe.

#### Controles e assistência observável

**Fato confirmado, vídeo oficial EA Help, 24 abr 2026.** “How to Pass and Create Chances”, canal EA Help:

- O passe combina direção e força.
- O analógico esquerdo mira; a seta sob o jogador mostra a direção.
- Toque curto no passe = menos força; segurar = mais força e mais distância.
- A força ajuda a escolher o companheiro quando há vários próximos.
- “Passes are assisted, but better aim and power control gives you more precision.”
- Passe rasteiro vai aos pés; through pass conduz a corrida; segurar passe e deslizar para cima faz lob; na zona de cruzamento esse lob vira cruzamento.
- Também é possível tocar no companheiro para passar, ou tocar no espaço para lançar.

Fonte: [EA Help — How to Pass and Create Chances](https://www.youtube.com/watch?v=XW-NTj6WlIM), 24 abr 2026, FC Mobile.

**Fato confirmado, vídeo oficial EA Help, 22 abr 2026.** Joystick flutuante ou fixo; espaçamento grande de botões; autoplay se o jogador soltar o stick por alguns segundos. Fonte: [EA Help — Optimize Your Settings](https://www.youtube.com/watch?v=0SaSu6sPiXk).

**Fato confirmado, deep dive de lançamento do FC Mobile, 19 set 2023.**

- Elite Shooting: sucesso depende de mira manual, contexto do chute e atributos.
- Power Shot é o chute mais rápido, com preparação longa; “Power Shots will be fully assisted”; a habilidade do usuário está na mira, no contexto e em não sobrecarregar a força. Jogadores com atributos altos de chute mantêm a bola mais baixa com mais consistência.
- Controles citados: Power Shot = deslizar à direita no botão Shoot, ou gesto de estilingue; Hard Tackle = deslizar à esquerda em Sprint & Tackle.

Fonte: [FC Mobile Gameplay Deep Dive](https://www.ea.com/games/ea-sports-fc/fc-mobile/news/fc-mobile-gameplay-deep-dive), 19 set 2023.

**Fato confirmado, 3 jan 2025.** Through passes rasteiros passam a avaliar melhor espaço e posição, podendo conduzir o companheiro ou entregar nos pés. Passes rasteiros ficam mais rápidos e evitam melhor os defensores. Erro de chute por gesto foi alinhado ao chute por botão. Fonte: [Gameplay Improvements 2025](https://www.ea.com/games/ea-sports-fc/fc-mobile/news/gameplay-improvements-2025).

**Fato confirmado, 25 set 2025, FC Mobile 26.**

- Lofted through longo: mais tempo de viagem e menos precisão; distância e altura aumentam o erro; Long Passing pesa mais.
- Cruzamento: atributo e pressão do marcador alteram a precisão.
- Cabeceio: atributos, salto, posição inicial e disputa aérea.
- Chute: atributos, posição, pé ruim e swipe; chutar virado contra o gol reduz precisão; Curve pesa mais no Finesse; chute por gesto segue melhor o swipe.
- Driven Ground Trap Error reduzido.
- Auto tackles ajustados para dar mais controle; desaceleração do defensor ligada a Acceleration.

Fonte: [FC Mobile 26 Gameplay Deep Dive](https://www.ea.com/games/ea-sports-fc/fc-mobile/news/fc-mobile-26-update-gameplay).

**Fato confirmado, 24 set 2026, FC Mobile 27.** PlayStyle Incisive Through Pass melhora seleção de alvo e distância de condução do through pass. Cabeceio curto mais preciso sem Precision Header. Bruiser protege melhor a bola no contato. Defensores da IA com posicionamento menos irreal. Corridas de impedimento corrigem mais cedo. Fonte: [FC Mobile 27 Update](https://www.ea.com/games/ea-sports-fc/fc-mobile/news/fc-mobile-27-update).

#### Níveis no FC Mobile

| Camada | O que existe de fato |
|---|---|
| Assistido | Passe assistido por padrão, segundo o vídeo oficial de 2026. Power Shot descrito como fully assisted em 2023 |
| Semiautomático | Não há menu oficial publicado com esse nome |
| Manual | Não há Shot Assistance Manual documentada como no console |
| Outras modalidades | Gestos vs botões; Advanced Passing citado em guias, mas a página oficial antiga de controles retornou 404 nesta pesquisa |

**Observação.** Tratar o FC Mobile como “sempre assistido, com precisão extra pela mira e pela força” é o que a EA documenta. Não inventar um menu Manual que a EA não publicou.

### 2.3 eFootball — console e PC

**Fato confirmado.** A Konami documenta Smart Assist como interruptor, não como três níveis Assisted/Semi/Manual. Fonte: [Let's Play eFootball](https://www.konami.com/efootball/en/page/overview), consultada em 29 dez 2026.

Com Smart Assist ligado, a Konami declara:

**Ataque**

- Drible: no console/PC, um feint complexo vira inclinação do analógico direito. O jogador é ajudado a desviar de quem se aproxima e a corrigir velocidade/direção perto da linha lateral.
- Passe: o alvo muda para companheiros livres se a linha estiver bloqueada ou se alguém correr nas costas da defesa. O tipo de passe pode mudar sozinho para bola forte ou alta.
- Chute: força e trajetória são determinadas automaticamente, sem comando preciso.

**Defesa**

- Corte automático em situação perigosa na frente do gol, com direção adequada.
- Match-up: o defensor vai automaticamente à frente do driblador; a direção ainda ajusta o posicionamento.
- No Match-up, o defensor se agacha e dá passos curtos, aumentando a chance de bloquear passe ou chute.

Caminho: Extras > Game Settings > Controller > Detailed Settings > Smart Assist.

**Fato confirmado.** Conta nova começa com Smart Assist ligado. A função passou a ser permitida na eFootball League. Fonte: [v4.4.0](https://www.konami.com/efootball/en/page/v4/versioninfo_v4-40).

**Fato confirmado.** Com Smart Assist ativo, bola alta na frente do gol pode disparar Dynamic Volley automaticamente. Fonte: [v6.0.0](https://www.konami.com/efootball/en/page/v6/versioninfo_v6-00), 13 ago 2026, todas as plataformas.

#### Comandos sem Smart Assist

**Fato confirmado.** Manual de controles oficial, página viva em 2026, com nota de que alguns comandos diferem do console/PC: [Controls Manual](https://www.konami.com/efootball/en/page/mobile_controller).

| Ação pedida | Comando documentado |
|---|---|
| Domínio / trap | Analógico esquerdo no momento do domínio |
| Orientar o corpo ao gol | Soltar o stick e segurar dash durante o trap |
| Passe curto | Low Pass |
| Passe longo | Lofted Pass |
| Profundidade | Low Through Ball; Chipped Through Ball |
| Cruzamento | Lofted Pass na área de cruzamento; Low Cross |
| Chute normal | Shot |
| Chute colocado | Controlled Shot: menos força, trajetória melhor |
| Chute potente | Stunning Shot: dash cheio + chute; preparação mais longa |
| Drible | Stick leve = toque curto; stick fundo = drible normal; Dash; Sharp Touch; Finesse Dribble |
| Proteção | Shield |
| Interceptação / bloqueio | Manual 2022: em Match-up o jogador tenta interceptar o chute adversário |
| Desarme | Sliding Tackle; Shoulder Charge; tackle manual com toque duplo no manual 2022 |
| Marcação | Match-up; Pressure |
| Troca | Cursor Change; Manual Cursor Change no stick direito |
| Goleiro | Segurar through para o goleiro sair na bola |

**Fato confirmado, manual PS5 eFootball 2022.** Pressing: ao aproximar, o desarme pode ocorrer automaticamente. Match-up: tackles automáticos quando o adversário entra em certa distância. Fonte: [manual_ps5_en.pdf](https://img.konami.com/efootball/s/img/manual/manual_ps5_en.pdf). Esse PDF é de 2022; o manual online de 2026 ainda lista Pressure, Match-up, Sliding Tackle e Shoulder Charge.

**Fato confirmado, atributos.** v4.4.0: atributos de passe alteram trajetória, variação de velocidade e tempo até chutar. Passe alto = bola mais limpa e mais tempo para o receptor. Passe baixo = bola mais chapada e receptor pressionado em seguida. Finishing alto acelera o gesto de chute.

### 2.4 eFootball Mobile

**Fato confirmado.** Smart Assist usa o mesmo texto oficial do console, com caminho Extras > Game Settings > Play Settings > Smart Assist.

**Fato confirmado.** Dois tipos de controle touch, documentados pela Konami:

- Classic / Virtual Pad: botões na tela.
- Touch & Flick: sem botões fixos; toque e flick.

Fonte histórica ainda publicada: [eFootball 2022 Commands](https://www.konami.com/efootball/en/page/new_controls). Manual mobile 2023: [ef23_mobile_manual_en.pdf](https://img.konami.com/efootball/s/img/manual/ef23_mobile_manual_en.pdf).

Comandos touch documentados nesses manuais:

| Ação | Virtual Pad / Classic |
|---|---|
| Passe alto | Flick Pass para cima ou baixo |
| Through picado | Flick Through para cima ou baixo |
| Stunning Low Pass | Flick Pass à esquerda |
| Stunning Lofted Pass | Flick Pass à direita |
| Stunning Through | Flick Through à esquerda |
| Chip | Flick Shoot para cima |
| Controlled Shot | Flick Shoot para baixo |
| Stunning Shot | Flick Shoot à esquerda ou direita |
| Sharp Touch | Flick com Dash pressionado |
| Shield | Toque duplo com Dash |
| Troca manual | Flick Switch na direção do jogador |
| Saída do goleiro | Flick do botão para baixo no próprio campo |

**Fato confirmado, v6.2.0 mobile.** Play Settings ganhou Controller Commands para configurar o controle. Academy passa a oferecer Tap Commands ou Controller Commands. Fonte: [v6.2.0](https://www.konami.com/efootball/en-us/page/v6/versioninfo_v6-20).

**Fato confirmado.** Controles Bluetooth oficiais: DualSense, DualShock 4, Xbox Wireless Controller. Só em partida. Modos: VS AI, com restrição em divisões baixas da League, e Friend Match. Toque continua funcionando junto com o controle. Fonte: overview e Controls Manual, 2026.

---

## 3. Inteligência de jogabilidade

Aqui só entra o que as empresas descreveram como comportamento. O “como o código decide” permanece hipótese.

### 3.1 Escolha do companheiro

| Jogo | Fato / observação |
|---|---|
| FC 27 | Receiver Lock documenta **quando** o alvo trava, não o critério. FC 26: seleção de receptor melhorada em Ground e Through; Semi through usa Passing Lanes — mirar no vão entre dois adversários melhora a escolha do receptor nesse vão |
| FC Mobile | Vídeo 2026: direção + força escolhem o companheiro. Nota 2025: through avalia espaço e posição. Nota 2027: Incisive Through Pass melhora seleção de alvo |
| eFootball | Smart Assist troca o alvo para quem está livre. Sem Smart Assist, o manual não descreve o seletor; descreve o comando e a força pelo Power Gauge |

**Hipótese técnica para o FutPro.** Um seletor próprio pode pontuar candidatos por cone de mira, distância, linha livre, corrida e pé do passador. Isso é desenho do FutPro, não engenharia reversa.

### 3.2 Primeiro toque

**Fato confirmado, FC 26.** Fatores oficiais da dificuldade: velocidade relativa da bola, altura, ângulo de saída pedido, pressão, parte do corpo, esticada, Ball Control, Interceptions, Composure. Fonte: [FC 26 Pitch Notes](https://www.ea.com/games/ea-sports-fc/fc-26/news/pitch-notes-fc26-gameplay-deep-dive).

**Fato confirmado, FC Mobile 26.** Driven Ground Trap Error foi reduzido.

**Fato confirmado, eFootball v6.0.0.** A Konami ajustou traps em ângulo fechado, bola alta, bola quicando perto demais do corpo, velocidade na recepção e animações que erravam a bola. Dash + Finesse Dribble no domínio combina trap e arranque.

**Observação.** Nos dois ecossistemas, o primeiro toque é tratado como ação de jogo, com comando próprio no eFootball e modificador de precisão no FC.

### 3.3 Força do passe

**Fato confirmado.** FC console: tempo de botão. FC Mobile: toque curto vs segurar. eFootball: Power Gauge; lofted e through usam a carga. Smart Assist pode escolher força sozinho.

**Fato confirmado, FC 26 Competitive.** Passe mais rápido. First-time pass mais responsivo, porém menos preciso.

### 3.4 Trajetória do chute

**Fato confirmado.** FC: tipo de chute + mira + força + atributos + contexto. FC Mobile 2023: mira, contexto, atributos. eFootball: Controlled Shot troca força por trajetória; Stunning Shot é mais forte e mais lento de sair; Skills como Knuckle/Dipping/Rising alteram trajetória; Smart Assist escolhe força e trajetória.

**Fato confirmado, eFootball v6.2.0.** Goleiros reagiam rápido demais a chute perto; a Konami reduziu essa antecipação para o chute bem construído ter mais chance. Vale para console e mobile.

### 3.5 Companheiros sem bola

**Fato confirmado, FC 27.** Attacking Spatial Awareness: corridas curvas mais contextuais. Creative Runs consideram espaço, defesa e linha de impedimento. Triggered runs têm distância limitada. FC Mobile 27: Work Rate e posição ainda decidem quem corre; mentalidade muda quantidade de corridas.

**Fato confirmado, eFootball v4.4.0.** IA de ataque e defesa foi ajustada para criar linhas de passe e reagir na recepção.

### 3.6 Desmarcação e infiltração

**Fato confirmado, FC 27.** Triggered Curved Runs e Pass & Follow Runs. O jogador precisa pedir de novo se quiser que a corrida continue.

**Fato confirmado, eFootball.** 1-2 Pass e Pass-and-Run são comandos explícitos.

### 3.7 Reação dos defensores

**Fato confirmado, FC 27 Competitive.** IA apoia e posiciona; o desarme intencional fica com o usuário. Teammate Contain marca de mais longe.

**Fato confirmado, eFootball.** Pressure e Match-up são posturas diferentes. Call for Pressure faz o time pressionar em conjunto: um companheiro ganha seta; os outros fecham linha ou sobem a linha.

**Fato confirmado, FC Mobile 27.** Posicionamento defensivo dos companheiros foi revisto para reduzir comportamento irreal.

### 3.8 Goleiro

**Fato confirmado, FC Mobile 2023.** Em bola aérea, o goleiro sai se puder chegar antes do adversário.

**Fato confirmado, FC Mobile 27.** Posicionamento em falta direta melhorado.

**Fato confirmado, eFootball v6.2.0.** Menos antecipação no 1x1; animações de defesa mais naturais no chute curto.

**Fato confirmado, FC 27.** Save Assistance altera quanto da defesa é automática quando o usuário controla o goleiro. No modo 11 contra 11 padrão, o goleiro da IA não é descrito por essa página como controle manual permanente.

### 3.9 Disputa física e colisão

**Fato confirmado, FC 26.** Shield, Shoulder Challenge, disputa de bola aérea com Strength. Jogadores grudados são separados. Evitar contato ficou mais “escorregadio” para não travar.

**Fato confirmado, FC 27.** Off-Balance Dribbling: Balance, Agility e Dribbling permitem seguir driblando após contato. Só PS5, Xbox Series, PC e Switch 2.

**Fato confirmado, FC Mobile 26.** Jostling respeita mais o físico. Colisões leves deixaram de ser falta automática.

**Fato confirmado, eFootball.** Shoulder Charge pode ganhar a bola ou ser falta se vier por trás. Manual 2022.

### 3.10 Bola depois do contato

**Fato confirmado, FC 26 Competitive.** Defesas do goleiro tentam mandar a bola para longe do perigo; menos rebotes de desarme, bloqueio e interceptação voltando ao ataque.

**Fato confirmado, FC Mobile 27.** Deflector aumenta o ângulo do desvio para longe do atacante.

**Hipótese técnica.** O FutPro deve tratar rebote como resultado de ângulo, velocidade, parte do corpo e atributo, com semente determinística por partida. Isso não descreve o motor da EA nem o da Konami.

---

## 4. Controles mobile

### 4.1 FC Mobile

| Tema | Confirmado |
|---|---|
| Joystick | Virtual stick; opção grande; flutuante ou fixo — EA Help, 22 abr 2026 |
| Passe / chute / lançamento | Botões + força por tempo; through e lob por comando; gesto de toque e swipe — EA Help, 24 abr 2026 |
| Gestos | Toque no companheiro; toque no espaço; swipe para o gol |
| Troca | Existe troca de jogador; o guia 2022 detalhava 2nd Def, mas essa página oficial deu 404 em 2026 |
| Configuração | Espaçamento de botões, tamanho do stick, power-up rate, face-up automático — deep dive 2023 e vídeo 2026 |
| Sensibilidade | Não há slider oficial publicado com esse nome nas fontes lidas |
| Assistência touch | Passe assistido; chute por gesto alinhado ao botão em 2025; swipe mais fiel em 2026 |
| Bluetooth | Sem suporte oficial. Community managers da EA em 2024 e 2025: controles não suportados. Fórum EA, não é patch note, mas é resposta oficial de suporte |

Fontes de fórum, complemento: [Controllers not supported, 2024](https://forums.ea.com/discussions/fc-mobile-technical-issues-en/can-you-connect-a-controller-to-fc/8051320); [mesma posição, 2025](https://forums.ea.com/discussions/fc-mobile-it/controller-xbox-su-gioco/12270243).

### 4.2 eFootball Mobile

| Tema | Confirmado |
|---|---|
| Joystick | Virtual Pad tem stick e botões |
| Botões | Pass, Shoot, Through, Dash; na defesa Match-up, Tackle, Switch — manuais oficiais |
| Gestos | Flick nos botões; Touch & Flick sem botões |
| Contextuais | Zona de cruzamento muda o significado do Pass; Clear e saída do goleiro dependem do campo |
| Troca | Switch; flick para troca manual |
| Configuração | Control Type; Smart Assist; em v6.2.0, Controller Commands |
| Bluetooth | Oficial, com lista de controles e modos permitidos |
| Toque + controle | A Konami diz que o toque continua utilizável com o controle conectado |

### 4.3 Toque versus Bluetooth

**Fato confirmado.** eFootball Mobile trata o controle como caminho de console no celular, com comandos próprios e restrição de modo.

**Fato confirmado por suporte EA.** FC Mobile permanece jogo de toque.

**Observação para o FutPro.** Toque pede alvos grandes, poucos modificadores simultâneos e assistência de força. Controle pede analógico, gatilho de força e troca direcional. Os dois não devem compartilhar a mesma curva de assistência sem ajuste.

---

## 5. Comparação

### 5.1 Assistências

| Recurso | FC 27 | FC Mobile | eFootball console | eFootball Mobile |
|---|---|---|---|---|
| Passe Assisted/Semi/Manual por tipo | Sim, oficial | Passe assistido; sem menu equivalente publicado | Não nesse formato; Smart Assist on/off | Igual ao console |
| Chute Assisted/Precision/Manual | Sim | Mira + contexto + atributo; Power Shot fully assisted em 2023 | Smart Assist escolhe força e trajetória | Igual |
| Through segue a mira | FC 27: sim | Through avalia espaço; PlayStyle pode melhorar alvo | Comando próprio; Smart Assist pode retarget | Igual |
| Cruzamento ao espaço | FC 27: sim | Cruzamento depende de atributo e pressão | Lofted/Low/Stunning Cross | Flick de cruzamento |
| Primeiro toque com comando | LT/L2 precisão, FC 26 | Trap error ajustado em 2026 | Trap no stick; Face Goal; Trap Feint | Double tap no domínio |
| Desarme automático da IA | Reduzido no Competitive FC 27 | Auto tackle ajustado em 2026 | Pressure/Match-up podem desarmar sozinhos, manual 2022 | Match-up / Pressure |
| Troca automática configurável | Sim, cinco modos | Troca existe; modos não publicados como no console | Cursor change | Switch + flick |
| Goleiro assistido configurável | Save Assistance | IA do goleiro; usuário não configura Semi/Manual nas fontes lidas | Saída manual do goleiro | Flick para sair |
| Smart Assist global | Não | Não | Sim | Sim |
| Controle físico no mobile | Não se aplica | Não oficial | Não se aplica | Sim, oficial |

### 5.2 Semelhanças

- Os quatro separam passe curto, profundidade, bola alta e cruzamento.
- Os quatro usam força como parte da intenção.
- Os quatro deixam atributo alterar resultado: a EA fala em atributos de chute, passe longo, cruzamento e pé ruim; a Konami fala em passing abilities, Finishing e Player Skills.
- Os dois mobiles oferecem caminho simples para iniciante: assistência no FC Mobile, Smart Assist e Virtual Pad no eFootball.

### 5.3 Exclusivos relevantes

| Jogo | Recurso exclusivo documentado |
|---|---|
| FC 27 | Assisted/Semi/Manual por tipo de passe; Precision shot; Receiver Lock; Competitive vs Authentic |
| FC Mobile | Toque no companheiro; zona de cruzamento que converte lob em cruzamento; Game Plans no meio da partida |
| eFootball | Stunning Kick; Controlled Shot; Match-up; Touch & Flick |
| eFootball Mobile | Bluetooth oficial + toque simultâneo; Smart Assist no mesmo cliente do console |

### 5.4 Pontos fortes e limites

| Jogo | Força | Limite observável |
|---|---|---|
| FC 27 | Controle fino da assistência; defesa manual recompensada | Complexidade alta para quem só quer jogar |
| FC Mobile | Leitura rápida no toque; chute com contexto | Pouca transparência de níveis de assistência; sem controle oficial |
| eFootball console | Comando claro de intenção; trap jogável | Smart Assist pode jogar demais pelo usuário |
| eFootball Mobile | Dois esquemas touch + controle | Manuais touch mais antigos ainda são a fonte detalhada; v6.2.0 confirma que o esquema segue vivo, mas não republica cada flick |

### 5.5 O que interessa ao mobile

1. Força por tempo de toque, com feedback visível.
2. Toque no companheiro como atalho, sem substituir a mira.
3. Zona contextual de cruzamento.
4. Botões grandes e espaçados.
5. Stick flutuante.
6. Perfil iniciante que não esconde o atributo.
7. Troca de jogador com pré-indicação.
8. Um interruptor simples de assistência, mais um modo avançado separado.
9. Controle Bluetooth como modo próprio, não como toque disfarçado.
10. Autoplay só como pausa de acessibilidade, nunca como vantagem competitiva.

---

## 6. Proposta original para o FutPro Mobile

Nome interno do sistema: **Vértice Assist**.  
Não usa Assisted/Semi/Manual da EA nem Smart Assist da Konami como produto. Os quatro perfis pedidos pelo projeto são rótulos do FutPro.

### 6.1 Princípio

A assistência interpreta a **intenção**.  
O atributo decide a **qualidade da execução**.  
A física decide o **voo da bola**.

Dois jogadores no mesmo perfil Assistido não produzem o mesmo passe. O de passe 88 erra pouco e coloca a bola no pé certo. O de passe 52 ainda recebe ajuda para achar o companheiro, mas a bola sai mais lenta, mais aberta ou mais alta.

A assistência nunca soma atributo. Ela só reduz o peso do erro de input.

### 6.2 Camadas independentes

Cada item abaixo é uma chave própria, de 0 a 3:

| Valor | Nome FutPro | Efeito |
|---|---|---|
| 0 | Cru | O input vale como foi feito |
| 1 | Guiado | Corrige só o erro grosseiro |
| 2 | Apoiado | Corrige direção e/ou força dentro de um limite |
| 3 | Conduzido | Completa a ação quando a intenção é clara |

Chaves:

1. Domínio  
2. Direção do primeiro toque  
3. Recepção  
4. Passe curto  
5. Passe longo  
6. Passe em profundidade  
7. Cruzamento  
8. Chute normal  
9. Chute colocado  
10. Chute potente  
11. Cabeceio  
12. Drible  
13. Proteção  
14. Mudança de direção  
15. Interceptação  
16. Desarme  
17. Marcação  
18. Troca de jogador  
19. Goleiro  

O perfil só preenche valores iniciais. Depois, cada chave pode mudar sozinha. Isso é o Perfil Personalizado.

### 6.3 Perfis

#### Assistido

Para a primeira hora de jogo.

| Chave | Valor |
|---|---|
| Passe curto, longo, profundidade, cruzamento | 3 |
| Chutes | 2 |
| Domínio e primeiro toque | 2 |
| Drible e proteção | 2 |
| Interceptação, desarme, marcação | 2 |
| Troca | 3, com indicador do próximo |
| Goleiro | 3 |

Ainda assim, passe 52 ≠ passe 88.

#### Semiautomático

Padrão recomendado do FutPro, inclusive como base do online casual.

| Chave | Valor |
|---|---|
| Passe curto | 2 |
| Profundidade e cruzamento | 1 |
| Chutes | 1 |
| Domínio | 1 |
| Desarme e interceptação | 1 |
| Troca | 2, só em bola solta e bola aérea |
| Goleiro | 2 |

A mira manda. A assistência não puxa o through para outro corredor.

#### Manual

| Chave | Valor |
|---|---|
| Passes e chutes | 0 |
| Domínio | 0, com comando de domínio firme |
| Desarme | 0, só no botão |
| Troca | 0, ou só manual |
| Goleiro | 1, apenas reflexo em bola no corpo |

#### Personalizado

O jogador grava até três slots: Casa, Viagem, Competitivo.  
O online ranqueado trava um preset **Vértice Competitivo**, equivalente em espírito ao Semiautomático, com profundidade e cruzamento em 1 e desarme em 0 ou 1. O preset é regra de competição do FutPro, não cópia do Competitive da EA.

### 6.4 Como o atributo entra

Fórmula conceitual, original do FutPro:

```
erro_final = erro_input * (1 - assistencia * 0.22) * (1.15 - atributo/100) * pressao * contexto
```

- `assistencia` vai de 0 a 3.
- `atributo` é o atributo da ação: Passe, Lançamento, Finalização, Domínio, Drible, Desarme, Reflexo.
- `pressao` sobe com marcador perto.
- `contexto` sobe com pé ruim, bola alta, corpo virado, corrida máxima.

Tetos:

- Assistência 3 nunca zera o erro se o atributo for baixo.
- Assistência 0 nunca impede um atributo alto de executar bem um input limpo.
- Um passe impossível, linha fechada e força absurda, falha em qualquer perfil.

#### Domínio

Atributos: Domínio, Composure, físico.  
Assistência alta amplia a janela de tempo e reduz o ricochete.  
Atributo alto reduz o deslocamento da bola no pé e acelera a saída para o drible.  
Mesmo no Assistido, Domínio 50 sob pressão pode espirrar a bola; Domínio 90 segura.

#### Passe

Atributos: Passe, Lançamento, pé.  
Assistência escolhe o receptor dentro do cone.  
Atributo define velocidade, altura e desvio.  
Passe 88 no Assistido: bola tensa, no pé da frente.  
Passe 55 no Assistido: ainda acha o companheiro certo com mais frequência do que no Manual, mas a bola chega atrasada ou no pé de trás.

#### Chute

Atributos: Finalização, Força, Curva, pé.  
Assistência 2 ajuda a manter o alvo dentro do gol se a mira já estava no gol.  
Não transforma chute de longe, virado e pressionado em gol fácil.  
Chute colocado: Curva e contexto.  
Chute potente: Força alta e preparação limpa; preparação longa pode ser cortada pelo desarme.

#### Drible

Atributos: Drible, Agilidade, altura.  
Assistência alta reduz perda em virada brusca e ajuda a não sair pela lateral.  
Não executa finta sozinha no perfil Manual.  
No Assistido, a mudança brusca de direção ganha um toque de segurança, menor se o Drible for baixo.

#### Defesa

Atributos: Desarme, Interceptação, físico, posicionamento.  
Assistência de interceptação pode esticar o passo, nunca teleportar.  
Desarme no Manual só sai no comando.  
No Assistido, aproximação limpa pode gerar bote, com chance menor se o Desarme for baixo.

### 6.5 Controles FutPro

Layout original, landscape:

- Stick esquerdo flutuante.
- Direita: Passe, Lançar, Chute, Conduzir.
- Sem bola: Bote, Carrinho, Trocar, Pressionar.
- Toque no companheiro: passe apoiado, desligável.
- Toque no espaço: lançamento apoiado, desligável.
- Segurar ação: força.
- Deslizar no Chute: colocado para baixo, potente para o lado, cobertura para cima. Nomes FutPro: **Colocado**, **Cheio**, **Cobertura**.
- Zona lateral da área: Passe alto vira Cruzamento.

Configuração: tamanho do stick, stick fixo/flutuante, espaçamento, lado invertido, tempo de carga, gestos on/off, toque no companheiro on/off.

Bluetooth: mapa próprio, força no gatilho, troca no stick direito. Mesma simulação, assistência de mira um ponto mais baixa que no toque, porque o analógico é mais preciso.

---

## 7. Experiência de jogo

### 7.1 Iniciante

- Começa no Assistido.
- Tutorial de 4 ações: conduzir, passar, lançar, chutar.
- Indicador do próximo jogador na defesa.
- Força com anel no botão.
- Sem exigir flick para a primeira partida.

### 7.2 Experiente

- Semiautomático ou Manual.
- Through e cruzamento respeitam a mira.
- Troca manual com pré-seta.
- Domínio firme em comando próprio.
- Bluetooth com mapa completo.

### 7.3 Partida natural

- Corrida de apoio com prazo, não infinita.
- Impedimento respeitado.
- Companheiro não atravessa o marcador em linha reta sempre.
- Goleiro não adivinha o canto pelo início da animação.

### 7.4 Menos movimento artificial

- Sem puxão invisível do jogador até a bola.
- Sem troca que teleporta o controle no meio do drible adversário, salvo bola solta.
- Sem desarme da IA a três metros no modo competitivo.

### 7.5 Física da bola

- Gravidade, quique e atrito estáveis.
- Passe tenso vs passe alto muda o domínio seguinte.
- Rebote com direção legível.
- Rede e trave com resposta consistente.

### 7.6 Inteligência dos companheiros

- Oferecer linha de passe.
- Não ocupar o mesmo corredor.
- Voltar se a corrida pedida expirou.
- Pressionar em bloco quando o usuário chama a pressão.

### 7.7 Equilíbrio competitivo

- Ranqueado com preset travado.
- Atributo continua valendo.
- Assistência não pode anular elenco fraco.
- Toque e Bluetooth no mesmo preset de assistência de resultado; só a curva de input muda.
- Autoplay fora do ranqueado.

---

## 8. Fontes

Consulta em 29 de dezembro de 2026.

| # | Fonte | Versão / plataforma | Data da fonte | Uso |
|---|---|---|---|---|
| 1 | https://www.ea.com/games/ea-sports-fc/fc-27/accessibility | FC 27, PC/console, EN-NA | Página viva 2026 | Assistências |
| 2 | https://www.ea.com/games/ea-sports-fc/fc-27/news/pitch-notes-fc27-gameplay-deep-dive | FC 27 | 29 jul 2026 | Defesa, cruzamento, through, corridas |
| 3 | https://www.ea.com/games/ea-sports-fc/fc-27/news/fc-27-gameplay-developer-launch-update | FC 27 | 30 set 2026 | Monitoramento pós-lançamento |
| 4 | https://www.ea.com/games/ea-sports-fc/fc-26/accessibility | FC 26, PC/console | Página viva na época | Comparar padrão de Save Assistance |
| 5 | https://www.ea.com/games/ea-sports-fc/fc-26/news/pitch-notes-fc26-gameplay-deep-dive | FC 26 | 22 jul 2025 | Primeiro toque, Competitive, passe |
| 6 | https://help.ea.com/en/articles/ea-sports-fc/how-to-pass/ | FC 26/27 | Atualizado set 2026 | Tipos de passe |
| 7 | https://help.ea.com/en/articles/ea-sports-fc/how-to-shoot/ | FC 26/27 | Atualizado set 2026 | Tipos de chute |
| 8 | https://www.ea.com/games/ea-sports-fc/fc-mobile/news/fc-mobile-gameplay-deep-dive | FC Mobile lançamento | 19 set 2023 | Chute, atributos, controles de impacto |
| 9 | https://www.ea.com/games/ea-sports-fc/fc-mobile/news/gameplay-improvements-2025 | FC Mobile | 3 jan 2025 | Through, gesto de chute |
| 10 | https://www.ea.com/games/ea-sports-fc/fc-mobile/news/fc-mobile-26-update-gameplay | FC Mobile 26 | 25 set 2025 | Passe longo, cruzamento, chute, defesa |
| 11 | https://www.ea.com/games/ea-sports-fc/fc-mobile/news/fc-mobile-27-update | FC Mobile 27 | 24 set 2026 | PlayStyles, IA, goleiro |
| 12 | https://www.ea.com/games/ea-sports-fc/fc-mobile/news/fcm27-game-plans-deep-dive | FC Mobile 27 | 22 set 2026 | Mentalidade e corridas |
| 13 | https://www.youtube.com/watch?v=XW-NTj6WlIM | FC Mobile, EA Help | 24 abr 2026 | Passe assistido, toque, força |
| 14 | https://www.youtube.com/watch?v=0SaSu6sPiXk | FC Mobile, EA Help | 22 abr 2026 | Stick, botões, autoplay |
| 15 | https://www.ea.com/games/ea-sports-fc/fc-mobile | FC Mobile 27 | Página viva 2026 | Botões, swipe, Game Plans |
| 16 | https://www.konami.com/efootball/en/page/overview | eFootball atual | Página viva 2026 | Smart Assist, Bluetooth |
| 17 | https://www.konami.com/efootball/en/page/mobile_controller | eFootball atual | Página viva 2026 | Comandos de controle |
| 18 | https://www.konami.com/efootball/en/page/new_controls | eFootball 2022, ainda publicado | Página viva | Touch Classic e Touch & Flick |
| 19 | https://img.konami.com/efootball/s/img/manual/ef23_mobile_manual_en.pdf | eFootball 2023 mobile | Manual 2023 | Flicks |
| 20 | https://img.konami.com/efootball/s/img/manual/manual_ps5_en.pdf | eFootball 2022 PS5 | Manual 2022 | Trap, pressing, Match-up |
| 21 | https://www.konami.com/efootball/en/page/v4/versioninfo_v4-40 | eFootball v4.4.0 | Nota oficial | Atributo de passe, Smart Assist na League |
| 22 | https://www.konami.com/efootball/en/page/v6/versioninfo_v6-00 | eFootball v6.0.0 | 13 ago 2026 | Dynamic Volley, trap |
| 23 | https://www.konami.com/efootball/en-us/page/v6/versioninfo_v6-20 | eFootball v6.2.0 | 3 dez 2026 | Goleiro, Controller Commands |
| 24 | Fóruns EA de suporte a controle no FC Mobile | FC Mobile | 2024 e 2025 | Sem Bluetooth oficial |

Fontes 18 a 20 são oficiais, porém antigas. Servem para o vocabulário de comando que a Konami ainda mantém nas páginas vivas, não como patch note de 2026.

---

## 9. Entrega final

### 9.1 Os 20 recursos de gameplay mais importantes para o FutPro

1. Domínio com janela de tempo e erro visível.  
2. Primeiro toque direcionável.  
3. Passe curto com força por tempo de toque.  
4. Passe em profundidade que respeita a mira.  
5. Lançamento e cruzamento como ações distintas.  
6. Zona contextual de cruzamento.  
7. Chute normal, colocado, cheio e cobertura.  
8. Cabeceio e voleio conforme a altura da bola.  
9. Drible com toque curto e arranque.  
10. Proteção de bola sob pressão.  
11. Mudança brusca de direção com custo.  
12. Interceptação por posicionamento.  
13. Desarme manual com tempo.  
14. Marcação de contenção sem ímã.  
15. Troca de jogador com pré-indicação.  
16. Goleiro com posicionamento e reflexo separados.  
17. Corridas de apoio com prazo.  
18. Pressão coletiva chamada pelo usuário.  
19. Atributo alterando execução em qualquer perfil.  
20. Física de bola estável: passe, quique, rebote, trave.

### 9.2 Assistências a implementar primeiro

Ordem mínima para a primeira partida jogável com identidade:

1. Força de passe e chute.  
2. Seleção de receptor no passe curto.  
3. Through que segue a mira, com condução limitada.  
4. Domínio e primeiro toque.  
5. Chute com alvo e contexto.  
6. Troca defensiva com bola solta.  
7. Desarme manual.  
8. Goleiro da IA.  
9. Perfis Assistido e Semiautomático.  
10. Tela de Personalizado.

Ficam para depois: cabeceio assistido fino, cobertura, Bluetooth, corrida curva pedida, goleiro manual.

### 9.3 Arquitetura conceitual recomendada

```
Input touch / Bluetooth
        |
        v
Leitor de intenção
  direção, força, tipo, alvo tocado
        |
        v
Vértice Assist
  cada chave 0..3 corrige só a intenção
        |
        v
Filtro de atributo + contexto
  pressão, pé, corpo, altura da bola
        |
        v
Animação e ponto de contato
        |
        v
Física da bola
        |
        v
Reação de receptor, defensor e goleiro
```

Regras:

- Assistência não altera atributo.
- Atributo não reescreve uma mira manual absurda no perfil Manual.
- Física não “corrige” um passe ruim para salvar a jogada.
- IA de companheiro cria opção; não marca gol sozinha.
- Toda correção de assistência tem limite angular e de força, gravado em dados, não escondido.

### 9.4 Ordem de desenvolvimento

1. Movimento, condução e câmera de partida.  
2. Física da bola e domínio.  
3. Passe curto + força + receptor.  
4. Chute + goleiro básico.  
5. Troca, bote e carrinho.  
6. Through, lançamento e cruzamento.  
7. Perfis de assistência e atributos.  
8. IA de apoio, pressão e linha.  
9. Cabeceio, bola aérea e segundo pau.  
10. Personalizado, Bluetooth, preset competitivo.  
11. Telemetria de erro, gol e assistência.  
12. Balanceamento com os testes abaixo.

### 9.5 Testes de qualidade

| ID | Teste | Aceite |
|---|---|---|
| T01 | Mesmo input, passe 50 vs passe 90, perfil Assistido | O 90 entrega mais tenso e mais limpo |
| T02 | Mesmo jogador, Assistido vs Manual, mira 20° fora | Assistido corrige pouco; Manual segue os 20° |
| T03 | Through com mira no vão | A bola entra no vão, sem mudar de corredor |
| T04 | Through com mira no zagueiro | A bola não “acha” o atacante atrás |
| T05 | Força curta vs força longa, dois companheiros | Curta acha o perto; longa acha o longe |
| T06 | Domínio 50 vs 90, passe forte | O 90 sai jogando antes |
| T07 | Primeiro toque para a esquerda | A bola sai à esquerda, sem ímã para o gol |
| T08 | Chute colocado, Curva baixa vs alta | A alta curva mais, com o mesmo swipe |
| T09 | Chute cheio sob pressão | Preparação longa pode ser cortada |
| T10 | Cruzamento na zona lateral | Vira cruzamento; fora da zona, continua lançamento |
| T11 | Cabeceio, bola alta vs bola no peito | Ações diferentes |
| T12 | Desarme Manual sem botão | Não há bote automático |
| T13 | Desarme Assistido, atributo baixo | Pode tentar e falhar |
| T14 | Troca em bola solta | Assume o jogador indicado, sem atraso confuso |
| T15 | Goleiro, chute no corpo vs chute no ângulo | Corpo mais defensável; ângulo depende de posição e reflexo |
| T16 | Companheiro pedido para correr | A corrida acaba e ele reocupa espaço |
| T17 | Toque no companheiro desligado | Só vale stick + botão |
| T18 | Stick flutuante vs fixo | Os dois completam 180° sem perder o jogador |
| T19 | Bluetooth vs toque, mesmo preset | Resultado equivalente com input limpo |
| T20 | Partida de 6 minutos, perfil Assistido, elenco médio | Há gol, defesa, erro e troca; sem sequência artificial de gols iguais |
| T21 | Rebote na trave | Direção coerente com o ponto de contato |
| T22 | Pressão chamada | Companheiros fecham linha; o controlado continua manual |
| T23 | Ranqueado | Não aceita perfil Assistido completo |
| T24 | Pé ruim | Queda mensurável de precisão, em qualquer perfil |

---

## 10. Fecho

EA SPORTS FC 27 documenta assistência como um painel fino, e o online competitivo empurra o jogo para mira e defesa manuais. O FC Mobile documenta passe assistido, chute por contexto e atributo, e controle de toque. O eFootball documenta comando explícito e um Smart Assist largo, ligado por padrão em conta nova. O eFootball Mobile soma Virtual Pad, Touch & Flick e controle Bluetooth oficial.

O FutPro deve ficar no meio, com nome próprio: assistência configurável chave a chave, atributo sempre visível no resultado, mira respeitada no through e no cruzamento, e um perfil competitivo que não joga pelo usuário.

Nenhum modelo, sistema ou arquivo de jogo foi produzido ou alterado nesta pesquisa.
