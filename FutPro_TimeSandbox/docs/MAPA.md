# MAPA DO PROJETO — FutPro_TimeSandbox

Status: Etapa 1 concluída por auditoria somente leitura.

Escopo exclusivo: `C:\Users\rhuan\Desktop\futebol pro mobile\FutPro_TimeSandbox`.

Auditor: subagente AUDITOR. O Unity Editor não foi aberto, nenhum build foi executado e nenhum arquivo de gameplay foi alterado.

## Verificação

- Caminho confirmado: `C:\Users\rhuan\Desktop\futebol pro mobile\FutPro_TimeSandbox`.
- Existem `Assets`, `Packages`, `ProjectSettings`, `EQUIPE_FUTPRO.md` e `.codex`.
- `EQUIPE_FUTPRO.md` foi lido: uma etapa por vez, um agente gravando por vez, ponto de restauração antes da etapa e aprovação do QA e do usuário jogando.

## Estado auditado

- Unity declarado como `6000.7.1f1`; URP configurado; Input System `6.7.0` instalado.
- `Assets/Game/Scenes/Main.unity` é a única cena ligada à Build Settings.
- A base existente é uma Home Screen: `HomeScreenController.cs`, `HeaderController.cs`, `CarouselController.cs`, `HomeScene3DBuilder.cs`, `GameNavigation.cs` e `PlayerData.cs`.
- `Main.unity` declara `HomeManager` e `MainCamera`, mas usa GUIDs sintéticos (`...01` a `...05`) e não há `.meta` correspondentes no inventário auditado. A ligação Unity é não verificável e possivelmente quebrada.
- `GameNavigation` só altera estado/evento; `StartMatch()` aponta para `Match`, mas não há cena/controlador de partida ligado. Referências opcionais de jogador, estádio, materiais e animação não estão preenchidas.
- Não há bola, gameplay, goleiro, IA, câmera de partida, prefabs, controllers/clips de animação ou testes automatizados.
- A Home parece planejada por código, mas não foi compilada nem executada; não é declarada funcional.

## Duplicidades, ausências e riscos

- `ProjectSettings/InputManager.asset` repete bindings de teclado/joystick, `Submit` e entradas de debug; `activeInputHandler: 2` pode criar ambiguidade.
- `GameNavigation` lista destinos não implementados; somente `Main.unity` está ligada.
- O mapa anterior misturava outros projetos/sandboxes; este mapa considera somente esta pasta.
- Ausência de `.meta` deixa as referências da cena sem identidade verificável.
- Valores da Home estão fixos em código; não há `ScriptableObject` de parâmetros.
- Há uso de `Shader.Find("Standard")` em URP e `FindObjectOfType<Canvas>()`, a validar depois.

## Donos organizacionais

`EQUIPE_FUTPRO.md` não nomeia pessoas por arquivo; esta é a convenção de trabalho:

| Arquivo/categoria | Dono | Responsabilidade |
|---|---|---|
| `EQUIPE_FUTPRO.md` | DIRETOR | Regras, etapas e aprovação |
| `docs/MAPA.md` | AUDITOR / DIRETOR | Mapa e plano |
| `Assets/Game/Scenes/Main.unity` | Cena/UI | Cena inicial e Home |
| `Assets/Game/Scripts/UI/*` | UI | Home |
| `Assets/Game/Scripts/Core/GameNavigation.cs` | Core/UI | Navegação |
| `Assets/Game/Scripts/Data/PlayerData.cs` | Dados | Perfil e atributos |
| `ProjectSettings/*` | Build/Tech | Configuração global |
| `Packages/*` | Tech/Build | Dependências |
| `.codex/agents/*`, `.codex/config.toml` | DIRETOR/pipeline | Papéis e configuração |

## Plano reescrito — Etapa 2: 1x1 com goleiro

Objetivo: cena isolada de teste dentro desta sandbox, sem alterar a partida atual. Só iniciar após aprovação deste plano e ponto de restauração.

### Escopo

- Elenco: meu atacante, um companheiro e um goleiro adversário com IA.
- Uma única bola com `Rigidbody`, diâmetro `0,22 m`, conduzida por toques, sem ímã.
- Campo `105 x 68 m`; gol `7,32 x 2,44 m`.
- Controles de toque e teclado, câmera de teste, gol, bola fora e recomeço.
- Assistência `Manual`, `Semi` e `Assistido`; passe assistido até `25 graus`, chute assistido até `12 graus`.
- Valores ajustáveis em `ScriptableObject`. Animações reprovadas não serão usadas.

### Ordem e gravação

Um agente grava por vez; o DIRETOR integra. Ordem obrigatória:

1. Física: bola, `Rigidbody`, colisões, dimensões e limites.
2. Movimento com sprint: atacante, companheiro, input e câmera.
3. Domínio: posse por contato/toques, condução e bola livre, sem ímã.
4. Passe: Manual, Semi e Assistido.
5. Chute: finalização e trajetória.
6. Goleiro: IA, posicionamento, defesa e reposição.
7. Animação de contato: somente animações aprovadas, sincronizadas às ações.
8. QA: testes jogáveis, regressões, gol, bola fora e recomeço.

### Critérios de aceite jogáveis

- Ao abrir a cena isolada, vejo três jogadores, campo, gol e uma única bola; a partida atual permanece inalterada.
- Consigo mover e sprintar por toque e teclado, com câmera acompanhando.
- A bola responde a contatos/toques, fica livre quando necessário e não é atraída artificialmente.
- Consigo dominar/conduzir, passar ao companheiro e chutar, com resultado visível e repetível.
- Consigo alternar os três perfis; passe não corrige além de `25 graus` e chute além de `12 graus`.
- O goleiro reage com IA, defende ou sofre gol; gol e bola fora interrompem a jogada e permitem recomeço.
- Parâmetros principais são ajustáveis em `ScriptableObject`.
- QA reproduz movimento, sprint, domínio, passe, chute, defesa, gol, bola fora e recomeço.
- O usuário joga e aprova; sem essa aprovação a etapa não termina.

Estado: plano escrito. Não implementado.
