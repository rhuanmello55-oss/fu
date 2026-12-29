# Plano de conversão para OpenCode

Esta execução não cria nem altera `.opencode/agents`, conforme solicitado. O OpenCode está trabalhando na Fase 7I.4.

Quando estiver livre, converter cada perfil para o formato nativo da instalação do OpenCode, primeiro lendo a documentação/schema presentes no próprio ambiente. Criar um arquivo por agente, com:

- nome estável;
- escopo de leitura ou escrita explicitamente declarado;
- caminhos protegidos;
- formato de relatório;
- critérios de evidência;
- regra de não sobreposição de arquivos.

Ordem recomendada: `futpro_architect`, `futpro_ball_physics`, `futpro_animation_specialist`, `futpro_qa_engineer`, `futpro_mobile_performance`, `futpro_integration_reviewer`.

Antes da criação, verificar se o OpenCode reconhece realmente esses arquivos; não considerar a existência física como prova de ativação.
