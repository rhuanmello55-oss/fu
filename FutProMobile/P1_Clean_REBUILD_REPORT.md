# P1 Clean Rebuild Report

## Origem e destino

- Origem: `C:\Users\rhuan\Desktop\futebol pro mobile\unity\FutProMobile`
- Destino: `C:\Users\rhuan\Desktop\futebol pro mobile\FutPro_VisualAudit_Sandbox\P1_Clean`
- Unity declarado pela origem: `6000.7.1f1`

## Estrutura copiada

Foram copiados diretamente os conteúdos de:

- `Assets` → `P1_Clean/Assets`
- `Packages` → `P1_Clean/Packages`
- `ProjectSettings` → `P1_Clean/ProjectSettings`

Não foi copiada a pasta `Library`, nem caches, logs, `Temp`, `UserSettings` ou soluções geradas.

Contagem de arquivos da origem: **715**.

Contagem final na cópia, incluindo a ferramenta: **717**.

As duas diferenças adicionais são esperadas:

- `Assets/Editor/FutProAudit/FutProVisualAudit.cs`
- `Assets/Editor/FutProAudit/FutProVisualAudit.cs.meta`

## Verificação estrutural

- `P1_Clean/Assets/Assets`: ausente.
- `P1_Clean/Library`: ausente.
- `P1_Clean/Assets/Resources/Player.prefab`: presente.
- `P1_Clean/Assets/Resources/Goalkeeper.prefab`: presente.
- Arquivos `.meta`: preservados.
- GUIDs duplicados na cópia: **0** encontrados nos 378 `.meta` analisados.
- Scripts duplicados pela estrutura `Assets/Assets`: **0**.

## Manifestos SHA-256

- [Manifesto da origem](./_relatorios/P1_Clean_source_sha256.json)
- [Manifesto da cópia](./_relatorios/P1_Clean_copy_sha256.json)

Comparação:

- Arquivos originais correspondentes: hashes iguais.
- Diferenças: somente os dois arquivos da ferramenta adicionados à cópia.
- Assets, Packages e ProjectSettings originais não foram modificados.

## Ferramenta

Instalada em:

`P1_Clean/Assets/Editor/FutProAudit/FutProVisualAudit.cs`

Menu:

`FutPro > Auditoria Visual > Gerar`

Método:

`FutProVisualAudit.Run`

Compilação real no Unity: **NÃO EXECUTADA** neste ambiente, pois o executável do Unity não está instalado. A ferramenta está presente e a estrutura C# foi verificada estaticamente, mas não há declaração de compilação aprovada.

## Estado final

P1_Clean está pronta para ser adicionada ao Unity Hub sem a duplicação `Assets/Assets`. Nenhum modelo, material, animação, prefab original ou configuração do projeto foi corrigido ou alterado nesta etapa.
