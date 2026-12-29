using System;
using UnityEngine;
using UnityEngine.EventSystems;

public enum TipoBotao { Chute, Passe, Enfiado, Drible }

public enum Comando
{
    ChuteNormal, ChuteColocado, SuperChute, ChuteFolhaSeca, Cavadinha,
    PasseCurto, PassePorCima, PasseFatiado, PasseRasteiroForte,
    Enfiado, EnfiadoPorCima, EnfiadoMeiaAlturaEsquerda, EnfiadoMeiaAlturaDireita, EnfiadoRasteiroLongo,
    DribleDuploToque, DribleEsquerda, DribleDireita, DribleCima, DribleBaixo
}

// Coloque em cada botão (um Image com Raycast Target ligado).
public class BotaoAcao : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public TipoBotao tipo;
    [Range(0.02f, 0.15f)] public float deslizeMinimo = 0.05f;   // fração da altura da tela
    public float tempoDuploToque = 0.3f;
    public float tempoParaCorrer = 0.2f;

    public event Action<Comando> AoComando;
    public event Action<bool> AoCorrer;   // só no botão Drible

    const int Nenhum = int.MinValue;
    int dedo = Nenhum;
    Vector2 inicio;
    float quandoApertou, ultimoToque = -10f;
    bool correndo;

    public void OnPointerDown(PointerEventData e)
    {
        if (dedo != Nenhum) return;
        dedo = e.pointerId;
        inicio = e.position;
        quandoApertou = Time.unscaledTime;
    }

    void Update()
    {
        if (tipo == TipoBotao.Drible && dedo != Nenhum && !correndo &&
            Time.unscaledTime - quandoApertou >= tempoParaCorrer)
            Correr(true);
    }

    public void OnPointerUp(PointerEventData e)
    {
        if (e.pointerId != dedo) return;
        dedo = Nenhum;
        bool estavaCorrendo = correndo;
        Correr(false);

        Vector2 d = e.position - inicio;
        bool deslizou = d.magnitude >= Screen.height * deslizeMinimo;
        bool horizontal = Mathf.Abs(d.x) > Mathf.Abs(d.y);
        int dir = !deslizou ? 0 : horizontal ? (d.x < 0 ? 1 : 2) : (d.y > 0 ? 3 : 4);
        // 0 toque, 1 esquerda, 2 direita, 3 cima, 4 baixo

        switch (tipo)
        {
            case TipoBotao.Chute:
                Enviar(Escolher(dir, Comando.ChuteNormal, Comando.ChuteFolhaSeca,
                    Comando.SuperChute, Comando.Cavadinha, Comando.ChuteColocado));
                break;
            case TipoBotao.Passe:
                Enviar(Escolher(dir, Comando.PasseCurto, Comando.PasseFatiado,
                    Comando.PasseCurto, Comando.PassePorCima, Comando.PasseRasteiroForte));
                break;
            case TipoBotao.Enfiado:
                Enviar(Escolher(dir, Comando.Enfiado, Comando.EnfiadoMeiaAlturaEsquerda,
                    Comando.EnfiadoMeiaAlturaDireita, Comando.EnfiadoPorCima, Comando.EnfiadoRasteiroLongo));
                break;
            case TipoBotao.Drible:
                if (deslizou)
                {
                    Enviar(Escolher(dir, Comando.DribleDuploToque, Comando.DribleEsquerda,
                        Comando.DribleDireita, Comando.DribleCima, Comando.DribleBaixo));
                    ultimoToque = -10f;
                }
                else if (!estavaCorrendo)
                {
                    if (Time.unscaledTime - ultimoToque <= tempoDuploToque)
                    {
                        Enviar(Comando.DribleDuploToque);
                        ultimoToque = -10f;
                    }
                    else ultimoToque = Time.unscaledTime;
                }
                break;
        }
    }

    static Comando Escolher(int dir, Comando toque, Comando esq, Comando dirt, Comando cima, Comando baixo)
    {
        switch (dir) { case 1: return esq; case 2: return dirt; case 3: return cima; case 4: return baixo; default: return toque; }
    }

    void Enviar(Comando c)
    {
        Debug.Log("Comando: " + c);
        AoComando?.Invoke(c);
    }

    void Correr(bool valor)
    {
        if (correndo == valor) return;
        correndo = valor;
        AoCorrer?.Invoke(valor);
    }

    void OnDisable() { dedo = Nenhum; Correr(false); }
}
