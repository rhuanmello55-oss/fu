# Fase 7I.7.1 — Auditoria independente da implementação atual

**Escopo:** leitura dos arquivos informados, versões anteriores e documentação. Nenhum arquivo do sandbox ou do projeto principal foi alterado; nenhuma Unity foi fechada/reiniciada e nenhum BatchMode foi iniciado.

## Veredito executivo

A implementação informada pelo OpenCode **não pode ser considerada compilada, executada ou medida com sucesso**. Há erros de API/tipo que provavelmente impedem a compilação e falhas de fluxo que, mesmo corrigindo a compilação, fazem a ferramenta coletar repetidamente a mesma pose em vez de amostrar o clip selecionado.

## Arquivos e duplicações

Implementação nova:

- `Assets/Editor/AnimationMeasurementLab.cs`
- `Assets/Editor/AnimationMeasurementSetup.cs`

Versões anteriores ainda presentes:

- `Assets/Editor/FutPro/AnimationMeasurementLab.cs`
- `Assets/Editor/FutPro/MeasurementDataModels.cs`
- `Assets/Editor/FutPro/AnimationClipAnalyzer.cs`
- `Assets/Editor/FutPro/MeasurementReportGenerator.cs`

Há duas janelas com o mesmo menu `Tools/FutPro/Animation Measurement Lab`, em namespaces diferentes. Há também duas classes `AnimationMeasurementSetup`, uma global e outra dentro de `FutPro.EditorTools`. Não é colisão de nome C# por namespace, mas é duplicação de responsabilidade e pode causar comportamento inconsistente.

## Problemas de compilação prováveis

1. `HumanAvatar` é usado nos dois scripts novos, mas não existe declaração em `Assets`. A API Unity retorna `Avatar` de `AvatarBuilder.BuildHumanAvatar`; não existe tipo Unity padrão `HumanAvatar` correspondente.
2. `[MenuItem("Tools/FutPro/Animation Measurement Lab")]` foi aplicado diretamente à classe e também ao método `ShowWindow`. O atributo deve ficar no método estático; a aplicação na classe é inválida ou não produz menu válido.
3. `AvatarBuilder.BuildHumanAvatar(currentClip)` e `BuildHumanAvatar(clip)` usam um `AnimationClip` onde a API exige `HumanDescription` e uma hierarquia compatível. Esse caminho não cria um Avatar válido a partir de um clip isolado.
4. O bloco `#if UNITY_EDITOR` do helper separado tem estrutura suspeita e precisa ser confirmado pelo compilador.

Não foi executada compilação Unity para não interferir em instâncias abertas; estes itens são diagnóstico estático.

## Falha funcional central: o clip não é amostrado

`SetupPreview()` cria um `GameObject` vazio com `Animator`, sem modelo, sem hierarquia de ossos e sem controller. `UpdateFrameData()` lê o Animator, mas nunca chama `AnimationMode.SampleAnimationClip`, `AnimationClip.SampleAnimation`, `Animator.Play`/`Update` ou equivalente usando `sampleTime`. Avançar frames não altera a pose.

`MeasureClip()` calcula índices de amostra, mas chama `UpdateFrameData()` sem colocar o Animator no tempo correspondente. Portanto, mesmo compilando, a coleta tende a repetir zeros ou a mesma pose inicial. A documentação afirma que quatro clips foram medidos, mas isso não é comprovado por arquivos de saída presentes.

## Auditoria matemática

### Root displacement

`rootEnd - rootStart` é matematicamente correto apenas para as amostras coletadas; como a pose não é atualizada, não representa o movimento do asset.

### Quadril e pés

`GetBoneTransform(...).localPosition` é relativo ao pai imediato. O código usa `previewAnimator.transform.TransformPoint(localPosition)`, ignorando transformações do próprio osso e de todos os pais. Isso não é posição mundial real. A posição correta exige avaliar a hierarquia e ler `boneTransform.position` após amostrar o clip.

### Foot sliding

Subtrair a trajetória do root é uma tentativa válida para remover transladação simples, mas ignora rotação, escala, orientação do root e movimento dos pais. Os dois pés usam o mesmo critério baseado apenas na variação vertical do quadril; não há altura do pé em relação a chão explícito, velocidade vertical do pé ou continuidade mínima.

`leftFootSlide`/`rightFootSlide` são médias por frame de apoio, não deslocamento acumulado nem velocidade. O limiar padrão de 0,001 m é arbitrário. Há riscos de falsos positivos e negativos.

### Loop

O erro compara início/fim das trajetórias amostradas. Não separa pose relativa ao root de root motion. Um locomotor pode fechar a pose e avançar metros legitimamente; o delta mundial do root não prova loop inválido.

### Dados por frame e relatórios

`CollectFrameData()` grava os mesmos valores atuais (`leftFootWorldPos`, `rightFootWorldPos`, `hipWorldPos`, `rootPositionWorld`) para todos os índices. O CSV repetiria a última pose em todas as linhas. O apoio no CSV é reconstruído como `f < supportFramesLeft`, marcando os primeiros frames, não os frames realmente classificados.

## Run/Sprint

O script não mede de forma verificável `Run_sprint_Humanoid_Test.fbx`. A busca por nome pode confundir clips incorporados e não registra GUID, caminho completo ou Avatar associado. A duração precisa ser lida diretamente do clip Unity (`AnimationClip.length` e `frameRate`) e comparada ao FBX bruto separadamente. A divergência de 0,633 s bruto contra 1,000 s Humanoid permanece sem resolução.

## Consistência dos relatórios

Não foi encontrada a pasta `Assets/ExternalAnimationTests/Reports/Fase7I/MeasurementLab/` com JSON, CSV e Markdown gerados no sandbox durante esta auditoria. A documentação contém exemplos e afirmações de sucesso, mas exemplos não são resultados executados.

- Ferramenta implementada: **sim, arquivos existem**.
- Ferramenta compilada: **não confirmado; há erros prováveis**.
- Ferramenta executada: **não confirmado**.
- Quatro clips medidos: **não confirmado**.
- Métricas confiáveis: **não**.

## Correções necessárias

1. Unificar as duas versões da ferramenta e remover a duplicação de menu/classe após autorização.
2. Usar `Avatar`, não `HumanAvatar`, e usar o Avatar válido do `Player_Sandbox`.
3. Instanciar uma cópia temporária real do prefab com hierarquia e Animator.
4. Aplicar `AnimationMode.SampleAnimationClip` ao GameObject no tempo de cada amostra.
5. Ler `boneTransform.position` após avaliar a hierarquia completa.
6. Usar chão explícito, altura do pé, velocidade vertical do pé, velocidade relativa ao root e persistência temporal.
7. Registrar frames reais, caminhos, GUIDs, Avatar e clip em cada linha.
8. Validar `Run_sprint_Humanoid_Test` diretamente no Unity, sem usar o preview KinemIQ.

## Recomendação

Não usar a ferramenta atual para aprovar ou rejeitar animações. Ela pode servir como rascunho de interface, mas números produzidos antes das correções devem ser classificados como **não verificados**. Qualquer implementação corretiva aguarda autorização.
