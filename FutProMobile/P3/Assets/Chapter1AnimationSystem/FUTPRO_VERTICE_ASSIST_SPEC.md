# FutPro Mobile — Vértice Assist — Especificação Técnica Definitiva

Status: arquitetura documental; não implementado. A Fase 2 permanece bloqueada até a aprovação da Fase 1 de animações.

> `FUTPRO_GAMEPLAY_RESEARCH.md` não foi encontrado no workspace durante esta consolidação. Este documento usa apenas `FUTPRO_GAMEPLAY_ASSIST_SYSTEM.md`, `FUTPRO_MATCH_GAMEPLAY_ARCHITECTURE.md` e `FUTPRO_GAMEPLAY_TEST_MATRIX.md`.

## 1. Objetivo

Vértice Assist é uma camada de interpretação entre a intenção do jogador e a simulação. Ele pode escolher alvo, janela, tipo contextual e pequenos ajustes, mas não escreve posições diretamente, não ignora colisões e não garante resultados.

```text
Touch/Bluetooth -> PlayerIntent -> Vértice Assist -> ActionResolver
                                         |              |
                                  AssistTrace      AnimationContext
                                                        |
                         Ball/Player/Goalkeeper Simulation -> Result
```

O mesmo núcleo recebe `PlayerCommand` de touch, Bluetooth, IA e replay. A diferença entre dispositivos fica no adaptador e na qualidade/quantidade de sinais disponíveis, não em regras separadas.

## 2. Perfis

| Perfil | Correção permitida | Regra competitiva |
|---|---|---|
| Assistido | Alvo, direção e força dentro de cones amplos | Não pode criar trajetória impossível nem superar limites físicos |
| Semiautomático | Alvo contextual e pequena correção de força | Direção principal permanece do jogador |
| Manual | Apenas validação física e execução do input | Sem correção oculta de alvo ou direção |
| Personalizado | Cada configuração independente | O conjunto efetivo deve ser exibido e respeitar os mesmos limites físicos |

## 3. Pipeline de decisão

1. `InputAdapter` normaliza direção, intensidade, ação, modificadores e tick.
2. `IntentInterpreter` classifica intenção sem escolher o resultado final.
3. `ContextSampler` lê posse, bola, companheiros, adversários, pressão, espaço, atributos e estado de animação.
4. `AssistProfile` aplica as 19 configurações individualmente.
5. `ActionResolver` produz alvo, parâmetros, janela e ação candidata.
6. `AnimationContext` exige pose, transição e frame de contato compatíveis.
7. `BallSimulation`/`PlayerMotor` executam a ação e colisões.
8. `AssistTrace` registra correções, limites, atributos e resultado.

O resultado é uma consequência de intenção + assistência + atributos + contexto + física + execução da animação. Assistência nunca substitui a simulação.

## 4. Diferenças reais entre atletas

Os atributos devem alterar parâmetros contínuos, não apenas sucesso/fracasso:

- passe: dispersão angular, força, tempo de preparação e qualidade do alvo;
- controle: distância do primeiro toque, amortecimento e tolerância de recepção;
- drible: raio de giro, frequência de toque, aceleração com bola e proteção;
- finalização: potência, dispersão, curva, elevação e tempo de contato;
- velocidade/equilíbrio: aceleração, frenagem, recuperação e resistência a contato;
- defesa: alcance, tempo de reação, orientação e risco de falta;
- goleiro: posicionamento, reação, alcance, encaixe e probabilidade de rebote.

Nenhum atributo pode teleportar o atleta, corrigir uma bola já fora do alcance ou remover colisão. Testes `ATTR-01` e `ATTR-02` precisam demonstrar efeito mensurável.

## 5. Domínio, passe, chute, drible, defesa e goleiro

Cada domínio usa o mesmo contrato: `ActionIntent`, `TargetSelection`, `ExecutionWindow` e `AssistTrace`. O resolver seleciona uma ação somente se houver pose validada; caso contrário, recusa ou usa uma alternativa explicitamente documentada.

- **Domínio:** velocidade, altura, ângulo da bola, pé, controle, equilíbrio e pressão definem amortecimento, primeiro toque ou erro.
- **Passe:** alvos elegíveis são ranqueados por linha, distância, pressão e corrida; força e lead distance são limitados pelo atributo e perfil.
- **Chute:** tipo, direção, potência, postura, pressão, perna e goleiro definem envelope físico; a animação confirma o contato.
- **Drible:** input e velocidade definem toque, giro, aceleração e proteção sem atravessar colisores.
- **Defesa:** troca, marcação, interceptação, desarme e clearance têm janelas temporais e alcance físico.
- **Goleiro:** trajetória vem antes da escolha de defesa; o resultado pode ser gol, encaixe, rebote ou desvio.

## 6. Touchscreen e Bluetooth

Touch normalmente fornece direção analógica virtual, intensidade, gestos e botões; pode ter perda de precisão por dedo, escala, zona morta e sobreposição de UI. Bluetooth fornece eixos/botões físicos e pode oferecer direção mais estável, mas disponibilidade, layout, vibração e suporte devem ser detectados por dispositivo. Não presumir que Bluetooth funcione em menus ou em todos os aparelhos.

Ambos devem produzir o mesmo `PlayerCommand`, com telemetria do dispositivo. Touch não recebe vantagem silenciosa; Bluetooth não recebe alvo automático adicional. Calibração, dead zones, sensibilidade, remapeamento e acessibilidade ficam no adaptador.

## 7. Regras de equilíbrio

- Nenhum perfil pode alterar massa, velocidade máxima, colisão ou trajetória depois da execução.
- Assistido aumenta acessibilidade, não o teto competitivo: correções têm custo, cone e janela.
- Manual não pode ser punido por uma correção invisível.
- Personalizado exibe os efeitos e deve permitir reprodução no replay.
- Taxa de sucesso, correção angular, correção de força e tempo de decisão devem ser comparados por perfil.
- Em PvP, a configuração deve ser acordada antes da partida ou o matchmaking deve separar regras incompatíveis.
- Qualquer assistência aplicada aparece no `AssistTrace` para depuração e auditoria.

## 8. Dependências e gates

Dependências: Fase 1 aprovada, clips P0 validados, contrato de atributos, física da bola, `PlayerMotor`, posse, contatos, `AnimationContext`, tick fixo, replay e telemetria. Sem Walk/Run/Sprint/Start/Stop/Acceleration/Deceleration e sem Low Save/Recovery de goleiro aprovados, o Vértice Assist não deve ser integrado à partida.

