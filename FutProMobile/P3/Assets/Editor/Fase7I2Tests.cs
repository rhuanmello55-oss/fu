using System;
using System.Reflection;
using FutPro;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// Fase 7I.2 (sandbox): testes de selecao de locomocao sem Play Mode visual.
// Uso: -executeMethod Fase7I2Tests.Run
public static class Fase7I2Tests
{
    static int fails;
    // Fase 7I.4: resultados estruturados para relatorio (limpos a cada RunCore).
    public static readonly System.Collections.Generic.List<string> Results = new System.Collections.Generic.List<string>();

    static void Check(string name, bool ok, string detail = "")
    {
        var line = $"{(ok ? "PASS" : "FAIL")} {name} {detail}";
        Debug.Log("[Fase7I2] " + line);
        Results.Add(line);
        if (!ok) fails++;
    }

    static FutProActor NewActor(bool keeper, out GameObject go)
    {
        go = new GameObject("Fase7I2TestActor");
        var actor = go.AddComponent<FutProActor>();
        actor.goalkeeper = keeper;
        return actor;
    }

    static MatchPlayer Player(float speed, float vx, float vz, string action = null, float dir = 0f)
    {
        return new MatchPlayer
        {
            info = new PlayerDto { ritmo = 70, chute = 70, passe = 70, drible = 70, defesa = 70 },
            team = 0, index = 5, dir = dir, speed = speed, vx = vx, vz = vz, action = action, actionTime = 1f
        };
    }

    static string Select(FutProActor actor, MatchPlayer player, bool possession)
    {
        var m = typeof(FutProActor).GetMethod("SelectMotion", BindingFlags.NonPublic | BindingFlags.Instance);
        var result = m.Invoke(actor, new object[] { player, possession });
        return result != null ? result.ToString() : "<null>";
    }

    static AnimatorState FindState(AnimatorStateMachine sm, string name)
    {
        foreach (var child in sm.states)
            if (child.state != null && child.state.name == name) return child.state;
        return null;
    }

    static string StateFor(FutProActor actor, string motionName)
    {
        var enumType = typeof(FutProActor).GetNestedType("MotionState", BindingFlags.NonPublic);
        var value = Enum.Parse(enumType, motionName);
        var m = typeof(FutProActor).GetMethod("ControllerState", BindingFlags.NonPublic | BindingFlags.Instance);
        return m.Invoke(actor, new object[] { value }) as string;
    }

    public static void Run()
    {
        EditorApplication.Exit(RunCore());
    }

