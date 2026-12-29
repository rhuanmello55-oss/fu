# Fase 7H.8 - Diagnóstico Generic/Humanoid

## Causa

O Contact Lab podia selecionar o clip incorporado do FBX original Generic, porque clips com nomes iguais eram exibidos sem o caminho completo. O bloqueio de compatibilidade funcionava, mas a origem do clip não era suficientemente visível.

## Correção

- Cada item agora mostra [Generic] ou [Human].
- O caminho completo do FBX aparece no dropdown.
- A mensagem de erro informa exatamente o caminho Generic carregado.
- A mensagem de sucesso informa a origem Humanoid.
- A ferramenta continua bloqueando clips Generic no Animator Humanoid.

## Assets esperados

| Teste | Original | Cópia correta |
|---|---|---|
| Kneeing | Kneeing Soccerball.fbx (Generic) | Kneeing Soccerball_Humanoid_Test.fbx |
| Stall | Stall Soccerball.fbx (Generic) | Stall Soccerball_Humanoid_Test.fbx |
| Receive | Receive.fbx (Generic) | Receive_Humanoid_Test.fbx |

Os três testes têm Avatar válido/Humanoid nas cópias. A aprovação visual permanece pendente.
