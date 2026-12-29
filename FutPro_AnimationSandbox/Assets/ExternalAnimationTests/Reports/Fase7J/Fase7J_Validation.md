# Fase 7J — Validação

`Fase7JTests.cs` foi inspecionado. Ele cobre classificação pura de chapa, sola, primeiro toque, amortecimento, coxa, peito, cabeceio, controle próximo e três cenários de integração com `MatchSim.Step`, incluindo toque pesado sem posse colada.

O teste chama `EditorApplication.Exit(fails)` ao terminar. Como havia uma instância aberta do Editor e a instrução proibia encerrá-la ou iniciar BatchMode em conflito, o método não foi executado nesta sessão.

## Integridade arquitetural

- Não foi encontrado um segundo sistema físico paralelo nos testes.
- A integração usa `MatchSim.ResolveBallContact`/`MatchSim.Step` e preserva os tokens da Fase 7B.
- Nenhum FBX, prefab, gameplay ou controller foi alterado nesta validação.

Status: NÃO EXECUTADO. Os resultados individuais permanecem pendentes de execução segura em uma instância dedicada ou após o usuário fechar o Editor.
