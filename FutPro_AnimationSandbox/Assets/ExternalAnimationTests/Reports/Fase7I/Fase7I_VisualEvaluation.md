# Fase 7I.1 — Avaliação visual automatizada

## Evidência

Foram capturadas quatro imagens reais durante o Play Mode em `VisualFrames/locomotion_00.png` até `locomotion_03.png`. A galeria mostrou quatro instâncias de `Player_Sandbox` reproduzindo simultaneamente, com câmera e iluminação compartilhadas.

As imagens comprovam reprodução e poses distintas. Elas não permitem confirmar com segurança foot sliding, naturalidade quadro a quadro ou qualidade artística final; por isso nenhuma animação foi aprovada.

| Movimento | Resultado técnico | Evidência visual | Observação | Recomendação |
|---|---|---|---|---|
| Jog Forward Diagonal | Humanoid válido, clip carregado | Capturado na galeria conjunta | Reprodução confirmada; análise fina de contato dos pés pendente | AJUSTAR |
| Run/Sprint | Humanoid válido, clip carregado | Capturado na galeria conjunta | Reprodução confirmada; velocidade e foot sliding não medidos | AJUSTAR |
| Jog Strafe Right | Humanoid válido, clip carregado | Capturado na galeria conjunta | Reprodução confirmada; alinhamento lateral requer inspeção quadro a quadro | AJUSTAR |
| Jog Backward Diagonal | Humanoid válido, clip carregado | Capturado na galeria conjunta | Reprodução confirmada; direção corporal e pés requerem inspeção dedicada | AJUSTAR |

## Limitações

Não foi encontrado Unity Recorder configurado no sandbox. Foram produzidas sequências PNG reais via `ScreenCapture`; nenhum MP4 foi inventado. A avaliação artística definitiva continua pendente de inspeção humana mais próxima.
