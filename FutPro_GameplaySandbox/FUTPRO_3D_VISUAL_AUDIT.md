# FutPro Mobile — Auditoria de Assets Visuais 3D

Status: auditoria somente leitura. Nenhum projeto, asset ou protótipo foi alterado.

## Resumo

O projeto principal contém a base visual reutilizável mais importante: `Assets/Resources/Player.prefab`, `Assets/Resources/Goalkeeper.prefab`, 16 FBXs Humanoid de jogadores/goleiros e um conjunto de ambiente de estádio com modelos, materiais e texturas. O sandbox de animações contém cópias equivalentes para laboratório. O `FutPro_GameplaySandbox` não possui modelos humanos, prefabs de jogador, FBXs ou materiais 3D; sua representação atual é composta por primitivas e deve permanecer temporária.

## Inventário por projeto

### FutProMobile

**Personagens e animação**

- `Assets/Resources/Player.prefab` — prefab humanoide reutilizável, referência de apresentação e gameplay futura.
- `Assets/Resources/Goalkeeper.prefab` — prefab de goleiro reutilizável.
- `Assets/Resources/Player.controller` e `Goalkeeper.controller` — controllers existentes.
- `Assets/Game/Animations/Players/*.fbx` — 16 FBXs principais: idle, jog, dribble, recepção, passe, chute, cabeceio, tackle, recovery genérico e ações de goleiro.
- Os FBXs principais foram auditados como Humanoid válidos, 30 FPS; a aprovação visual definitiva continua pendente conforme a auditoria independente.

**Ambiente**

- `Assets/Game/Art/Environment/Stadium/` contém `Stadium.prefab`, seis FBXs de campo/arquibancada/cobertura/luzes/traves/anúncios, materiais `Mat_Grass`, `Mat_Concrete`, `Mat_Steel`, `Mat_Light`, `Mat_WhiteLine` e texturas albedo/normal/roughness.
- `Assets/Game/Prefabs/Stadium/MeridianoFC_Stadium.prefab` e `Assets/Resources/Stadium/MeridianoFC_Stadium.prefab` também existem; devem ser tratados como variantes de produção até uma comparação de referências ser feita.
- Há cenas de preview de estádio e imagens de evidência, mas não constituem uma base final de gameplay sem validação de escala, colisão, iluminação e desempenho.

**Equipamentos e uniformes**

- Não foram encontrados FBXs específicos de chuteiras, meias, uniformes 3D ou acessórios humanos separados no inventário consultado.
- Existem imagens de personagens/cartas em `Assets/Game/Art/Characters`, mas são recursos 2D e não substituem um modelo humano 3D.

### FutPro_AnimationSandbox

- Reutiliza `Assets/Resources/Player.prefab` e `Goalkeeper.prefab` para o laboratório.
- Contém os 16 FBXs de animação em `Assets/Game/Animations/Players` e 38 FBXs externos em `Assets/ExternalAnimationTests`.
- Os FBXs externos são material de teste; o Sprint Humanoid foi reprovado visualmente por deformação e não deve ser promovido.
- Contém cenas isoladas de laboratório e comparação de Avatars.
- Não foi encontrado um pacote separado de uniformes, chuteiras ou modelos humanos adicionais além dos prefabs/FBXs já citados.

### FutPro_GameplaySandbox

- Não possui FBXs, prefabs humanos, Avatars, materiais ou texturas 3D próprios.
- A cena usa uma cápsula lógica com filhos primitivos coloridos como `Temporary Player Representation`.
- A bola, o campo e os materiais da cena são gerados pelo builder e são protótipos de teste, não padrão visual de produção.

## Classificação de reutilização

| Recurso | Reutilização futura | Condição |
|---|---|---|
| `Player.prefab` | Alta | Validar malha, materiais, escala, Avatar e desempenho no sandbox de gameplay |
| `Goalkeeper.prefab` | Alta | Validar silhueta, equipamento e compatibilidade com saves |
| 16 FBXs principais | Alta para animação/laboratório | Não considerar visualmente aprovados; Sprint externo continua reprovado |
| `Stadium.prefab` / MeridianoFC | Média/alta para ambiente | Usar somente após validar escala, colisores, materiais e Android |
| Materiais/texturas de estádio | Alta para campo/ambiente | Converter e otimizar para o pipeline URP alvo |
| FBXs externos | Baixa/provisória | Permanecem testes; não copiar para produção automaticamente |
| Primitivas do GameplaySandbox | Nenhuma como visual final | Manter apenas como fallback diagnóstico |

## Lacunas comprovadas

1. Não há pacote dedicado de uniforme, chuteira, meia e acessórios 3D separado.
2. Não há uma variante visual de jogador de produção validada especificamente para Android.
3. Não há LODs, atlas de materiais ou variantes mobile comprovadas para personagens.
4. Não há um prefab humano visual desacoplado da lógica do `Player.prefab` especificamente para o GameplaySandbox.
5. A compatibilidade visual do Sprint permanece bloqueada pela deformação de retargeting.

## Conclusão

A prioridade correta é validar e desacoplar o `Player.prefab` humano existente, preservando a lógica do GameplaySandbox. O estádio e seus materiais já oferecem uma base útil, mas não devem ser expandidos antes da validação do personagem humano, como solicitado.
