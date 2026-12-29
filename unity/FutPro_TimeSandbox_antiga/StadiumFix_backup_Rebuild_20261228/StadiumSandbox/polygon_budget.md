# Orçamento de Polígonos — Estádio FutPro Mobile

## Resumo

| Métrica | Valor | Alvo Mobile | Status |
|---------|-------|-------------|--------|
| Total de vértices | ~22.000 | — | — |
| Total de triângulos | ~19.000 | < 50.000 | ✅ Dentro do alvo |
| Total de materiais | 7 | < 10 | ✅ Dentro do alvo |
| Total de texturas | 8 × 1024² | < 16 | ✅ Dentro do alvo |
| Draw calls (estimado) | ~7 | < 20 | ✅ Dentro do alvo |

## Detalhamento por Componente

| Componente | Vértices | Triângulos | Material | % do Total |
|------------|----------|------------|----------|------------|
| stadium_field | 1.089 | 2.048 | Grama | 10,8% |
| Linhas de marcação (25 itens) | ~100 | ~60 | Linha branca | 0,3% |
| Círculo central | 25 | 24 | Linha branca | 0,1% |
| Marcas de pênalti (2) | 26 | 24 | Linha branca | 0,1% |
| Arcos de pênalti (2) | 34 | 30 | Linha branca | 0,2% |
| Arcos de canto (4) | 32 | 0 | Linha branca | 0,0% |
| Paredes das arquibancadas | 8 | 8 | Concreto | 0,0% |
| Assentos (1.232 unidades) | 9.856 | 14.784 | Assentos | 77,8% |
| Suportes das arquibancadas | 192 | 288 | Concreto | 1,5% |
| Vigas da cobertura | 32 | 48 | Aço | 0,3% |
| Painéis da cobertura | 8 | 8 | Aço | 0,0% |
| Refletores (4 postes) | 104 | 176 | Aço/Luz | 0,9% |
| Traves e redes (2) | 124 | 168 | Aço | 0,9% |
| Painéis publicitários | 160 | 240 | Concreto | 1,3% |
| **TOTAL** | **~22.000** | **~19.000** | — | **100%** |

## Análise de Distribuição

- **Assentos**: 77,8% de todos os triângulos. Este é o componente mais caro.
- **Gramado**: 10,8% — adequado para o tamanho do campo (105×68m).
- **Estrutura (cobertura, suportes, refletores, traves)**: ~3,9% — baixo, como esperado para elementos periféricos.

## Recomendações de Otimização

1. **Assentos**: Considerar usar GPU Instancing no Unity para renderizar milhares de assentos idênticos com um único draw call.
2. **Gramado**: Para vistas distantes, pode usar LOD com menos subdivisões (reduzir de 32×32 para 16×16).
3. **Texturas**: Compactar com ASTC no Android para economizar VRAM (~75% de redução vs. não comprimido).
4. **Materiais**: Os 7 materiais atuais estão dentro do limite razoável para URP Mobile.

## Comparação com Orçamento Inicial

| Componente | Alvo Inicial | Real | Diferença |
|------------|-------------|------|-----------|
| Total triângulos | ~14.000 | ~19.000 | +36% (assentos mais detalhados que o esperado) |

O excesso está concentrado nos assentos (14.784 tris vs. ~8.000 estimados). Ainda está dentro do limite seguro para mobile (< 50k tris).
