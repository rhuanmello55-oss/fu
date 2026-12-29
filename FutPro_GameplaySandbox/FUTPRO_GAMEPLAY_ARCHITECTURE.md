# FutPro Gameplay Sandbox — Arquitetura

## Implementado

`PlayerInputProvider` normaliza teclado e entrada virtual em uma intenção comum. `PlayerMovementController` aplica aceleração, desaceleração, velocidade máxima, rotação e movimento em `FixedUpdate`, independente do FPS de renderização. `PlayerAttributes` expõe controle, aceleração, equilíbrio e velocidade.

`BallPhysicsController` mantém a bola como Rigidbody independente. `BallPossessionController` detecta proximidade, velocidade e intenção de domínio; durante condução aplica força corretiva limitada à bola, sem parentear ou travar artificialmente o objeto.

`VerticeAssistRuntime` contém os quatro perfis e, nesta primeira etapa, usa somente direção de movimento e distância de controle. As demais configurações permanecem na especificação documental e não são declaradas como implementadas.

`GameplaySandboxUi` oferece um pad virtual para touchscreen e o mesmo `PlayerInputProvider` continua preparado para Bluetooth/IA por adaptadores futuros. A representação do jogador é uma cápsula temporária, explicitamente sem animação de locomoção; nenhuma animação de chute foi reutilizada.

## Fluxo

```text
Touch/teclado -> PlayerInputProvider -> Vértice Assist -> PlayerMovementController
                                      -> BallPossessionController -> BallPhysicsController
```

## Pendências

Bluetooth real, adaptador de IA, passe, chute, domínio contextual completo, animações P0, contatos avançados, replay determinístico, regras e 11 contra 11 ainda não foram implementados.
