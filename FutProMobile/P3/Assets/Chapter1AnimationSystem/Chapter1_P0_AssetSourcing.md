# FutPro Mobile — Fase 1 — P0 Asset Sourcing

## Escopo e regras

Este documento prepara a aquisição, mas não baixa, compra, importa ou integra assets. A auditoria local encontrou **54 FBXs** no projeto: **16** em `Assets/Game/Animations/Players` (lote principal) e **38** em `Assets/ExternalAnimationTests` (testes/variantes Humanoid e Generic). Nenhum asset externo foi promovido para produção.

Fontes consultadas em 2026-12-29:

- [Unity Asset Store — Soccer Animations Pack](https://assetstore.unity.com/packages/3d/animations/soccer-animations-pack-289758)
- [Unity Asset Store Terms / EULA](https://unity.com/legal/as-terms)
- [Unity Asset Store EULA FAQ](https://assetstore.unity.com/browse/eula-faq)
- [Rokoko — Motion Library](https://www.rokoko.com/products/motion-library)
- [Rokoko — Getting Started / Motion Library](https://support.rokoko.com/hc/en-us/articles/4410021327121-Getting-Started-Rokoko-Studio-Motion-Library)
- [Rokoko — Pricing and export/licensing overview](https://www.rokoko.com/pricing)
- [ActorCore — Content EULA](https://actorcore.reallusion.com/eula)

## 1. Inventário local completo

### Assets principais — 16 FBXs

`Dribble`, `Goalie Throw`, `Goalkeeper Body Block`, `Goalkeeper Catch`, `Goalkeeper Diving Save`, `Goalkeeper Idle`, `Goalkeeper Sidestep`, `Header Soccerball`, `Kick Soccerball`, `Offensive Idle`, `Receive Soccerball`, `Soccer Idle`, `Soccer Pass`, `Soccer Tackle`, `Standing Up`, `Strike Foward Jog`.

Todos estão no diretório `Assets/Game/Animations/Players` e foram auditados como Humanoid válidos.

### Assets de teste — 38 FBXs

`08_Side_Foot_Kick_iclone`, `08_Side_Foot_Kick_iclone_Humanoid_Test`, `09_Power_Kick_iclone`, `09_Power_Kick_iclone_Humanoid_Test`, `15_Goalkeeper_Save_01_iclone`, `15_Goalkeeper_Save_01_iclone_Humanoid_Test`, `Fallen Idle`, `Fallen Idle_Humanoid_Test`, `Goalkeeper Directing`, `Goalkeeper Directing_Humanoid_Test`, `Goalkeeper Miss`, `Goalkeeper Miss_Humanoid_Test`, `Goalkeeper Scoop`, `Goalkeeper Scoop_Humanoid_Test`, `Jog Backward Diagonal`, `Jog Backward Diagonal_Humanoid_Test`, `Jog Forward Diagonal`, `Jog Forward Diagonal_Humanoid_Test`, `Jog Strafe Right`, `Jog Strafe Right_Humanoid_Test`, `Kneeing Soccerball`, `Kneeing Soccerball_Humanoid_Test`, `Kneeing`, `Move_get_up_from_the_ground`, `Move_get_up_from_the_ground_Humanoid_Test`, `Receive`, `Receive_Humanoid_CopyPlayerAvatar`, `Receive_Humanoid_CreateAvatar`, `Receive_Humanoid_Test`, `Run_sprint`, `Run_sprint_Humanoid_Test`, `Soccer Spin`, `Soccer Spin_Humanoid_Test`, `Soccer Trip`, `Soccer Trip_Humanoid_Test`, `Stall Soccerball`, `Stall Soccerball_Humanoid_Test`, `Stall_Humanoid_Test`.

Os pares `*_Humanoid_Test` foram criados para investigação e possuem relatórios técnicos anteriores, mas vários originais são Generic. Eles não devem ser tratados como assets de produção nem como licenciados sem verificar a origem/licença individual.

## 2. Opções de sourcing

### Opção recomendada: Unity Asset Store — Soccer Animations Pack

**Cobertura anunciada:** walk, run, sprint, ações de chute/passe, tackle, header e ações de goleiro. A página informa 28 animações, personagem rigado e compatibilidade com Unity 2022.3.29; o formato de distribuição é pacote Unity, não uma promessa de FBX individual independente.

**Movimentos P0 potencialmente cobertos:** walk, run, sprint, possivelmente start kick/foot kick; a página não confirma explicitamente start running, stop running, acceleration, deceleration, strafe, backpedal, turn ou direction change.

**Compatibilidade:** Unity compatível declarada com Built-in/URP/HDRP em 2022.3.29. Deve ser testado no Unity 6000.7.1f1 e retargetado para o Avatar do `Player.prefab`; não assumir que o personagem incluído tem a mesma escala/postura.

**Licença:** a página informa Standard Unity Asset Store EULA e licença Single Entity. A EULA permite uso comercial quando o asset está embutido em um produto licenciado e as licenças apropriadas foram obtidas; não permite redistribuir o asset bruto como produto. Confirmar a licença aplicável à entidade/equipe antes da compra.

**Decisão:** melhor candidato único para reduzir mistura de estilos, sujeito a inspeção de preview, confirmação de exportação/retarget e compra autorizada. Não comprar ainda.

### Opção complementar: Rokoko Motion Library

**Cobertura:** biblioteca ampla de mocap; o catálogo deve ser filtrado por `walk`, `run`, `sprint`, `start`, `stop`, `strafe`, `backpedal` e `turn`. A documentação oficial informa exportação de assets adquiridos como `.FBX` contendo o movimento no esqueleto e possibilidade de uso em Unity/Blender/Unreal.

**Compatibilidade:** FBX é adequado ao pipeline, mas cada clip precisa ser retargetado para o mesmo Humanoid Avatar do FutPro, com escala, orientação, root in-place e loop revisados. A página do catálogo não prova que cada asset seja futebolístico ou já esteja pronto para o rig do FutPro.

**Licença:** a documentação informa que parte da biblioteca é gratuita e parte é paga; a página de planos afirma uso em projetos comerciais para assets da Motion Library, mas os termos do asset específico continuam determinantes. “Visualizar” ou “acesso ao catálogo” não equivale a licença de redistribuição comercial.

**Decisão:** segunda opção para preencher clips isolados, especialmente start/stop/turn/direction change, apenas após confirmar a página/licença do clip específico.

### Opção de produção original

**Cobertura:** a opção mais consistente para todos os 13 movimentos P0, especialmente aceleração, desaceleração, turns, strafe bilateral e direction change.

**Requisitos de contrato:** cessão/licença comercial explícita para jogo mobile; entrega de FBX, rig Humanoid ou esqueleto retargetável documentado, vídeo de referência, FPS, escala, orientação, loop flag e autorização para edição/retarget. A produção deve ser feita como uma família única para evitar diferenças de passada e postura.

**Decisão:** preferida se o pacote da Asset Store não oferecer os clips direcionais e de transição necessários.

### Opção não aprovada sem investigação adicional: ActorCore

O EULA oficial descreve licença comercial limitada para conteúdo integrado/compilado em jogos e proíbe redistribuir o conteúdo como asset standalone; algumas modalidades podem exigir direitos adicionais. Não há, nesta auditoria, um pacote oficial de futebol P0 confirmado nem prova de que os clips sejam in-place e consistentes com o FutPro.

**Decisão:** fonte potencial para clips genéricos, não seleção principal para este lote sem identificar o produto, licença aplicável e compatibilidade real.

### Opções não aprovadas: pacotes avulsos e downloads genéricos

Resultados de marketplaces, páginas agregadoras e pacotes não oficiais não foram selecionados. Uma descrição “FBX”, “Humanoid” ou “commercial use” não substitui EULA verificável, origem do movimento, rig consistente e direito de embutir em jogo comercial.

## 3. Matriz de movimentos e sourcing

| Movimento | Local atual | Melhor fonte candidata | Situação |
|---|---|---|---|
| Walk | Ausente no lote principal | Soccer Animations Pack; produção original | Adquirir/produzir |
| Run natural | `Strike Foward Jog.fbx` é provisório | Soccer Animations Pack; produção original | Adquirir/produzir dedicado |
| Sprint | Ausente no lote principal | Soccer Animations Pack; Rokoko/produção | Adquirir/produzir |
| Start Running | Ausente | Rokoko clip específico ou produção original | Adquirir/produzir |
| Stop Running | Ausente | Rokoko clip específico ou produção original | Adquirir/produzir |
| Acceleration | Ausente | Produção original preferida | Produzir/adquirir dedicado |
| Deceleration | Ausente | Produção original preferida | Produzir/adquirir dedicado |
| Turn Left | Ausente | Produção original; Rokoko clip específico | Produzir/adquirir |
| Turn Right | Ausente | Produção original; Rokoko clip específico | Produzir/adquirir |
| Strafe Left | Ausente | Produção original; pacote só se confirmar bilateral | Produzir/adquirir |
| Strafe Right | Apenas teste externo `Jog Strafe Right` | Pacote/licença verificada ou produção original | Não promover o teste atual |
| Backpedal | Apenas teste externo diagonal | Produção original ou clip específico | Adquirir/produzir |
| Direction Change | Ausente | Produção original preferida | Produzir/adquirir |

## 4. Critérios de compatibilidade antes da seleção final

Para cada pacote candidato, solicitar/confirmar antes de qualquer compra:

1. Clip em FBX ou exportação FBX autorizada.
2. Rig Humanoid mapeável ao Avatar do `Player.prefab`.
3. Unity 6 importável sem depender de plugin proprietário em runtime.
4. Escala e orientação comparáveis a `Soccer Idle.fbx`.
5. Walk/run/sprint com ciclos realmente fechados.
6. Start/stop/acceleration/deceleration com poses de entrada e saída compatíveis.
7. Strafe esquerdo e direito distintos, não apenas o mesmo clip renomeado.
8. Backpedal direto, não diagonal disfarçado.
9. Direction change com apoio claro e sem rotação instantânea do root.
10. Root motion documentado e in-place quando destinado à simulação controlada.
11. Licença que permita uso comercial em jogo mobile, edição/retarget e integração no produto final.
12. Permissão para todos os membros/entidades que participarão do projeto.

## 5. Seleção recomendada

1. Solicitar avaliação/licença do **Unity Asset Store — Soccer Animations Pack** como pacote-base, porque é a única opção encontrada que declara explicitamente walk, run, sprint e ações de futebol em um conjunto único.
2. Usar **Rokoko Motion Library** apenas para lacunas direcionais/transicionais que o pacote-base não cobrir, verificando a licença do clip individual.
3. Encomendar **produção original** para acceleration, deceleration, turns, strafe bilateral e direction change se não houver um único pacote consistente para todos.
4. Manter todos os 38 FBXs externos atuais como referências de laboratório, sem promoção automática para produção.

## 6. Lista exata que ainda precisa ser produzida ou adquirida

Mesmo considerando o pacote candidato, estes movimentos ainda precisam ser confirmados por asset licenciado e aprovados no laboratório:

- `Player_Walk_Forward.fbx`
- `Player_Run_Forward.fbx`
- `Player_Sprint_Forward.fbx`
- `Player_Run_Start.fbx`
- `Player_Run_Stop.fbx`
- `Player_Run_Acceleration.fbx`
- `Player_Run_Deceleration.fbx`
- `Player_Turn_Left.fbx`
- `Player_Turn_Right.fbx`
- `Player_Strafe_Left.fbx`
- `Player_Strafe_Right.fbx`
- `Player_Backward.fbx`
- `Player_Direction_Change.fbx`

Esses são nomes de requisitos, não arquivos existentes. Nenhum deve ser criado como placeholder ou substituir os 16 FBXs atuais antes de autorização.

## Estado final

Nenhum download, compra, importação ou modificação foi realizado. O laboratório, os 16 FBXs, scripts, controllers e prefabs permanecem intactos.
