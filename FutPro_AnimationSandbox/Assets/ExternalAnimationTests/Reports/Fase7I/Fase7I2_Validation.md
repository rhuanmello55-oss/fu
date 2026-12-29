# Fase 7I.2 — Validação

## Instâncias Unity

Foi encontrada uma instância visível do Unity 6000.7.1f1 com o projeto `FutPro_AnimationSandbox` aberto. Outras instâncias sem título visível também estavam em execução; não foram encerradas e nenhum BatchMode foi iniciado.

## Setup do controller

`Fase7I2Setup.AddLocomotionStates` usa `Assets/Resources/Player.controller`, procura estados existentes antes de adicionar e salva o asset. A lógica é idempotente: `FindState` ignora `Walk`, `Jog`, `Sprint`, `Lateral` e `Backward` já presentes. Os clips apontados são as quatro cópias Humanoid da Fase 7I; `Walk` e `Jog` compartilham o clip Jog Forward Diagonal por decisão explícita do setup.

O método não foi executado nesta sessão porque termina com `EditorApplication.Exit`, o que encerraria a instância aberta do usuário. Portanto, não foi declarado que o controller foi alterado ou salvo nesta validação.

## Testes 7I.2

`Fase7I2Tests.Run` foi lido e contém verificações de bandas de velocidade, histerese, lateral/backward, mudança de direção, parada rápida, posse/dribble, precedência de passe/chute/desarme, mapeamento de estados e goleiro. Não foi executado devido ao `EditorApplication.Exit` interno e à regra de não fechar a instância aberta.

Status: NÃO EXECUTADO nesta sessão.
