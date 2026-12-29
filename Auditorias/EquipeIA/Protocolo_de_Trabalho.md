# Protocolo de trabalho multiagente

1. Um agente principal coordena cada tarefa e mantém a decisão final.
2. Especialistas podem trabalhar em paralelo apenas quando os escopos e arquivos não se sobrepõem.
3. Nenhum agente edita o mesmo arquivo que outro agente simultaneamente.
4. OpenCode é o implementador principal, quando uma implementação for autorizada.
5. Codex é auditor, coordenador de testes e revisor de evidências.
6. Grok é avaliador visual e pesquisador; seus prompts não criam agentes persistentes no Grok.
7. Antes de alterar: registrar escopo, dependências, estado Git e backup quando aplicável.
8. Depois de alterar: compilar, executar testes proporcionais ao risco e registrar limitações.
9. Nenhuma aprovação pode se basear apenas em nomes, intenção de código ou compilação.
10. O sandbox deve validar assets antes de qualquer integração no projeto principal.
11. Agentes não podem fechar instâncias Unity, descartar alterações ou instalar assets sem autorização explícita.
12. Relatórios são a interface entre agentes e devem ser salvos em `Auditorias/EquipeIA` ou na pasta de fase definida.
