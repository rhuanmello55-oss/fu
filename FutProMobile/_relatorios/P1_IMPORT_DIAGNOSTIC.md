# P1 — Diagnóstico de Importação

Data: 29/12/2026. Escopo: somente a cópia `FutPro_VisualAudit_Sandbox/P1`.

## Classificação dos erros observados

| Classe | Evidência | Causa |
|---|---|---|
| Importação/GUID | 754 conflitos de GUID no `Editor.log` | A cópia P1 contém `Assets/Assets` além de `Assets`. Os mesmos `.meta` foram indexados duas vezes. |
| Compilação C# | 4014 ocorrências de `error CS` no log | Scripts duplicados em `Assets/Assets/Scripts` e `Assets/Scripts` geram CS0101/definições duplicadas. |
| Importação de estádio | referências a `FutPro_Stadium_Preview_v2.prefab`, `Stadium.prefab` e `Assets/Assets/...` | Afetadas pela estrutura duplicada/GUIDs conflitantes; não há evidência de defeito no personagem. |
| Broken text PPtr | 48 ocorrências | Artefatos de assets duplicados/importados em `Library`; não são prova de dano ao Player. |
| Conexão | 2 `UnityConnectWebRequestException` | Serviço externo/conectividade; não relacionado a malha, Avatar ou compilação da ferramenta. |

## Causa comprovada

A causa principal é a cópia incorreta da estrutura do projeto: P1 possui simultaneamente:

```text
P1/Assets/Resources/Player.prefab
P1/Assets/Assets/Resources/Player.prefab
P1/Assets/Game/Art/Environment/Stadium/Stadium.prefab
P1/Assets/Assets/Game/Art/Environment/Stadium/Stadium.prefab
```

Os arquivos duplicados carregam os mesmos GUIDs. O log confirma conflitos para centenas de assets e erros C# de tipos duplicados. Isso explica os 729 erros relatados sem atribuí-los ao modelo humano.

## Impacto nos personagens

O `Player.prefab` correto existe em `P1/Assets/Resources/Player.prefab`. O `Goalkeeper.prefab` correto existe em `P1/Assets/Resources/Goalkeeper.prefab`. Os hashes dos prefabs P1 e original coincidem, e os GUIDs também coincidem:

- Player GUID: `676e837029b060242a333e1bef3fe960`
- Goalkeeper GUID: `e3cc8551369bf334cae1779d4bd5ecf3`

Não há prova, neste diagnóstico textual, de que esses prefabs ou seus FBXs tenham sido modificados. Porém, a cópia P1 não está em estado confiável para auditoria visual porque o AssetDatabase está em conflito.

O impacto direto em Avatar, SkinnedMeshRenderer, materiais e texturas dos jogadores permanece **NÃO VERIFICADO** até o projeto ser aberto com uma estrutura correta e sem conflitos. Não se deve executar a auditoria visual nesta P1 atual.

## Ferramenta FutProVisualAudit

A ferramenta está em `P1/Assets/Editor/FutProAudit/FutProVisualAudit.cs`, fora da pasta duplicada. Entretanto, a compilação da Assembly-CSharp-Editor está bloqueada pelo conjunto de scripts duplicados da P1. Portanto:

- ferramenta presente: sim;
- compilação real da ferramenta: **NÃO APROVADA**;
- causa: erros C# preexistentes/duplicados da cópia P1;
- erro específico da ferramenta: **NÃO VERIFICADO**, pois a compilação global falha antes de permitir uma conclusão isolada.

## Correções mínimas necessárias

Não foram aplicadas correções nesta etapa. A correção mínima recomendada é reconstruir a cópia P1 a partir da origem, garantindo que o conteúdo de `Assets` seja copiado para `P1/Assets`, não para `P1/Assets/Assets`. Depois disso, instalar novamente apenas `Assets/Editor/FutProAudit/FutProVisualAudit.cs` e executar uma nova abertura no Unity.

Não é recomendado apagar `Library`, reimportar em massa, editar `.meta`, corrigir estádio ou alterar personagens nesta P1. A reconstrução da cópia deve ser feita como operação de sandbox, preservando os originais.

## Recomendação

Não corrigir os assets do estádio. Primeiro obter uma cópia P1 estruturalmente íntegra; então verificar a compilação. Se a ferramenta compilar sem erros e os assets de personagem estiverem resolvidos, executar a auditoria visual dos jogadores antes de investigar o estádio.

P1 não está saudável. Nenhum resultado visual ou conclusão de qualidade de personagem foi declarado.
