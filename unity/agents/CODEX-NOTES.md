# Notas do Codex — revisão dos agentes auxiliares

- Data: 2026-12-27
- Fonte: Codex CLI `codex-cli 0.180.0-alpha.5.1`
- Executável: `C:\Users\rhuan\AppData\Local\OpenAI\Codex\bin\d4f3af0af09861c7\codex.exe`
- Comando: `codex exec --skip-git-repo-check --sandbox read-only --ephemeral`
- Modelo informado pelo CLI: `gpt-6-luna`
- Pedido: revisão curta dos papéis Home UI, Cards, Build/Test e Coordination
- Observação: o Codex recebeu a restrição temporária de não editar C#, Resources, ProjectSettings nem o APK enquanto outro worker estiver nesses arquivos. Os guias `home-ui.md`, `cards-art.md` e `build-test.md` continuam valendo depois que essa área ficar livre.

## Resposta do Codex

[PELICAN] Revisão dos papéis auxiliares do FUT PRO MOBILE

### 1. Home UI
- **Objetivo:** implementar e ajustar a tela inicial no cliente Unity.
- **Pode alterar:** arquivos de interface da home dentro de `unity/FutProMobile`.
- **Não pode alterar:** scripts C#, `Resources`, `ProjectSettings`, APK ou arquivos da versão web.
- **Risco de conflito:** pode disputar cenas, prefabs ou assets de UI com quem estiver implementando a home em paralelo.
- **Recomendações:** delimitar os arquivos sob responsabilidade antes de começar; avisar a coordenação sobre dependências ou mudanças necessárias fora dessa área.

### 2. Cards
- **Objetivo:** preparar e instalar cartas com conteúdo visual original.
- **Pode alterar:** arte e arquivos de cartas no escopo Unity definido pelos guias.
- **Não pode alterar:** scripts C#, `Resources`, `ProjectSettings`, APK ou conteúdo que use nomes, rostos, clubes, escudos, ligas ou marcas reais.
- **Risco de conflito:** pode sobrescrever assets ou configurações de importação usados por outro worker.
- **Recomendações:** usar nomes de arquivos únicos e combinar a pasta de destino; manter um registro curto dos assets adicionados e suas dependências.

### 3. Build/Test
- **Objetivo:** verificar o cliente Unity e registrar problemas de build ou execução.
- **Pode alterar:** relatórios de teste e documentos de acompanhamento previstos nos guias.
- **Não pode alterar:** código, `Resources`, `ProjectSettings`, APK ou arquivos de implementação; não deve introduzir anúncios ou pagamentos.
- **Risco de conflito:** uma compilação durante mudanças paralelas pode refletir um estado incompleto ou gerar artefatos que confundem o worker responsável pelo APK.
- **Recomendações:** registrar commit/estado e configuração usados em cada teste; separar falhas reproduzíveis de problemas causados por alterações ainda em andamento.

### 4. Coordination
- **Objetivo:** organizar dependências, escopo e integração entre os três papéis.
- **Pode alterar:** guias e registros de coordenação em `unity/agents`, conforme as permissões do projeto.
- **Não pode alterar:** implementação Unity, APK, conteúdo da versão web ou arquivos pertencentes a outro papel sem alinhamento.
- **Risco de conflito:** orientações vagas ou mudanças de escopo podem levar workers a editar os mesmos arquivos.
- **Recomendações:** manter uma lista explícita de responsáveis por arquivo; registrar pedidos entre papéis e conflitos no guia compartilhado.

### Recomendações gerais
- Confirmar o escopo e os arquivos reservados antes de cada worker começar.
- Tratar `unity/FutProMobile` como único cliente deste fluxo; deixar `/logica`, `/telas` e `/cartas` fora do trabalho.
- Não tocar em C#, `Resources`, `ProjectSettings` nem no APK, conforme o limite informado.
- Usar somente conteúdo original e moedas fictícias (`coins`, `gems`, `footPoints`).
- Integrar mudanças em etapas e avisar quando arquivos compartilhados forem editados.
- Registrar pendências e pedidos a outros papéis em um ponto comum de acompanhamento.
