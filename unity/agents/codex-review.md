# Revisão do Codex CLI

- Data: 2026-12-27
- CLI: `codex-cli 0.180.0-alpha.5.1`
- Binário: `C:\Users\rhuan\AppData\Local\OpenAI\Codex\bin\d4f3af0af09861c7\codex.exe`
- PATH: o comando `codex` não estava no PATH
- Login: `Logged in using ChatGPT`
- Modo: `codex exec --skip-git-repo-check --ephemeral --sandbox read-only`
- Resultado: exit 0, revisão somente leitura
- Aviso do CLI: a thread estava com `approval: on-request`; `codex exec` rejeitou pedidos de aprovação e seguiu sem interação
- Claude Code: não houve revisão equivalente; o comando `claude` não existe no PATH

O texto abaixo é a última mensagem do Codex, sem edição de conteúdo.

---

**Revisão dos quatro guias auxiliares**, feita em modo somente leitura. O texto lido aparece com problemas de codificação, então confira os arquivos em UTF-8 antes de aplicar as sugestões abaixo.

## 1. O que está sólido

- Os guias deixam explícitos o escopo Unity, a proibição de mexer nas pastas web e o cuidado com arquivos que já pertencem a outro worker.
- Home e cartas têm limites de área claros e orientações para preservar dados reais do catálogo/save e o save do aparelho.
- As restrições de conteúdo original, sem dinheiro real, anúncios ou marcas copiadas, estão alinhadas ao contexto do projeto.
- O guia de build inclui caminhos, método de build, variáveis de ambiente e instruções para não interromper um Editor já aberto.
- `COORDENACAO.md` identifica os arquivos lowercase que já existiam e registra os nomes usados para evitar colisões.

## 2. Gaps, contradições e instruções inseguras

- **A regra inicial de `AGENTS.md` não é atendida pelos guias:** eles mandam ler `CONTRATO.md` e `AGENTS.md`, mas só o guia de home cita ambos. Nenhum deles define claramente um dos quatro papéis de `AGENTS.md` nem como registrar trabalho no `PROGRESSO.md`. Esses papéis também não cobrem bem o trabalho Unity.
- **Trabalho condicionado a um worker sem critério de encerramento:** os guias dizem “enquanto outro worker” ou “somente quando terminar”, mas não definem como confirmar que a área está livre. O guia de build diz para esperar o worker, mas não dá um sinal verificável.
- **Conflito sobre build/teste:** `BUILD-TEST-helper.md` proíbe instalar enquanto o outro worker trabalha, mas `build-test.md` orienta subir `versionCode` e instalar de novo. Sem uma condição comum de liberação, essas instruções podem resultar em build ou instalação concorrente.
- **Escopo de escrita da coordenação:** `COORDENACAO.md` diz para registrar pedidos web em `PROGRESSO.md`, enquanto o usuário determinou que as pastas web fiquem intactas. Escrever no arquivo pode ser aceitável se estiver fora dessas pastas, mas seria melhor declarar isso e restringir a escrita ao registro.
- **Dados potencialmente divergentes:** `CARDS.md` trata `ouro-classico` como nome de destino e `idolo-lendario` como moldura antiga; vale indicar que é orientação provisória até confirmar o mapeamento no código e no catálogo. O `CONTRATO.md` web usa nomes de raridade diferentes em alguns pontos, então o guia deve dizer explicitamente que o mapeamento ali é somente do cliente Unity.
- **Instruções de build podem causar efeitos laterais:** o exemplo grava um log em `Logs`; os comandos ADB incluem captura e cópia de arquivo. São ações operacionais válidas para o papel, mas o guia deveria avisar que são mutações locais e exigir área livre conforme a coordenação. Não informa como lidar com falha nem registrar a evidência.
- **Referência ao APK e ao save:** “reinstalar por cima” é razoavelmente cauteloso, mas falta exigir conferência do serial do aparelho antes de instalar/capturar. A lista de seriais possíveis não garante que o alvo escolhido seja o correto.
- **`COORDENACAO.md` não diferencia leitura de edição** para `unity/client-src`, que é descrito como espelho de leitura/cópia. Os outros guias também divergem sobre se o espelho pode ser alterado.

## 3. Sugestões concretas por arquivo

- **`HOME-UI-helper.md`:** acrescentar no início: “Leia `CONTRATO.md` e `AGENTS.md`; declare que este trabalho é do papel Home UI/Unity, complementar aos papéis web. Registre conclusão e pedidos no `PROGRESSO.md`, sem editar `/logica`, `/telas`, `/cartas` ou HTML/JS.” Definir que só começa a editar quando o worker responsável confirmar a liberação da home. Remover a ambiguidade de “quando o worker da home tiver terminado” com um critério observável. Esclarecer se `unity/client-src` é somente leitura ou pode receber as mesmas mudanças autorizadas.
- **`CARDS.md`:** acrescentar a leitura de `AGENTS.md`, papel responsável e registro de conclusão/pedidos. Dizer que as artes listadas são fontes Unity e não alteram o catálogo ou as molduras web. Reforçar o bloqueio de escrita enquanto o worker de arte estiver ativo e adotar o mesmo sinal de liberação usado no guia de home. Marcar `ouro-classico` e `idolo-lendario` como mapeamento Unity sujeito a validação em `Catalog.FrameOf`, sem extrapolar para a versão web.
- **`BUILD-TEST-helper.md`:** separar “build”, “instalação” e “captura” em passos, e exigir confirmação do serial com `adb devices` antes de qualquer ação no dispositivo. Harmonizar com `build-test.md`: não mudar `versionCode`, instalar nem desinstalar sem worker liberando a área; manter explícita a proibição de apagar save ou usar `pm clear`. Acrescentar que log e captura são arquivos gerados, informar onde ficam e registrar resultado/bugs conforme o papel aplicável. Especificar o que fazer se o Unity já estiver aberto ou o aparelho estiver `offline`, sem forçar encerramento nem selecionar outro alvo automaticamente.
- **`COORDENACAO.md`:** incluir uma regra comum de liberação (“área ocupada até o worker responsável declarar concluída; sem declaração, só leitura e registro de pedido”). Declarar quais áreas podem ser escritas e se `unity/client-src` é leitura ou espelho editável. Explicitar que pedidos à web podem ser anotados apenas em `PROGRESSO.md`, sem tocar nos diretórios web. Incluir a obrigação de ler `CONTRATO.md` e `AGENTS.md` e esclarecer como o registro Unity se encaixa nos papéis já definidos.

## 4. Colisão de nomes no Windows

**Está razoavelmente clara, mas não de forma uniforme.** Os guias de home e build e `COORDENACAO.md` explicam que `HOME-UI.md`/`home-ui.md` e `BUILD-TEST.md`/`build-test.md` colidem por não diferenciarem maiúsculas de minúsculas. A ressalva não aparece em `CARDS.md`, cujo nome não colide com `cards-art.md`. Eu padronizaria a explicação em `COORDENACAO.md` como fonte de verdade e acrescentaria uma referência curta nos dois guias auxiliares afetados: usar os nomes `*-helper.md`, nunca criar ou renomear para os nomes pedidos enquanto os lowercase existirem.
