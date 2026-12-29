# Equipe IA — FutProMobile

Esta pasta é a documentação compartilhada da equipe de agentes para o projeto FutProMobile.

## Estado verificado

- Codex encontrado em `C:\Users\rhuan\.codex`.
- Configuração ativa: `C:\Users\rhuan\.codex\config.toml`.
- Não existe `C:\Users\rhuan\.codex\agents`.
- A configuração ativa não contém uma seção ou schema para agentes persistentes personalizados em TOML.
- A sessão Codex atual possui colaboração real por subagentes (`spawn_agent`, `send_message`, `followup_task`), mas esses agentes são criados por tarefa e não ficam registrados como seis agentes globais permanentes.

Consequentemente, os seis papéis abaixo estão documentados como perfis operacionais reutilizáveis. Não foram criados arquivos fictícios em `%USERPROFILE%\.codex\agents` nem foi alterado o `config.toml`.

## Projetos protegidos

- Principal: `C:\Users\rhuan\Desktop\futebol pro mobile\unity\FutProMobile`
- Sandbox: `C:\Users\rhuan\Desktop\futebol pro mobile\FutPro_AnimationSandbox`

Nenhum deles foi modificado nesta preparação.

## Como usar

O agente principal deve abrir uma tarefa, definir o escopo e delegar somente análises independentes. Cada subagente recebe um perfil de `Responsabilidades_dos_Agentes.md`, trabalha em leitura por padrão e devolve evidências. O agente principal reconcilia os resultados e autoriza qualquer implementação separadamente.
