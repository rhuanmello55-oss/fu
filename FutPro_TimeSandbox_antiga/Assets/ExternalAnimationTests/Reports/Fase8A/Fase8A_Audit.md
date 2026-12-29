# Fase 8A — Auditoria de física, disputas, defesa e ataque

Projeto auditado: `C:/Users/rhuan/Desktop/futebol pro mobile/unity/FutProMobile`

## Resumo executivo

O jogo principal usa uma simulação determinística própria em `FutPro.Match.cs`, com posição, velocidade, altura, gravidade, atrito, curva e posse armazenados em `MatchState`. A bola de produção não é conduzida por um Rigidbody: quando há posse, sua posição é aproximada à frente do jogador; quando está livre, a simulação integra velocidade e gravidade.

`FutPro.BallContact.cs` é uma camada de sincronização de ações, não um sistema de colisão. Os tempos de contato estão explicitamente não confirmados (`NormalizedTime=-1`, `Confirmed=false`) e o fallback dispara no início do estado. Portanto, passe/chute sincronizados por frame de contato real ainda não estão finalizados.

## 1. Física da bola

### Implementado de fato

- Passe curto, passe longo, passe rasteiro, passe elevado, enfiada e cruzamento são diferenciados em `MatchSim.Kick`; variam alvo, velocidade, elevação e receptor.
- Chute normal, colocado, potente (`super_chute`), folha seca (`chute_folha`) e cavadinha calculam parâmetros distintos.
- Gravidade: `ballVy -= 18.5f * dt`.
- Atrito no gramado e no ar por fatores exponenciais.
- Quique simples ao tocar o gramado.
- Curvatura lateral no ar por `ballCurve`.
- Colisão varrida bola/jogadores no segmento entre a posição anterior e a atual (`ResolveBallContact`).
- Interceptação/recepção determinística por raio, altura, velocidade e probabilidade baseada em atributos.
- Goleiro pode agarrar ou espalmar; há rebote com nova velocidade.
- Traves e travessão têm teste geométrico e reflexão em `HitPosts`.
- Laterais, tiros de meta, escanteios/reinícios de linha e gols são tratados por limites do campo.

### Parcial ou provisório

- `BallContactDefinitions` agenda o contato por jogador/token, mas nenhum Animation Event foi confirmado nos clips; o fallback ocorre imediatamente ao entrar no estado.
- A posse usa `CarryBall` com `Lerp` para uma posição à frente do jogador. É estável para o protótipo, mas ainda é uma ligação cinemática, não contato físico de pé/bola.
- Recepção/interceptação usa volume circular 2D e altura, sem colliders de pé, tronco ou cabeça.
- Rebote de jogador é uma reflexão curta; não há resposta corporal ou impulso físico nos atletas.
- O atributo influencia chance/potência, mas não há modelo completo de spin, superfície de contato ou erro angular 3D.

### Não encontrado na produção

- Rigidbody/PhysX integrado à bola de partida.
- Colisões 3D reais entre pé, corpo, bola e jogadores.
- Sistema de ombro contra ombro, desequilíbrio ou recuperação de equilíbrio.
- Disputa aérea com salto/força corporal; há apenas tratamento de bola alta e ação `cabeceio`.
- Voleio, meia-volta e variantes de finalização com animação/contato próprios.

## 2. Disputas físicas

Hoje `CarryBall` chama `TryTackle` quando um rival está a menos de 0,92 m. A resolução é uma probabilidade baseada em `defesa`, `drible` e ação carrinho; em caso de sucesso troca a posse diretamente. Não há massa, impulso, orientação de contato, separação de cápsulas ou estado de desequilíbrio.

Arquitetura recomendada: um `ContestResolver` determinístico, executado depois do movimento e antes da resolução da bola, com volumes 2D/3D baratos, normal do contato, velocidade relativa e atributos. Ele deve produzir eventos `Shoulder`, `Shield`, `Tackle`, `Aerial` e `Stumble`, aplicar separação limitada e deixar a animação apenas representar o resultado.

## 3. Defesa e ataque

`Think` mantém a maioria dos jogadores em posições da formação, deslocadas pela bola e mentalidade. Apenas o jogador mais próximo pressiona a bola solta; com posse adversária, o mais próximo persegue o portador e tenta desarme. Isso evita que todos persigam a bola, mas não existe marcação por zona, fechamento explícito de linhas, jockey ou cobertura coordenada.

`OnBallAi` pode chutar ou escolher um companheiro para passe com um intervalo de pensamento. Há suporte básico para avanço dos jogadores de ataque, mas não há árvores de decisão para ultrapassagem, corrida curva, ataque ao espaço ou reação detalhada à linha defensiva.

## 4. Domínio e controle

O código diferencia `controle` e `cabeceio` como ações após contato, mas não identifica superfície corporal. Não existe confirmação implementada para peito, coxa, sola, parte interna ou primeiro toque. As animações foram auditadas no sandbox, porém não estão integradas automaticamente à produção nesta fase.

## 5. Finalizações e cabeceios

Os tipos de trajetória já existem em `MatchSim.Kick`, mas usam um mesmo caminho de contato pendente e não possuem eventos confirmados por clip. Cabeceio é reconhecido no contato alto e atribui a ação `cabeceio`; não há ainda posicionamento/salto/disputa aérea específico nem direcionamento baseado em uma animação de cabeceio confirmada.

## 6. Arquitetura e desempenho

A simulação em arrays de 22 jogadores, sem Rigidbody por atleta, é adequada ao orçamento mobile e facilita testes determinísticos. Os principais riscos são: uso de `Random` em decisões/erros, contato baseado em probabilidades, posse cinemática, falta de separação corporal e possíveis inconsistências quando animação e posição física divergem.

## Dependências e riscos

1. Confirmar visualmente os frames de contato antes de substituir o fallback.
2. Definir volumes e regras de disputa sem introduzir Rigidbody em 22 jogadores.
3. Preservar `MatchSim` como fonte única de posse e trajetória.
4. Testar rebotes, goleiros e reinícios após qualquer mudança na bola.

## Plano recomendado

1. Instrumentação e testes determinísticos da bola atual.
2. Resolver marcadores de contato de passe/chute/reposição.
3. Melhorar recepção com detecção contínua e superfícies classificadas.
4. Adicionar `ContestResolver` para contato corporal e proteção.
5. Adicionar estados defensivos de jockey, contenção e recuperação.
6. Adicionar decisões ofensivas de espaço, ultrapassagem e corrida sem bola.
7. Implementar cabeceios e disputas aéreas com testes dedicados.
8. Medir CPU, alocações e estabilidade com 22 jogadores em Android.

Nenhum arquivo de gameplay foi modificado nesta auditoria.
