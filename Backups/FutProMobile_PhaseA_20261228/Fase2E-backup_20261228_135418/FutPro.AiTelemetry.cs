using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

namespace FutPro
{
    // Temporary, passive telemetry for Fase 2A. It does not alter decisions.
    public static class AiTelemetry
    {
        sealed class Sample
        {
            public int decisions, directionChanges, markerChanges;
            public string lastReason = "";
            public Vector2 lastTarget;
            public float lastDir;
            public float cpuSeconds;
            public int lastMarker = -1;
            public float elapsedSeconds;
        }

        static readonly Dictionary<int, Sample> data = new Dictionary<int, Sample>();
        static float lastExport;

        public static void Record(MatchState match, int index, float targetX, float targetZ, string reason, float cpuSeconds)
        {
            if (!data.TryGetValue(index, out var s)) data[index] = s = new Sample();
            var p = match.players[index];
            s.decisions++;
            s.cpuSeconds += cpuSeconds;
            s.elapsedSeconds = Mathf.Max(s.elapsedSeconds, match.time);
            if (s.decisions > 1 && Vector2.Dot(new Vector2(Mathf.Sin(s.lastDir), Mathf.Cos(s.lastDir)), new Vector2(Mathf.Sin(p.dir), Mathf.Cos(p.dir))) < 0.55f)
                s.directionChanges++;
            var marker = Nearest(match, p.team);
            if (s.lastMarker >= 0 && marker != s.lastMarker) s.markerChanges++;
            s.lastMarker = marker;
            s.lastTarget = new Vector2(targetX, targetZ);
            s.lastDir = p.dir;
            s.lastReason = reason;
            if (match.time - lastExport >= 10f) { lastExport = match.time; Export(); }
        }

        static int Nearest(MatchState match, int team)
        {
            var best = team * 11 + 1; var bestDistance = float.MaxValue;
            for (var i = 1; i < 11; i++)
            {
                var index = team * 11 + i;
                var p = match.players[index];
                var dx = p.x - match.ballX; var dz = p.z - match.ballZ;
                var d = dx * dx + dz * dz;
                if (d < bestDistance) { bestDistance = d; best = index; }
            }
            return best;
        }

        public static void Export()
        {
            try
            {
                var dir = Path.Combine(Application.persistentDataPath, "FutProTelemetry");
                Directory.CreateDirectory(dir);
                var path = Path.Combine(dir, "ai_telemetry.csv");
                using (var w = new StreamWriter(path, false))
                {
                    w.WriteLine("player,decisions,decisions_per_second,direction_changes,marker_changes,last_reason,avg_cpu_ms");
                    foreach (var pair in data)
                    {
                        var s = pair.Value;
                        var frequency = s.elapsedSeconds <= 0f ? 0f : s.decisions / s.elapsedSeconds;
                        var cpuMs = s.decisions == 0 ? 0f : s.cpuSeconds / s.decisions * 1000f;
                        w.WriteLine(string.Format(CultureInfo.InvariantCulture,
                            "{0},{1},{2:F2},{3},{4},{5},{6:F4}",
                            pair.Key, s.decisions, frequency, s.directionChanges,
                            s.markerChanges, s.lastReason, cpuMs));
                    }
                }
            }
            catch (Exception e) { Debug.LogWarning("AI telemetry export failed: " + e.Message); }
        }
    }
}
