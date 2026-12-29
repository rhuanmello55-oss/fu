# MAPA TÉCNICO — FutPro Mobile (Meridiano FC — VÉRTICE)

> **Engine:** Unity `6000.7.1f1` (Android Mobile, URP)  
> **Instância ativa:** Unity Editor já aberto em `FutProMobile - StadiumPreview - Android - Unity 6.7 LTS (6000.7.1f1) <DX12>` (não abrir segunda instância).

---

## 1. Mapa de Trabalho dos Agentes (Preservação)

| Frente | Responsável | Onde está no projeto | Regra |
|---|---|---|---|
| **Sistema de Animações** | **Codex** | `Assets/Game/Animations/Players/` (16 FBXs), `Assets/Editor/PlayerAnimationArchitectureTests.cs`, `FutProAnimationContactLab.cs`, cenas `__TemporaryAnimation*` | Não sobrescrever nem editar simultaneamente. |
| **Estádio 3D** | **OpenCode** | `Assets/ExternalAnimationTests/Stadium/Scenes/StadiumPreview.unity`, `Assets/Game/Art/Materials/StadiumMaterials.cs`, `Assets/Game/Editor/StadiumConfigurator.cs`, `Assets/Editor/Stadium*.cs` | Não interromper nem apagar; integrar via Prefab/Scene. |
| **Direção de Arte** | **Grok** | Identidade **Meridiano FC — VÉRTICE**, paleta, materiais URP e referências de apresentação | Aplicar nos materiais, uniformes, HUD e iluminação. |

---

## 2. Arquitetura Atual do Projeto (`Assets/`)

- **Gameplay & Core (`Assets/Scripts/`)**:
  - `FutPro.App.cs`, `FutPro.Match.cs`, `FutPro.Actor.cs`, `FutPro.BallContact.cs`, `FutPro.AiTelemetry.cs`
  - `FutPro.Home.cs`, `FutPro.HomeChrome.cs`, `FutPro.HomePremium.cs`, `FutPro.Team.cs`, `FutPro.Team3D.cs`, `FutPro.TeamUi.cs`
  - `FutPro.Catalog.cs`, `FutPro.Cards.cs`, `FutPro.Market.cs`, `FutPro.MarketUi.cs`, `FutPro.Packs.cs`, `FutPro.Progress.cs`, `FutPro.Save.cs`, `FutPro.Squad.cs`, `FutPro.Stadium.cs`, `FutPro.Skills.cs`, `FutPro.Training.cs`
- **Cenas existentes**:
  - `Assets/Game/Scenes/Main.unity` (Home principal)
  - `Assets/FutPro_Match_MVP.unity` (Partida 3D MVP)
  - `Assets/ExternalAnimationTests/Stadium/Scenes/StadiumPreview.unity` (Estádio OpenCode)
  - `Assets/__TemporaryAnimation*.unity` (Laboratórios de animação Codex)

---

## 3. Plano de Integração (Capítulos A → J)

1. **Capítulo A (Concluído)**: Diagnóstico, mapa técnico e preservação das frentes (Codex, OpenCode, Grok).
2. **Capítulo B — Estrutura Visual da Partida**: Conectar `FutPro_Match_MVP.unity` ao estádio do OpenCode e ao fluxo de entrada da `Main.unity`.
3. **Capítulo C — Estádio e Campo 3D**: Consolidar o estádio do OpenCode em Prefab reutilizável com gramado URP, traves, redes, refletores e sombras mobile.
4. **Capítulo D — Jogadores e Uniformes**: Aplicar identidade **Meridiano FC — VÉRTICE** nos materiais/uniformes e validar rig Humanoid.
5. **Capítulo E — Movimentação e Animações**: Integrar o `AnimatorController` reconstruído pelo Codex (`FutPro.Actor.cs`).
6. **Capítulo F — Bola, Passes e Finalizações**: Validar `FutPro.BallContact.cs` e `FutPro.Match.cs` com os novos clipes.
7. **Capítulo G — IA e Goleiros**: Validar posicionamento tático, marcação, pressão e goleiros (`FutPro.AiTelemetry.cs`).
8. **Capítulo H — Câmera e Interface**: Câmera de transmissão + controles mobile (`FutProControlsImporter.cs`).
9. **Capítulo I — Sons e Replay**: Áudio de estádio/chute/apito e replay de gol.
10. **Capítulo J — Otimização e Build Android**: Profiling URP mobile e APK de desenvolvimento para MSI App Player.
