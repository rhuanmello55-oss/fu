using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace FutPro.AnimationMeasurementLab
{
    /// <summary>
    /// Janela do Laborat�rio de Medi��o de Anima��es Humanoid.
    /// Menu: Tools > FutPro > Animation Measurement Lab
    ///
    /// Seguran\u00e7a:
    /// - Executado exclusivamente no Editor (sandbox).
    /// - N�o modifica FBXs originais.
    /// - N�o corrige anima\u00e7\u00f5es.
    /// - N�o ativa Root Motion (applyRootMotion=false preservado).
    /// - N�o altera o prefab Player_Sandbox.
    /// - N�o modifica a ferramenta Fase7I.4.
    /// </summary>
    public class AnimationMeasurementLab : EditorWindow
    {
        private const string MenuPath = "Tools/FutPro/Animation Measurement Lab";

        // Os quatro clips da Descoberta 2 / planejamento 7I.7
        private static readonly string[] TargetClipNames = new[]
        {
            "Jog Forward Diagonal_Humanoid_Test",
            "Run_sprint_Humanoid_Test",
            "Jog Strafe Right_Humanoid_Test",
            "Jog Backward Diagonal_Humanoid_Test"
        };

        private Vector2 _scroll;
        private AnimationClip[] _clips = new AnimationClip[4];
        private Avatar _avatar;
        private bool _isPlaying;
        private float _playSpeed = 1f;
        private int _currentFrame = 0;
        private int _totalFrames = 0;
        private float _playTime = 0f;
        private bool _showMarkers = true;
        private bool _showRootTrajectory = true;
        private bool _showStanceIntervals = true;

        private List<ClipMeasurementResult> _results = new List<ClipMeasurementResult>();
        private bool _analysisDone;
        private string _analysisStatus = "Nenhuma an\u00e1lise executada ainda.";
        private double _lastUpdateTime;

        [MenuItem(MenuPath, priority = 100)]
        private static void OpenWindow()
        {
            var window = GetWindow<AnimationMeasurementLab>("Animation Measurement Lab");
            window.minSize = new Vector2(700, 500);
            window.Show();
        }

        private void OnEnable()
        {
            LoadTargetClips();
            _avatar = FindAvatarInSceneOrProject();
            _lastUpdateTime = EditorApplication.timeSinceStartup;
        }

        private void OnDestroy()
        {
            _isPlaying = false;
        }

        private void Update()
        {
            if (!_isPlaying) return;

            double now = EditorApplication.timeSinceStartup;
            float delta = (float)(now - _lastUpdateTime);
            _lastUpdateTime = now;

            _playTime += delta * _playSpeed;

            if (_totalFrames > 0)
            {
                float clipLen = _clips[_currentClipIndex] != null ? _clips[_currentClipIndex].length : 0f;
                if (clipLen > 0f)
                {
                    float t = _playTime % clipLen;
                    _currentFrame = Mathf.FloorToInt(t / clipLen * (_totalFrames - 1));
                    if (_currentFrame < 0) _currentFrame = 0;
                    if (_currentFrame >= _totalFrames) _currentFrame = _totalFrames - 1;
                }
            }

            Repaint();
        }

        // Índice do clip atualmente visualizado na pr�-visualiza��o
        private int _currentClipIndex = 0;

        private void OnGUI()
        {
            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("FUTPRO MOBILE — Fase 7I.7", EditorStyles.boldLabel);
            EditorGUILayout.LabelField("Laborat�rio de Medi��o de Anima\u00e7\u00f5es Humanoid", EditorStyles.miniBoldLabel);
            EditorGUILayout.Space(5);

            DrawClipSelection();
            EditorGUILayout.Space(5);

            DrawPlaybackControls();
            EditorGUILayout.Space(5);

            DrawAnalysisSection();
            EditorGUILayout.Space(5);

            DrawResults();
        }

        private void DrawClipSelection()
        {
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.LabelField("1. Selecionar os quatro clips Humanoid", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Analise individualmente: Jog Forward Diagonal_Humanoid_Test, Run_sprint_Humanoid_Test, " +
                "Jog Strafe Right_Humanoid_Test, Jog Backward Diagonal_Humanoid_Test. " +
                "N�o utilize o preview KinemIQ como evid\u00eancia.", MessageType.Info);

            for (int i = 0; i < 4; i++)
            {
                EditorGUILayout.BeginHorizontal();
                _clips[i] = (AnimationClip)EditorGUILayout.ObjectField(
                    $"Clip {i + 1}", _clips[i], typeof(AnimationClip), false);
                if (_clips[i] != null)
                {
                    var path = AssetDatabase.GetAssetPath(_clips[i]);
                    EditorGUILayout.LabelField(AssetDatabase.GetAssetPath(_clips[i]), EditorStyles.miniLabel, GUILayout.Width(250));
                }
                EditorGUILayout.EndHorizontal();
            }

            _avatar = (Avatar)EditorGUILayout.ObjectField("Avatar", _avatar, typeof(Avatar), false);

            if (GUILayout.Button("Localizar clips automaticamente"))
                LoadTargetClips();

            EditorGUILayout.EndVertical();
        }

        private void DrawPlaybackControls()
        {
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.LabelField("2. Controles de reprodu��o (visual lab)", EditorStyles.boldLabel);

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button(_isPlaying ? "Pausar" : "Reproduzir", GUILayout.Width(90)))
                _isPlaying = !_isPlaying;

            if (GUILayout.Button("Reiniciar", GUILayout.Width(80)))
            {
                _isPlaying = false;
                _playTime = 0f;
                _currentFrame = 0;
            }

            if (GUILayout.Button("Frame anterior", GUILayout.Width(100)))
            {
                _isPlaying = false;
                _currentFrame = Mathf.Max(0, _currentFrame - 1);
            }

            if (GUILayout.Button("Frame seguinte", GUILayout.Width(100)))
            {
                _isPlaying = false;
                _currentFrame = Mathf.Min(_totalFrames - 1, _currentFrame + 1);
            }
            EditorGUILayout.EndHorizontal();

            _playSpeed = EditorGUILayout.Slider("Velocidade", _playSpeed, 0f, 3f);
            _showMarkers = EditorGUILayout.Toggle("Marcadores visuais (p\u00e9s, quadril)", _showMarkers);
            _showRootTrajectory = EditorGUILayout.Toggle("Trajet\u00f3ria do Root", _showRootTrajectory);
            _showStanceIntervals = EditorGUILayout.Toggle("Intervalos de apoio", _showStanceIntervals);

            EditorGUILayout.LabelField($"Frame: {_currentFrame} / {Mathf.Max(0, _totalFrames - 1)}", EditorStyles.miniLabel);
            EditorGUILayout.LabelField($"Tempo: {_playTime:F3} s", EditorStyles.miniLabel);

            EditorGUILayout.EndVertical();

            // Registro para desenho na SceneView
            if (_showMarkers || _showRootTrajectory || _showStanceIntervals)
            {
                SceneView.duringSceneGui -= OnSceneGui;
                SceneView.duringSceneGui += OnSceneGui;
            }
            else
            {
                SceneView.duringSceneGui -= OnSceneGui;
            }
        }

        private void DrawAnalysisSection()
        {
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.LabelField("3. An\u00e1lise automatizada dos quatro clips", EditorStyles.boldLabel);

            bool allClipsAssigned = _clips.All(c => c != null);
            EditorGUI.BeginDisabledGroup(!allClipsAssigned || _analysisDone);
            if (GUILayout.Button("Analisar os quatro clips agora", GUILayout.Height(30)))
                RunAnalysis();
            EditorGUI.EndDisabledGroup();

            if (!allClipsAssigned)
                EditorGUILayout.HelpBox("Atribua os quatro clips antes de analisar.", MessageType.Warning);
            else if (_analysisDone)
                EditorGUILayout.HelpBox("An\u00e1lise conclu\u00edda. Verifique os resultados abaixo e os relat�rios gerados.", MessageType.Info);

            EditorGUILayout.LabelField(_analysisStatus, EditorStyles.wordWrappedLabel);
            EditorGUILayout.EndVertical();
        }

        private void DrawResults()
        {
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.LabelField("4. Resultados", EditorStyles.boldLabel);

            if (!_analysisDone || _results.Count == 0)
            {
                EditorGUILayout.HelpBox("Execute a an\u00e1lise para ver os resultados.", MessageType.Info);
                EditorGUILayout.EndVertical();
                return;
            }

            _scroll = EditorGUILayout.BeginScrollView(_scroll);

            foreach (var r in _results)
            {
                EditorGUILayout.BeginVertical("box");
                EditorGUILayout.LabelField(r.clipName, EditorStyles.boldLabel);

                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField($"Dura\u00e7\u00e3o: {r.clipLength:F4} s", GUILayout.Width(130));
                EditorGUILayout.LabelField($"FPS: {r.frameRate:F1}", GUILayout.Width(70));
                EditorGUILayout.LabelField($"Amostras: {r.sampleCount}", GUILayout.Width(90));
                EditorGUILayout.LabelField($"Root disp: {r.rootDisplacementMagnitude:F3} m", GUILayout.Width(110));
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField($"Ciclo fechado: {(r.cycleIsClosed ? "sim" : "n\u00e3o")}", GUILayout.Width(120));
                EditorGUILayout.LabelField($"P� Esq apoio: {r.leftFootStanceFrameCount}", GUILayout.Width(110));
                EditorGUILayout.LabelField($"P� Dir apoio: {r.rightFootStanceFrameCount}", GUILayout.Width(110));
                EditorGUILayout.LabelField($"Sliding Esq: {(r.leftFootLikelySliding ? "SUSPEITO" : "n\u00e3o")}", GUILayout.Width(90));
                EditorGUILayout.LabelField($"Sliding Dir: {(r.rightFootLikelySliding ? "SUSPEITO" : "n\u00e3o")}", GUILayout.Width(90));
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField($"Erro ciclo raiz: {r.cycleClosureErrorRoot:F4} m", GUILayout.Width(140));
                EditorGUILayout.LabelField($"Erro ciclo p� Esq: {r.cycleClosureErrorLeftFoot:F4} m", GUILayout.Width(150));
                EditorGUILayout.LabelField($"Erro ciclo p� Dir: {r.cycleClosureErrorRightFoot:F4} m", GUILayout.Width(150));
                EditorGUILayout.EndHorizontal();

                if (r.limitations.Count > 0)
                {
                    EditorGUILayout.LabelField("Limitações:", EditorStyles.miniBoldLabel);
                    foreach (var lim in r.limitations)
                        EditorGUILayout.LabelField("- " + lim, EditorStyles.wordWrappedLabel, GUILayout.ExpandWidth(true));
                }

                if (r.unverifiedMetrics.Count > 0)
                {
                    EditorGUILayout.LabelField("N�o verificadas:", EditorStyles.miniBoldLabel);
                    foreach (var um in r.unverifiedMetrics)
                        EditorGUILayout.LabelField("- " + um, EditorStyles.wordWrappedLabel, GUILayout.ExpandWidth(true));
                }

                EditorGUILayout.EndVertical();
                EditorGUILayout.Space(3);
            }

            EditorGUILayout.EndScrollView();

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Abrir pasta de relat�rios"))
                OpenReportsFolder();
            if (GUILayout.Button("Limpar resultados"))
                ClearResults();
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndVertical();
        }

        private void OnSceneGui(SceneView sceneView)
        {
            if (_results == null || _results.Count == 0 || _currentClipIndex >= _results.Count)
                return;

            var result = _results[_currentClipIndex];
            if (result.frames == null || result.frames.Count == 0)
                return;

            int frame = Mathf.Clamp(_currentFrame, 0, result.frames.Count - 1);
            var fr = result.frames[frame];

            Handles.color = Color.yellow;
            if (_showRootTrajectory && result.frames.Count > 1)
            {
                for (int i = 1; i < result.frames.Count; i++)
                {
                    Handles.DrawLine(result.frames[i - 1].rootPosition, result.frames[i].rootPosition);
                }
                Handles.DrawSolidDisc(fr.rootPosition, Vector3.up, 0.05f);
            }

            if (_showMarkers)
            {
                // Quadril
                Handles.color = Color.cyan;
                Handles.DrawSolidDisc(fr.hipPosition, Vector3.up, 0.04f);

                // P\u00e9 esquerdo
                Handles.color = fr.leftFootPhase == FootPhase.Stance ? Color.green : Color.red;
                Handles.DrawSolidDisc(fr.leftFootWorldPosition, Vector3.up, 0.045f);

                // P\u00e9 direito
                Handles.color = fr.rightFootPhase == FootPhase.Stance ? Color.green : Color.red;
                Handles.DrawSolidDisc(fr.rightFootWorldPosition, Vector3.up, 0.045f);

                // Altura dos p�s (linhas verticais at� o ch�o estimado)
                Handles.color = new Color(1f, 1f, 1f, 0.4f);
                Handles.DrawLine(fr.leftFootWorldPosition, fr.leftFootWorldPosition + Vector3.down * fr.leftFootHeight);
                Handles.DrawLine(fr.rightFootWorldPosition, fr.rightFootWorldPosition + Vector3.down * fr.rightFootHeight);
            }

            if (_showStanceIntervals)
            {
                Handles.color = new Color(0f, 1f, 0f, 0.2f);
                var intervals = fr.leftFootPhase == FootPhase.Stance
                    ? result.leftFootStanceIntervals
                    : result.rightFootStanceIntervals;
                if (intervals != null)
                {
                    foreach (var iv in intervals)
                    {
                        if (frame >= iv.startFrame && frame <= iv.endFrame)
                        {
                            var footPos = fr.leftFootPhase == FootPhase.Stance
                                ? fr.leftFootWorldPosition
                                : fr.rightFootWorldPosition;
                            Handles.DrawSolidDisc(footPos, Vector3.up, 0.07f);
                        }
                    }
                }
            }

            Handles.color = Color.white;
        }

        private void LoadTargetClips()
        {
            // Busca os clips pelo nome no projeto (pode estar em qualquer pasta)
            for (int i = 0; i < TargetClipNames.Length; i++)
            {
                var found = FindAssetByName<AnimationClip>(TargetClipNames[i]);
                if (found != null && _clips[i] == null)
                    _clips[i] = found;
            }

            if (_avatar == null)
                _avatar = FindAvatarInSceneOrProject();
        }

        private static T FindAssetByName<T>(string name) where T : UnityEngine.Object
        {
            var guids = AssetDatabase.FindAssets($"t:{typeof(T).Name} {name}");
            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var asset = AssetDatabase.LoadAssetAtPath<T>(path);
                if (asset != null && asset.name.Contains(name))
                    return asset;
            }
            return null;
        }

        private static Avatar FindAvatarInSceneOrProject()
        {
            var avatars = Resources.FindObjectsOfTypeAll<Avatar>();
            foreach (var a in avatars)
            {
                if (!string.IsNullOrEmpty(a.name))
                    return a;
            }
            return null;
        }

        private void RunAnalysis()
        {
            _results.Clear();
            _analysisDone = false;
            _analysisStatus = "Analisando clips...";

            foreach (var clip in _clips)
            {
                if (clip == null) continue;
                try
                {
                    var result = AnimationClipAnalyzer.Analyze(clip, _avatar);
                    _results.Add(result);
                }
                catch (Exception ex)
                {
                    Debug.LogError($"[Fase7I7] Erro ao analisar {clip.name}: {ex.Message}");
                    _analysisStatus = $"Erro ao analisar {clip.name}: {ex.Message}";
                }
            }

            if (_results.Count > 0)
            {
                MeasurementReportGenerator.GenerateAll(_results);
                _analysisDone = true;
                _analysisStatus = $"An\u00e1lise conclu\u00edda: {_results.Count} clip(es) processado(s). Relat�rios em Assets/ExternalAnimationTests/Reports/Fase7I/MeasurementLab/";
                Debug.Log("[Fase7I7] " + _analysisStatus);
            }
            else
            {
                _analysisStatus = "Nenhum clip foi analisado.";
            }
        }

        private void ClearResults()
        {
            _results.Clear();
            _analysisDone = false;
            _analysisStatus = "Resultados limpos.";
        }

        private static void OpenReportsFolder()
        {
            var fullPath = Path.GetFullPath(MeasurementReportGenerator.GetReportPath(""));
            if (System.IO.Directory.Exists(fullPath))
                System.Diagnostics.Process.Start("explorer.exe", fullPath);
            else
                Debug.LogWarning("[Fase7I7] Pasta de relat�rios n\u00e3o encontrada.");
        }
    }
}