    // Sem Exit: seguro para a instancia aberta do Editor (Fase 7I.3/7I.4).
    public static int RunCore()
    {
        fails = 0;
        Results.Clear();
        // Bandas por velocidade (forward = +Z com dir=0).
        var a = NewActor(false, out var go1);
        Check("band-idle", Select(a, Player(0f, 0f, 0f), false) == "Idle");
        Check("band-walk", Select(a, Player(1.2f, 0f, 1.2f), false) == "Walk");
        Check("band-jog", Select(a, Player(2.4f, 0f, 2.4f), false) == "Jog");
        Check("band-run", Select(a, Player(4.0f, 0f, 4.0f), false) == "Run");
        Check("band-sprint", Select(a, Player(5.7f, 0f, 5.7f), false) == "Sprint");
        UnityEngine.Object.DestroyImmediate(go1);

        // Histerese: em 4,9 mantem Sprint; em 4,6 cai para Run.
        var h = NewActor(false, out var go2);
        Select(h, Player(5.7f, 0f, 5.7f), false);
        var at49 = Select(h, Player(4.9f, 0f, 4.9f), false);
        var at46 = Select(h, Player(4.6f, 0f, 4.6f), false);
        Check("hysteresis", at49 == "Sprint" && at46 == "Run", $"4.9={at49} 4.6={at46}");
        UnityEngine.Object.DestroyImmediate(go2);

        // Lateral e Backward.
        var lat = NewActor(false, out var go3);
        Check("lateral", Select(lat, Player(3.04f, 3f, 0.5f), false) == "Lateral");
        UnityEngine.Object.DestroyImmediate(go3);
        var back = NewActor(false, out var go4);
        Check("backward", Select(back, Player(2f, 0f, -2f), false) == "Backward");
        UnityEngine.Object.DestroyImmediate(go4);

        // Mudanca de direcao.
        var dc = NewActor(false, out var go5);
        Select(dc, Player(3f, 3f, 0f), false);
        var changed = Select(dc, Player(3f, -3f, 0f), false);
        Check("direction-change", changed == "DirectionChange", changed);
        UnityEngine.Object.DestroyImmediate(go5);

        // Parada rapida (desaceleracao brusca).
        var qs = NewActor(false, out var go6);
        Select(qs, Player(4f, 0f, 4f), false);
        var stop = Select(qs, Player(0.5f, 0f, 0.5f), false);
        Check("quick-stop", stop == "DirectionChange", stop);
        UnityEngine.Object.DestroyImmediate(go6);

        // Posse: Dribble acima de 0,55 m/s; abaixo disso locomocao normal.
        var pos = NewActor(false, out var go7);
        Check("possession-dribble", Select(pos, Player(2.4f, 0f, 2.4f), true) == "Dribble");
        Check("possession-slow", Select(pos, Player(0.3f, 0f, 0.3f), true) == "Walk");
        UnityEngine.Object.DestroyImmediate(go7);

        // Precedencia de acoes sobre locomocao (sem conflito passe/chute).
        var act = NewActor(false, out var go8);
        Check("precedence-pass", Select(act, Player(6f, 0f, 6f, "passe"), true) == "Pass");
        Check("precedence-shoot", Select(act, Player(6f, 0f, 6f, "chute"), true) == "Shoot");
        Check("precedence-tackle", Select(act, Player(6f, 0f, 6f, "carrinho"), false) == "Tackle");
        UnityEngine.Object.DestroyImmediate(go8);

        // Mapa MotionState -> estado do controller.
        var map = NewActor(false, out var go9);
        Check("map-walk", StateFor(map, "Walk") == "Walk");
        Check("map-jog", StateFor(map, "Jog") == "Jog");
        Check("map-sprint", StateFor(map, "Sprint") == "Sprint");
        Check("map-lateral", StateFor(map, "Lateral") == "Lateral");
        Check("map-backward", StateFor(map, "Backward") == "Backward");
        Check("map-directionchange", StateFor(map, "DirectionChange") == "Jog");
        UnityEngine.Object.DestroyImmediate(go9);

        // Goleiros: acoes proprias e Sidestep.
        var gk = NewActor(true, out var go10);
        Check("gk-catch", Select(gk, Player(0f, 0f, 0f, "defesa"), false) == "KeeperCatch");
        Check("gk-dive", Select(gk, Player(0f, 0f, 0f, "mergulho"), false) == "KeeperDive");
        Check("gk-lateral-state", StateFor(gk, "Lateral") == "Sidestep");
        UnityEngine.Object.DestroyImmediate(go10);

        // Controller do sandbox: estados novos com clips distintos.
        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>("Assets/Resources/Player.controller");
        Check("controller-loaded", controller != null);
        if (controller != null)
        {
            var sm = controller.layers[0].stateMachine;
            foreach (var name in new[] { "Walk", "Jog", "Sprint", "Lateral", "Backward", "Run" })
            {
                var st = FindState(sm, name);
                Check("state-" + name, st != null && st.motion != null,
                    st != null && st.motion != null ? st.motion.name : "<missing>");
            }
            var run = FindState(sm, "Run");
            var sprint = FindState(sm, "Sprint");
            Check("sprint-distinct-clip", run != null && sprint != null && run.motion != null && sprint.motion != null && run.motion != sprint.motion);
            var lateral = FindState(sm, "Lateral");
            var backward = FindState(sm, "Backward");
            Check("lat-back-distinct", lateral != null && backward != null && lateral.motion != backward.motion);
        }

        Debug.Log(fails == 0 ? "[Fase7I2] ALL_PASS" : $"[Fase7I2] FAILURES={fails}");
        return fails;
    }
}
