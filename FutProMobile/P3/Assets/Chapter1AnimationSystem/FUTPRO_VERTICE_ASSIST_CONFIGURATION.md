# Vértice Assist — Configuração das 19 Assistências

Todas as configurações são independentes, persistidas como dados e aplicadas depois da intenção ser normalizada. `0` significa Manual/sem correção; valores intermediários significam Semiautomático; valores altos pertencem ao Assistido. O perfil Personalizado escolhe cada valor individualmente.

| # | Configuração | Comportamento | Limite obrigatório |
|---:|---|---|---|
| 1 | Direção do passe | Ajusta o vetor para o corredor selecionado | Cone limitado e sem atravessar marcador |
| 2 | Alvo do passe | Ranqueia companheiros livres | Nunca escolhe alvo impossível ou fora da janela |
| 3 | Força do passe | Corrige potência para distância/velocidade | Atributo e física continuam determinantes |
| 4 | Passe em profundidade | Calcula lead distance da corrida | Limitado à velocidade, orientação e espaço |
| 5 | Passe aéreo/cruzamento | Seleciona altura e zona de queda | Bola permanece sujeita a gravidade/interceptação |
| 6 | Direção do chute | Ajusta mira dentro do cone | Não corrige depois do contato |
| 7 | Força do chute | Interpreta duração/intensidade do comando | Potência depende do atleta e da postura |
| 8 | Tipo de finalização | Sugere normal, colocado, potente, primeira ou header | Só executa se contexto e animação forem compatíveis |
| 9 | Domínio rasteiro | Escolhe amortecimento e orientação do toque | Distância do toque depende de controle/pressão |
| 10 | Controle aéreo | Seleciona peito, coxa, cabeça ou pé | Respeita ponto de queda e tempo de preparação |
| 11 | Direção do primeiro toque | Orienta a recepção para espaço livre | Correção não reposiciona o jogador |
| 12 | Controle de drible | Ajusta frequência e distância dos toques | Aceleração aumenta risco de toque longo |
| 13 | Mudança de direção | Suaviza vetor e seleciona raio de giro | Respeita aceleração, apoio e clip disponível |
| 14 | Proteção corporal | Orienta corpo entre bola e marcador | Não atravessa colisores nem garante posse |
| 15 | Troca automática | Ranqueia jogador controlável mais relevante | Troca previsível e cancelável manualmente |
| 16 | Marcação/interceptação | Ajusta aproximação e linha de bloqueio | Alcance e janela continuam físicos |
| 17 | Desarme | Sugere janela e orientação de tackle | Pode falhar ou gerar falta; sem roubo à distância |
| 18 | Afastamento de perigo | Sugere direção segura de clearance | Só ativa ameaça classificada e usa ação válida |
| 19 | Goleiro | Ajusta posicionamento, antecipação e seleção de defesa | Nunca garante defesa; permite gol, rebote ou desvio |

## Valores por perfil

| Perfil | 1–5 Passe | 6–8 Chute | 9–11 Domínio | 12–14 Drible | 15–18 Defesa | 19 Goleiro |
|---|---|---|---|---|---|---|
| Assistido | alto | alto | alto | alto | alto | alto |
| Semiautomático | médio | médio | médio | médio | médio | médio |
| Manual | zero | zero | zero | zero | zero | zero |
| Personalizado | individual | individual | individual | individual | individual | individual |

Os termos alto/médio são faixas de produto a calibrar em testes; não são autorização para ignorar física. Toda correção deve ser registrada em `AssistTrace` com valor antes/depois, limite e motivo.

## Persistência e transparência

A configuração deve ser exibida antes da partida, exportável para replay e identificada no relatório de teste. Mudanças durante uma partida só podem ocorrer em modos que permitam isso explicitamente. Touchscreen e Bluetooth compartilham a configuração; a detecção do dispositivo não altera o perfil silenciosamente.

