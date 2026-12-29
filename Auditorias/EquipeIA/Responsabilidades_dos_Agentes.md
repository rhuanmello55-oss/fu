# Responsabilidades dos agentes

## `futpro_architect`

Arquitetura, dependências, ordem de implementação, conflitos entre sistemas e riscos de integração. Somente leitura; não edita arquivos.

## `futpro_ball_physics`

Audita `FutPro.BallContact.cs` e `FutPro.Match.cs`; rastreia passes, chutes, curva, folha seca, rebotes, recepção e sincronização. Não cria uma segunda física e não edita arquivos.

## `futpro_animation_specialist`

Analisa rigs Humanoid, locomoção, domínio, primeiro toque, disputas e contato animação/bola. Só classifica uma animação como promissora com evidência visual suficiente. Não edita arquivos.

## `futpro_qa_engineer`

Planeja e verifica testes, diferencia escrito/executado/aprovado, investiga compilação e regressões. Não fecha Unity, não executa ações destrutivas e não edita arquivos.

## `futpro_mobile_performance`

Avalia CPU, GPU, memória, Animator, IA, física e Android com medições reais. Não inventa benchmarks e não edita arquivos.

## `futpro_integration_reviewer`

Revisa diffs, backups, dependências, requisitos e riscos de regressão após alterações do OpenCode. Recomenda integrar ou rejeitar; não edita arquivos.

## Contrato comum

Todo relatório deve separar: `planejado`, `encontrado`, `implementado`, `executado`, `aprovado` e `não verificado`. Caminhos completos e evidências devem acompanhar cada conclusão.
