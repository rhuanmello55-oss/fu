# FutPro Gameplay Foundation — Plano de Testes

Nenhum teste visual foi executado ainda. Os 13 testes obrigatórios devem ser realizados no Unity Play Mode:

1. Linha reta; 2. diagonal; 3. mudança rápida; 4. aceleração; 5. desaceleração; 6. taxas de FPS; 7. colisão jogador-bola; 8. bola livre; 9. domínio; 10. condução; 11. perda de posse; 12. atributos 88 versus 52; 13. perfis de assistência.

## Execução no Unity

1. Abra o projeto isolado `FutPro_GameplaySandbox`.
2. Aguarde a compilação terminar.
3. No menu `FUT PRO > Gameplay Sandbox > Build Foundation Scene`, construa a cena.
4. Abra `Assets/FutProGameplay/Scenes/FutPro_GameplayFoundation.unity`.
5. Pressione Play.
6. Use WASD/setas; aproxime-se da bola e segure Espaço para tentar dominar.
7. Use o pad virtual na Game View para testar a entrada touchscreen.
8. Observe velocidade, posse, perfil e controle no HUD.

## Critério

Não considerar concluído até observar no Editor movimento responsivo, bola livre, domínio condicionado, perda de posse física e diferença real entre controles 88/52 e perfis implementados. A compilação estática não substitui essa validação.
