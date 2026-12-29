# Fase 7I.1B — Captura individual

## Resultado

O capturador individual foi adicionado ao `FutProLocomotionGalleryRuntime` e configurado para gerar 12 frames por animação em:

`Assets/ExternalAnimationTests/Reports/Fase7I/IndividualFrames/`

O arquivo atual `Assets/Editor/Fase7I2Tests.cs` não contém chamadas `GetState`; ele percorre corretamente `AnimatorStateMachine.states`. Os erros exibidos anteriormente eram mensagens de uma compilação/cache antigo. Após reiniciar o Editor do sandbox, a Console abriu sem erros C# (apenas avisos de API obsoleta). Nenhuma alteração foi necessária nesse teste.

Nesta sessão, a cena de captura não chegou a executar o ciclo completo após a recompilação, portanto os 48 PNG individuais ainda não foram confirmados no disco.

## Evidência disponível

As quatro imagens conjuntas anteriores permanecem em `VisualFrames/` e comprovam reprodução simultânea, mas não substituem os 12 frames individuais solicitados.

## Métricas técnicas

Os quatro clips têm 1,000 s, 30 FPS e 30 frames, com Avatar Humanoid válido conforme `Fase7I_Results.json`. Root Motion permanece desativado no laboratório. Foot sliding não foi medido: imagens estáticas não são suficientes para essa conclusão.

## Status

Captura individual: PENDENTE. Nenhuma animação foi aprovada artisticamente. Nenhum FBX ou projeto principal foi alterado.
