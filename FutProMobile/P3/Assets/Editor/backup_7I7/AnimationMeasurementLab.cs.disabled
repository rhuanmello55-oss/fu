using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Linq;

namespace FutPro.EditorTools
{
    /// <summary>
    /// Animation Measurement Lab - Ferramenta para medição de foot sliding e análise de animações Humanoid.
    /// Permite visualizar, medir e comparar clips de animação diretamente no Unity Editor.
    /// </summary>
    [MenuItem("Tools/FutPro/Animation Measurement Lab")]
    public class AnimationMeasurementLab : EditorWindow
    {
        // Dados da animação
        private AnimationClip currentClip;
        private AnimationClip[] availableClips;
        private string selectedClipName;
        
        // Estado de reprodução
        private bool isPlaying = false;
        private float playbackSpeed = 1.0f;
        private float sampleTime = 0f;
        private int currentFrame = 0;
        private int totalFrames = 0;
        
        // Dados do Avatar
        private HumanAvatar avatar;
        private RuntimeAnimatorController animatorController;
        
        // Positions (local e mundial)
        private Vector3 rootPositionLocal = Vector3.zero;
        private Quaternion rootRotationLocal = Quaternion.identity;
        private Vector3 rootPositionWorld = Vector3.zero;
        
        // Pés - ossos Humanoid
        private HumanBodyBones leftBone = HumanBodyBones.LeftFoot;
        private HumanBodyBones rightBone = HumanBodyBones.RightFoot;
        private Vector3 leftFootLocalPos = Vector3.zero;
        private Vector3 rightFootLocalPos = Vector3.zero;
        private Vector3 leftFootWorldPos = Vector3.zero;
        private Vector3 rightFootWorldPos = Vector3.zero;
        
        // Hip
        private HumanBodyBones hipBone = HumanBodyBones.Hip;
        private Vector3 hipLocalPos = Vector3.zero;
        private Vector3 hipWorldPos = Vector3.zero;
        
        // Métricas
        private float clipLength = 0f;
        private int frameRate = 0;
        private float verticalSpeed = 0f;
        private float horizontalSpeed = 0f;
        private float footSlideLeft = 0f;
        private float footSlideRight = 0f;
        private float hipVerticalRange = 0f;
        
        // Fases de apoio
        private bool leftInSupport = false;
        private bool rightInSupport = false;
        private float leftSupportStartTime = 0f;
        private float rightSupportStartTime = 0f;
        
        // Controles
        private bool showMetrics = true;
        private bool showTrajectory = true;
        private bool showSupportPhases = true;
        private bool autoCalculate = true;
        
        // Histórico para trajetória
        private List<Vector3> rootTrajectory = new List<Vector3>();
        private List<Vector3> leftFootTrajectory = new List<Vector3>();
        private List<Vector3> rightFootTrajectory = new List<Vector3>();
        private List<Vector3> hipTrajectory = new List<Vector3>();
        
        // Thresholds
        private float supportHeightThreshold = 0.01f;
        private float verticalVelocityThreshold = 0.1f;
        private float slidingThreshold = 0.001f;
        
        // Clip atual sendo medido
        private MeasurementData currentMeasurement = new MeasurementData();
        
        // Dados coletados de todos os clips
        private List<MeasurementData> allClipsData = new List<MeasurementData>();
        
        // Referência ao GameObject para visualização
        private GameObject previewObject = null;
        private Animator previewAnimator = null;
        
        // Window state
        private Vector2 scrollPosition = Vector2.zero;
        private int measuredClipIndex = -1;
        
        // Stats
        private int totalMeasurements = 0;
        private int successfulMeasurements = 0;
        
        [System.Serializable]
        public class MeasurementData
        {
            public string clipName;
            public float clipLength;
            public int frameRate;
            public Vector3 rootPositionStart;
            public Vector3 rootPositionEnd;
            public Vector3 rootDisplacement;
            public float hipVerticalRange;
            public float leftFootSlide;
            public float rightFootSlide;
            public int supportFramesLeft;
            public int supportFramesRight;
            public float loopErrorLeft;
            public float loopErrorRight;
            public float loopErrorRoot;
            public Dictionary<int, bool> leftSupportFrames;
            public Dictionary<int, bool> rightSupportFrames;
            public Dictionary<int, float> leftFootHeights;
            public Dictionary<int, float> rightFootHeights;
            public Dictionary<int, Vector3> leftFootWorldPositions;
            public Dictionary<int, Vector3> rightFootWorldPositions;
            public Dictionary<int, Vector3> hipWorldPositions;
            public Dictionary<int, Vector3> rootWorldPositions;
            public bool hasValidAvatar;
            public string measurementErrors;
        }
        
        // Caminho do projeto
        private string projectRoot;
        
        [MenuItem("Tools/FutPro/Animation Measurement Lab")]
        public static void ShowWindow()
        {
            GetWindow<AnimationMeasurementLab>("Animation Measurement Lab").minSize = new Vector2(400, 500);
        }
        
        private void OnEnable()
        {
            projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
            
            // Carregar clips disponíveis
            LoadAvailableClips();
            
            // Se tiver clips, medir o primeiro
            if (availableClips != null && availableClips.Length > 0)
            {
                selectedClipName = availableClips[0].name;
                currentClip = availableClips[0];
                MeasureClip(currentClip);
            }
        }
        
        private void OnDisable()
        {
            isPlaying = false;
        }
        
        private void OnSelectionChange()
        {
            // Atualizar quando mudança de seleção ocorrer
            Repaint();
        }
        
        private void LoadAvailableClips()
        {
            availableClips = new AnimationClip[0];
            
            // Procurar clips Humanoid na pasta ExternalAnimationTests
            string folder = "Assets/ExternalAnimationTests";
            
            if (AssetDatabase.IsValidFolder(folder))
            {
                // Procurar cópias Humanoid_Test
                var guids = AssetDatabase.FindAssets("t:AnimationClip", new[] { folder });
                
                List<AnimationClip> clips = new List<AnimationClip>();
                foreach (var guid in guids)
                {
                    var path = AssetDatabase.GUIDToAssetPath(guid);
                    if (path.Contains("_Humanoid_Test") || path.Contains("_Humanoid."))
                    {
                        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
                        if (clip != null)
                        {
                            clips.Add(clip);
                        }
                    }
                }
                
                // Também incluir clips principais correspondentes
                // (Jog Forward Diagonal -> Jog Forward Diagonal_Humanoid_Test, etc.)
                availableClips = clips.ToArray();
            }
        }
        
        private void OnGUI()
        {
            GUILayout.Label("Animation Measurement Lab", EditorStyles.boldLabel);
            GUILayout.Label("Ferramenta de medição de foot sliding e análise de animações Humanoid", EditorStyles.miniLabel);
            
            // Separator
            EditorGUILayout.Space(10);
            
            // Section: Clip Selection
            GUILayout.Label("Seleção de Animação", EditorStyles.boldLabel);
            
            // Dropdown de clips
            if (availableClips != null && availableClips.Length > 0)
            {
                // Encontrar nome selecionado
                string newSelection = "";
                
                // Criar options para o popup
                string[] clipNames = new string[availableClips.Length];
                for (int i = 0; i < availableClips.Length; i++)
                {
                    clipNames[i] = availableClips[i].name;
                }
                
                // Verificar se o nome selecionado ainda existe
                int currentIndex = -1;
                for (int i = 0; i < availableClips.Length; i++)
                {
                    if (availableClips[i].name == selectedClipName)
                    {
                        currentIndex = i;
                        break;
                    }
                }
                
                if (currentIndex == -1 && availableClips.Length > 0)
                    currentIndex = 0;
                
                currentIndex = EditorGUILayout.Popup("Clip Atual", currentIndex, clipNames);
                selectedClipName = clipNames[currentIndex];
                currentClip = availableClips[currentIndex];
                
                // Botão para medir clip atual
                if (GUILayout.Button("Medir Clip Selecionado", GUILayout.Height(30)))
                {
                    MeasureClip(currentClip);
                }
                
                // Botão para medir todos os clips
                if (GUILayout.Button("Medir Todos os Clips", GUILayout.Height(30)))
                {
                    MeasureAllClips();
                }
            }
            else
            {
                GUILayout.Label("Nenhum clip encontrado em Assets/ExternalAnimationTests");
                if (GUILayout.Button("Procurar Clips"))
                    LoadAvailableClips();
            }
            
            EditorGUILayout.Space(10);
            
            // Section: Reprodução
            GUILayout.Label("Reprodução", EditorStyles.boldLabel);
            
            // Play/Pause
            GUILayout.BeginHorizontal();
            if (GUILayout.Button(isPlaying ? "Pause" : "Play", GUILayout.Width(80)))
            {
                isPlaying = !isPlaying;
                if (isPlaying)
                    EditorApplication.update += OnEditorUpdate;
                else
                    EditorApplication.update -= OnEditorUpdate;
            }
            
            GUILayout.Label($"Speed: {playbackSpeed:F1}x");
            playbackSpeed = EditorGUILayout.Slider(playbackSpeed, 0.1f, 3.0f);
            GUILayout.EndHorizontal();
            
            // Frame navigation
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("<< Frame", GUILayout.Width(80)))
            {
                if (currentFrame > 0)
                    currentFrame--;
                UpdateFrameData();
            }
            
            GUILayout.Label($"Frame: {currentFrame + 1}/{totalFrames}");
            
            if (GUILayout.Button(">> Frame", GUILayout.Width(80)))
            {
                if (currentFrame < totalFrames - 1)
                    currentFrame++;
                UpdateFrameData();
            }
            GUILayout.EndHorizontal();
            
            // Reset
            if (GUILayout.Button("Reset Frame (0)", GUILayout.Width(100)))
            {
                currentFrame = 0;
                sampleTime = 0f;
                UpdateFrameData();
            }
            
            EditorGUILayout.Space(10);
            
            // Section: Métricas Atuais
            if (currentMeasurement != null && currentMeasurement.hasValidAvatar)
            {
                GUILayout.Label("Métricas Atuais", EditorStyles.boldLabel);
                
                GUILayout.BeginVertical(EditorStyles.helpBox);
                
                GUILayout.Label($"Duração: {currentMeasurement.clipLength:F2}s ({currentMeasurement.frameRate} fps)");
                GUILayout.Label($"Posição Root Inicial: ({currentMeasurement.rootPositionStart.x:F3}, {currentMeasurement.rootPositionStart.y:F3}, {currentMeasurement.rootPositionStart.z:F3})");
                GUILayout.Label($"Posição Root Final: ({currentMeasurement.rootPositionEnd.x:F3}, {currentMeasurement.rootPositionEnd.y:F3}, {currentMeasurement.rootPositionEnd.z:F3})");
                GUILayout.Label($"Deslocamento Root: ({currentMeasurement.rootDisplacement.x:F3}, {currentMeasurement.rootDisplacement.y:F3}, {currentMeasurement.rootDisplacement.z:F3})");
                GUILayout.Label($"Range Vertical Hip: {currentMeasurement.hipVerticalRange:F3}m");
                GUILayout.Label($"Foot Slide Left: {currentMeasurement.leftFootSlide:F4}m");
                GUILayout.Label($"Foot Slide Right: {currentMeasurement.rightFootSlide:F4}m");
                GUILayout.Label($"Frames de Apoio Left: {currentMeasurement.supportFramesLeft}/{currentMeasurement.frameRate}");
                GUILayout.Label($"Frames de Apoio Right: {currentMeasurement.supportFramesRight}/{currentMeasurement.frameRate}");
                
                GUILayout.EndVertical();
            }
            else if (currentClip != null)
            {
                GUILayout.Label("Aguardando medição... Clique em 'Medir Clip Selecionado'");
            }
            
            EditorGUILayout.Space(10);
            
            // Section: Visualização - Trajetórias
            GUILayout.Label("Visualização", EditorStyles.boldLabel);
            
            showTrajectory = EditorGUILayout.Toggle("Mostrar Trajetória", showTrajectory);
            showSupportPhases = EditorGUILayout.Toggle("Mostrar Fases de Apoio", showSupportPhases);
            showMetrics = EditorGUILayout.Toggle("Mostrar Métricas Detalhadas", showMetrics);
            
            // Thresholds
            GUILayout.Label("Thresholds");
            supportHeightThreshold = EditorGUILayout.FloatField("Altura Suporte (m)", supportHeightThreshold);
            verticalVelocityThreshold = EditorGUILayout.FloatField("Velocidade Vertical", verticalVelocityThreshold);
            slidingThreshold = EditorGUILayout.FloatField("Threshold Deslizamento", slidingThreshold);
            
            EditorGUILayout.Space(10);
            
            // Section: Dados Colegios de Todos os Clips
            GUILayout.Label("Dados Consolidados", EditorStyles.boldLabel);
            
            if (allClipsData.Count > 0)
            {
                GUILayout.Label($"Total de clips medidos: {allClipsData.Count}");
                
                // Botão exportar relatório
                if (GUILayout.Button("Exportar Relatório Completo"))
                    ExportAllReports();
            }
            else
            {
                GUILayout.Label("Nenhum dado coletado ainda");
                if (GUILayout.Button("Medir Todos e Exportar"))
                    MeasureAllClips();
            }
            
            // Rolagem para baixo
            scrollPosition = GUILayout.BeginScrollView(scrollPosition, GUILayout.Height(position.height - 150));
            
            // Se estiver medindo um clip, mostrar dados em tempo real
            if (currentClip != null && autoCalculate)
            {
                // Atualizar dados a cada frame durante playback
                if (isPlaying)
                {
                    UpdateMeasurementData();
                }
                
                // Desenhar informações em tempo real
                GUILayout.BeginVertical(EditorStyles.helpBox);
                GUILayout.Label($"Tempo: {sampleTime:F2}s | Frame: {currentFrame + 1}/{totalFrames}");
                GUILayout.Label($"Root Y (local): {rootPositionLocal.y:F3}m");
                GUILayout.Label($"Left Foot Y (local): {leftFootLocalPos.y:F3}m");
                GUILayout.Label($"Right Foot Y (local): {rightFootLocalPos.y:F3}m");
                GUILayout.Label($"Left Foot World Y: {leftFootWorldPos.y:F3}m");
                GUILayout.Label($"Right Foot World Y: {rightFootWorldPos.y:F3}m");
                GUILayout.Label($"Hip World Y: {hipWorldPos.y:F3}m");
                GUILayout.EndVertical();
            }
            
            GUILayout.EndScrollView();
            
            // Verificar se Unity está processando
            if (Event.current.type == EventType.Repaint)
            {
                // Forçar update visual
            }
        }
        
        private void OnEditorUpdate()
        {
            if (!isPlaying) return;
            
            // Atualizar tempo baseado no speed e frame rate
            sampleTime += Time.unscaledDeltaTime * playbackSpeed;
            
            // Calcular frame
            int newFrame = Mathf.FloorToInt(sampleTime * currentClip.frameRate) % totalFrames;
            
            if (newFrame != currentFrame)
            {
                currentFrame = newFrame;
                sampleTime = currentFrame / (float)currentClip.frameRate;
                UpdateFrameData();
            }
        }
        
        private void UpdateFrameData()
        {
            if (currentClip == null) return;
            
            totalFrames = Mathf.CeilToInt(currentClip.length * currentClip.frameRate);
            if (currentFrame >= totalFrames)
                currentFrame = totalFrames - 1;
            
            sampleTime = currentFrame / (float)currentClip.frameRate;
            
            if (previewAnimator != null && previewAnimator.isValid)
            {
                // Obter posições atuais do Animator
                // Nota: Isso depende do Avatar configurado
                
                // Tentar obter dados do Avatar
                if (avatar != null)
                {
                    // Posição do Root
                    rootPositionLocal = previewAnimator.rootPosition;
                    rootRotationLocal = previewAnimator.rootRotation;
                    rootPositionWorld = previewAnimator.transform.TransformPoint(rootPositionLocal);
                    
                    // Pés
                    if (previewAnimator.GetBoneTransform(leftBone) != null)
                        leftFootLocalPos = previewAnimator.GetBoneTransform(leftBone).localPosition;
                    if (previewAnimator.GetBoneTransform(rightBone) != null)
                        rightFootLocalPos = previewAnimator.GetBoneTransform(rightBone).localPosition;
                    
                    leftFootWorldPos = previewAnimator.transform.TransformPoint(leftFootLocalPos);
                    rightFootWorldPos = previewAnimator.transform.TransformPoint(rightFootLocalPos);
                    
                    // Quadril
                    if (previewAnimator.GetBoneTransform(hipBone) != null)
                    {
                        hipLocalPos = previewAnimator.GetBoneTransform(hipBone).localPosition;
                        hipWorldPos = previewAnimator.transform.TransformPoint(hipLocalPos);
                    }
                    
                    // Atualizar trajetórias
                    AddToTrajectories();
                    
                    // Calcular métricas
                    CalculateMetrics();
                }
            }
            
            Repaint();
        }
        
        private void AddToTrajectories()
        {
            if (rootPositionLocal != Vector3.zero)
                rootTrajectory.Add(rootPositionLocal);
            
            if (leftFootLocalPos != Vector3.zero)
                leftFootTrajectory.Add(leftFootLocalPos);
            
            if (rightFootLocalPos != Vector3.zero)
                rightFootTrajectory.Add(rightFootLocalPos);
            
            if (hipWorldPos != Vector3.zero)
                hipTrajectory.Add(hipWorldPos);
        }
        
        private void CalculateMetrics()
        {
            if (currentClip == null) return;
            
            currentMeasurement = new MeasurementData();
            currentMeasurement.clipName = currentClip.name;
            currentMeasurement.clipLength = currentClip.length;
            currentMeasurement.frameRate = currentClip.frameRate;
            currentMeasurement.hasValidAvatar = avatar != null && avatar.isValid;
            
            if (!currentMeasurement.hasValidAvatar)
            {
                currentMeasurement.measurementErrors = "Avatar inválido ou não configurado";
                return;
            }
            
            // Posições
            currentMeasurement.rootPositionStart = rootTrajectory.Count > 0 ? rootTrajectory[0] : Vector3.zero;
            currentMeasurement.rootPositionEnd = rootTrajectory.Count > 0 ? rootTrajectory[rootTrajectory.Count - 1] : Vector3.zero;
            currentMeasurement.rootDisplacement = currentMeasurement.rootPositionEnd - currentMeasurement.rootPositionStart;
            
            // Range vertical do hip
            float minHipY = float.MaxValue;
            float maxHipY = float.MinValue;
            
            if (hipTrajectory.Count > 0)
            {
                foreach (Vector3 h in hipTrajectory)
                {
                    if (h.y < minHipY) minHipY = h.y;
                    if (h.y > maxHipY) maxHipY = h.y;
                }
                currentMeasurement.hipVerticalRange = maxHipY - minHipY;
            }
            
            // Foot sliding - calcular durante frames de apoio
            CalculateFootSliding();
            
            // Fases de apoio
            CalculateSupportPhases();
            
            // Erros de loop
            CalculateLoopErrors();
            
            // Coletar dados por frame
            CollectFrameData();
        }
        
        private void CalculateFootSliding()
        {
            if (rootTrajectory.Count < 2 || leftFootTrajectory.Count < 2 || rightFootTrajectory.Count < 2)
            {
                currentMeasurement.leftFootSlide = 0f;
                currentMeasurement.rightFootSlide = 0f;
                return;
            }
            
            // Calcular deslocamento dos pés durante frames de apoio
            float totalLeftSlide = 0f;
            float totalRightSlide = 0f;
            int leftSupportCount = 0;
            int rightSupportCount = 0;
            
            for (int i = 1; i < rootTrajectory.Count; i++)
            {
                // Remover deslocamento do Root
                Vector3 rootDiff = rootTrajectory[i] - rootTrajectory[i - 1];
                
                // Pés corrigidos (sem movimento do Root)
                Vector3 correctedLeftFoot = leftFootTrajectory[i] - rootTrajectory[i];
                Vector3 correctedLeftFootPrev = leftFootTrajectory[i - 1] - rootTrajectory[i - 1];
                
                Vector3 correctedRightFoot = rightFootTrajectory[i] - rootTrajectory[i];
                Vector3 correctedRightFootPrev = rightFootTrajectory[i - 1] - rootTrajectory[i - 1];
                
                // Verificar se está em fase de apoio (velocidade vertical próxima de zero)
                float hipYChange = Mathf.Abs(hipTrajectory[i].y - hipTrajectory[i - 1].y);
                
                bool leftInSupport = hipYChange < supportHeightThreshold && Mathf.Abs(hipTrajectory[i].y - hipTrajectory[i - 1].y) < verticalVelocityThreshold;
                bool rightInSupport = hipYChange < supportHeightThreshold && Mathf.Abs(hipTrajectory[i].y - hipTrajectory[i - 1].y) < verticalVelocityThreshold;
                
                // Calcular deslizamento apenas durante apoio
                if (leftInSupport)
                {
                    float slide = Vector2.Distance(new Vector2(correctedLeftFoot.x, correctedLeftFoot.z), 
                                                   new Vector2(correctedLeftFootPrev.x, correctedLeftFootPrev.z));
                    totalLeftSlide += slide;
                    leftSupportCount++;
                }
                
                if (rightInSupport)
                {
                    float slide = Vector2.Distance(new Vector2(correctedRightFoot.x, correctedRightFoot.z), 
                                                   new Vector2(correctedRightFootPrev.x, correctedRightFootPrev.z));
                    totalRightSlide += slide;
                    rightSupportCount++;
                }
            }
            
            // Média por frame de apoio
            currentMeasurement.leftFootSlide = leftSupportCount > 0 ? totalLeftSlide / leftSupportCount : 0f;
            currentMeasurement.rightFootSlide = rightSupportCount > 0 ? totalRightSlide / rightSupportCount : 0f;
        }
        
        private void CalculateSupportPhases()
        {
            if (hipTrajectory.Count < 2)
            {
                currentMeasurement.supportFramesLeft = 0;
                currentMeasurement.supportFramesRight = 0;
                return;
            }
            
            int leftSupportCount = 0;
            int rightSupportCount = 0;
            
            for (int i = 1; i < hipTrajectory.Count; i++)
            {
                float hipYChange = Mathf.Abs(hipTrajectory[i].y - hipTrajectory[i - 1].y);
                
                bool leftInSupport = hipYChange < supportHeightThreshold && 
                                    Mathf.Abs(hipTrajectory[i].y - hipTrajectory[i - 1].y) < verticalVelocityThreshold;
                bool rightInSupport = hipYChange < supportHeightThreshold && 
                                     Mathf.Abs(hipTrajectory[i].y - hipTrajectory[i - 1].y) < verticalVelocityThreshold;
                
                if (leftInSupport) leftSupportCount++;
                if (rightInSupport) rightSupportCount++;
            }
            
            currentMeasurement.supportFramesLeft = leftSupportCount;
            currentMeasurement.supportFramesRight = rightSupportCount;
        }
        
        private void CalculateLoopErrors()
        {
            if (rootTrajectory.Count < 2 || leftFootTrajectory.Count < 2 || rightFootTrajectory.Count < 2)
            {
                currentMeasurement.loopErrorLeft = 0f;
                currentMeasurement.loopErrorRight = 0f;
                currentMeasurement.loopErrorRoot = 0f;
                return;
            }
            
            // Erro de loop: diferença entre início e fim
            
            // Root
            Vector3 rootStart = rootTrajectory.Count > 0 ? rootTrajectory[0] : Vector3.zero;
            Vector3 rootEnd = rootTrajectory.Count > 0 ? rootTrajectory[rootTrajectory.Count - 1] : Vector3.zero;
            currentMeasurement.loopErrorRoot = Vector3.Distance(rootStart, rootEnd);
            
            // Left Foot
            Vector3 leftFootStart = leftFootTrajectory.Count > 0 ? leftFootTrajectory[0] : Vector3.zero;
            Vector3 leftFootEnd = leftFootTrajectory.Count > 0 ? leftFootTrajectory[leftFootTrajectory.Count - 1] : Vector3.zero;
            currentMeasurement.loopErrorLeft = Vector3.Distance(leftFootStart, leftFootEnd);
            
            // Right Foot
            Vector3 rightFootStart = rightFootTrajectory.Count > 0 ? rightFootTrajectory[0] : Vector3.zero;
            Vector3 rightFootEnd = rightFootTrajectory.Count > 0 ? rightFootTrajectory[rightFootTrajectory.Count - 1] : Vector3.zero;
            currentMeasurement.loopErrorRight = Vector3.Distance(rightFootStart, rightFootEnd);
        }
        
        private void CollectFrameData()
        {
            // Coletar posições de todos os frames para análise posterior
            currentMeasurement.leftFootWorldPositions = new Dictionary<int, Vector3>();
            currentMeasurement.rightFootWorldPositions = new Dictionary<int, Vector3>();
            currentMeasurement.hipWorldPositions = new Dictionary<int, Vector3>();
            currentMeasurement.rootWorldPositions = new Dictionary<int, Vector3>();
            
            for (int i = 0; i < rootTrajectory.Count; i++)
            {
                currentMeasurement.leftFootWorldPositions[i] = leftFootWorldPos;
                currentMeasurement.rightFootWorldPositions[i] = rightFootWorldPos;
                currentMeasurement.hipWorldPositions[i] = hipWorldPos;
                currentMeasurement.rootWorldPositions[i] = rootPositionWorld;
            }
        }
        
        private void MeasureClip(AnimationClip clip)
        {
            currentClip = clip;
            selectedClipName = clip.name;
            
            // Configurar preview
            SetupPreview();
            
            // Resetar estado
            isPlaying = false;
            EditorApplication.update -= OnEditorUpdate;
            currentFrame = 0;
            sampleTime = 0f;
            rootTrajectory.Clear();
            leftFootTrajectory.Clear();
            rightFootTrajectory.Clear();
            hipTrajectory.Clear();
            
            // Coletar dados
            totalFrames = Mathf.CeilToInt(clip.length * clip.frameRate);
            
            // Medir 10 frames distribuídos pelo clip para obter amostras representativas
            int samples = Mathf.Min(50, totalFrames);
            float step = Mathf.Max(1f, totalFrames / (float)samples);
            
            for (int i = 0; i < samples; i++)
            {
                int frame = Mathf.FloorToInt(i * step);
                if (frame >= totalFrames) frame = totalFrames - 1;
                
                // Definir frame e coletar dados
                sampleTime = frame / (float)clip.frameRate;
                currentFrame = frame;
                UpdateFrameData();
            }
            
            // Calcular métricas finais
            CalculateMetrics();
            
            // Adicionar à lista de todos os clips
            MeasurementData md = new MeasurementData();
            md.clipName = currentMeasurement.clipName;
            md.clipLength = currentMeasurement.clipLength;
            md.frameRate = currentMeasurement.frameRate;
            md.rootDisplacement = currentMeasurement.rootDisplacement;
            md.hipVerticalRange = currentMeasurement.hipVerticalRange;
            md.leftFootSlide = currentMeasurement.leftFootSlide;
            md.rightFootSlide = currentMeasurement.rightFootSlide;
            md.supportFramesLeft = currentMeasurement.supportFramesLeft;
            md.supportFramesRight = currentMeasurement.supportFramesRight;
            md.hasValidAvatar = currentMeasurement.hasValidAvatar;
            md.loopErrorRoot = currentMeasurement.loopErrorRoot;
            md.loopErrorLeft = currentMeasurement.loopErrorLeft;
            md.loopErrorRight = currentMeasurement.loopErrorRight;
            md.measurementErrors = currentMeasurement.measurementErrors;
            
            allClipsData.Add(md);
            
            // Auto-exportar após medir
            // EditorUtility.DisplayDialog("Medição Concluída", $"Clip {currentClip.name} medido com sucesso!", "OK");
        }
        
        private void MeasureAllClips()
        {
            if (availableClips == null || availableClips.Length == 0)
            {
                EditorUtility.DisplayDialog("Erro", "Nenhum clip disponível para medir.", "OK");
                return;
            }
            
            allClipsData = new List<MeasurementData>();
            
            // Medir cada clip
            foreach (var clip in availableClips)
            {
                MeasureClip(clip);
                // Pequena pausa para o editor responder
                EditorApplication.delayCall += () => { };
            }
            
            // Exportar todos os relatórios
            ExportAllReports();
            
            EditorUtility.DisplayDialog("Concluído", $"Todos os {allClipsData.Count} clips foram medidos e relatados.", "OK");
        }
        
        private void SetupPreview()
        {
            // Limpar preview anterior
            if (previewObject != null)
                DestroyImmediate(previewObject);
            
            previewObject = null;
            previewAnimator = null;
            
            if (currentClip == null) return;
            
            // Criar um objeto de preview simples
            previewObject = new GameObject("AnimationPreview");
            previewObject.hideFlags = HideFlags.HideAndDontSave;
            
            // Adicionar Animator
            previewAnimator = previewObject.AddComponent<Animator>();
            previewAnimator.runtimeAnimatorController = null; // Não usar controller
            previewAnimator.applyRootMotion = false; // Importante: não usar root motion
            previewAnimator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
            
            // Criar um humanoid simple para testar
            // Note: Na prática, precisaríamos carregar o avatar correto
            // Para este exemplo, configuraremos os bones manualmente
            
            // Adicionar componente que tenta ler o avatar do clip
            var animatorSetup = previewAnimator.gameObject.AddComponent<AnimationMeasurementSetup>();
            animatorSetup.InitializeFromClip(currentClip);
            
            // Configurar avatar
            Avatar avatarFromClip = AvatarBuilder.BuildHumanAvatar(currentClip);
            if (avatarFromClip != null)
            {
                avatar = avatarFromClip;
                previewAnimator.avatar = avatar;
            }
        }
        
        private void ExportAllReports()
        {
            if (allClipsData.Count == 0)
            {
                EditorUtility.DisplayDialog("Nenhum Dado", "Nenhum clip foi medido ainda.", "OK");
                return;
            }
            
            // Criar pasta de relatórios
            string reportsPath = Path.Combine(projectRoot, "Assets", "ExternalAnimationTests", "Reports", "Fase7I", "MeasurementLab");
            Directory.CreateDirectory(reportsPath);
            
            // JSON consolidado
            StringBuilder jsonBuilder = new StringBuilder();
            jsonBuilder.AppendLine("{");
            jsonBuilder.AppendLine("\"measurementDate\": \"" + System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\",");
            jsonBuilder.AppendLine("\"project\": \"FutPro_AnimationSandbox\",");
            jsonBuilder.AppendLine("\"totalClips\": " + allClipsData.Count + ",");
            jsonBuilder.AppendLine("\"clips\": [");
            
            for (int i = 0; i < allClipsData.Count; i++)
            {
                var md = allClipsData[i];
                jsonBuilder.Append(" {");
                jsonBuilder.Append("\"clipName\": \"" + EscapeJson(md.clipName) + "\",");
                jsonBuilder.Append("\"clipLength\": " + md.clipLength.ToString(System.Globalization.CultureInfo.InvariantCulture) + ",");
                jsonBuilder.Append("\"frameRate\": " + md.frameRate + ",");
                jsonBuilder.Append("\"rootDisplacement\": [" + md.rootDisplacement.x.ToString(System.Globalization.CultureInfo.InvariantCulture) + ", " + md.rootDisplacement.y.ToString(System.Globalization.CultureInfo.InvariantCulture) + ", " + md.rootDisplacement.z.ToString(System.Globalization.CultureInfo.InvariantCulture) + "],");
                jsonBuilder.Append("\"hipVerticalRange\": " + md.hipVerticalRange.ToString(System.Globalization.CultureInfo.InvariantCulture) + ",");
                jsonBuilder.Append("\"leftFootSlide\": " + md.leftFootSlide.ToString(System.Globalization.CultureInfo.InvariantCulture) + ",");
                jsonBuilder.Append("\"rightFootSlide\": " + md.rightFootSlide.ToString(System.Globalization.CultureInfo.InvariantCulture) + ",");
                jsonBuilder.Append("\"supportFramesLeft\": " + md.supportFramesLeft + ",");
                jsonBuilder.Append("\"supportFramesRight\": " + md.supportFramesRight + ",");
                jsonBuilder.Append("\"loopErrorRoot\": " + md.loopErrorRoot.ToString(System.Globalization.CultureInfo.InvariantCulture) + ",");
                jsonBuilder.Append("\"loopErrorLeft\": " + md.loopErrorLeft.ToString(System.Globalization.CultureInfo.InvariantCulture) + ",");
                jsonBuilder.Append("\"loopErrorRight\": " + md.loopErrorRight.ToString(System.Globalization.CultureInfo.InvariantCulture) + ",");
                jsonBuilder.Append("\"hasValidAvatar\": " + md.hasValidAvatar + ",");
                jsonBuilder.Append("\"errors\": \"" + EscapeJson(md.measurementErrors) + "\"");
                jsonBuilder.Append(" }");
                if (i < allClipsData.Count - 1) jsonBuilder.Append(",");
            }
            
            jsonBuilder.Append(" ]");
            jsonBuilder.Append(" }");
            
            string jsonPath = Path.Combine(reportsPath, "Fase7I7_MeasurementResults.json");
            File.WriteAllText(jsonPath, jsonBuilder.ToString());
            
            // CSV individual
            StringBuilder csvBuilder = new StringBuilder();
            csvBuilder.AppendLine("Clip,Frame,RootX,RootY,RootZ,LeftFootX,LeftFootY,LeftFootZ,RightFootX,RightFootY,RightFootZ,HipX,HipY,HipZ,LeftInSupport,RightInSupport");
            
            // Coletar dados frame a frame de todos os clips
            for (int c = 0; c < allClipsData.Count; c++)
            {
                var md = allClipsData[c];
                
                // Usar dados armazenados se disponíveis
                var leftPositions = md.leftFootWorldPositions;
                var rightPositions = md.rightFootWorldPositions;
                var hipPositions = md.hipWorldPositions;
                var rootPositions = md.rootWorldPositions;
                
                int frameCount = leftPositions?.Count ?? 0;
                
                for (int f = 0; f < frameCount; f++)
                {
                    if (leftPositions.ContainsKey(f) && rightPositions.ContainsKey(f) && hipPositions.ContainsKey(f) && rootPositions.ContainsKey(f))
                    {
                        bool leftSupport = false;
                        bool rightSupport = false;
                        
                        // Verificar se é frame de apoio (simplificado)
                        if (md.supportFramesLeft > 0 && f < md.supportFramesLeft)
                            leftSupport = true;
                        if (md.supportFramesRight > 0 && f < md.supportFramesRight)
                            rightSupport = true;
                        
                        csvBuilder.AppendLine($"\"{md.clipName}\",{f},{rootPositions[f].x:F3},{rootPositions[f].y:F3},{rootPositions[f].z:F3}," +
                                            $"\"{leftPositions[f].x:F3},{leftPositions[f].y:F3},{leftPositions[f].z:F3}," +
                                            $"\"{rightPositions[f].x:F3},{rightPositions[f].y:F3},{rightPositions[f].z:F3}," +
                                            $"\"{hipPositions[f].x:F3},{hipPositions[f].y:F3},{hipPositions[f].z:F3}," +
                                            $"\"{leftSupport},{rightSupport}");
                    }
                }
            }
            
            string csvPath = Path.Combine(reportsPath, "Fase7I7_MeasurementData.csv");
            File.WriteAllText(csvPath, csvBuilder.ToString());
            
            // Relatório Markdown
            StringBuilder mdBuilder = new StringBuilder();
            mdBuilder.AppendLine("# Fase 7I.7 - Relatorio de Medição de Animações");
            mdBuilder.AppendLine();
            mdBuilder.AppendLine($"Data: {System.DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            mdBuilder.AppendLine();
            mdBuilder.AppendLine("## Resumo Geral");
            mdBuilder.AppendLine();
            mdBuilder.AppendLine($"- Total de clips medidos: {allClipsData.Count}");
            mdBuilder.AppendLine($"- Clipes com avatar válido: {allClipsData.Count(m => m.hasValidAvatar)}");
            mdBuilder.AppendLine($"- Foot Slide Left médio: {allClipsData.Average(m => m.leftFootSlide):F4}m");
            mdBuilder.AppendLine($"- Foot Slide Right médio: {allClipsData.Average(m => m.rightFootSlide):F4}m");
            mdBuilder.AppendLine($"- Erro de Loop Root médio: {allClipsData.Average(m => m.loopErrorRoot):F3}m");
            mdBuilder.AppendLine();
            mdBuilder.AppendLine("## Detalhes por Clip");
            mdBuilder.AppendLine();
            
            foreach (var md in allClipsData)
            {
                mdBuilder.AppendLine($"### {md.clipName}");
                mdBuilder.AppendLine($"- Duração: {md.clipLength:F2}s");
                mdBuilder.AppendLine($"- Frame Rate: {md.frameRate}fps");
                mdBuilder.AppendLine($"- Deslocamento Root: ({md.rootDisplacement.x:F3}, {md.rootDisplacement.y:F3}, {md.rootDisplacement.z:F3})m");
                mdBuilder.AppendLine($"- Range Vertical Hip: {md.hipVerticalRange:F3}m");
                mdBuilder.AppendLine($"- Foot Slide Left: {md.leftFootSlide:F4}m");
                mdBuilder.AppendLine($"- Foot Slide Right: {md.rightFootSlide:F4}m");
                mdBuilder.AppendLine($"- Frames de Apoio Left: {md.supportFramesLeft}");
                mdBuilder.AppendLine($"- Frames de Apoio Right: {md.supportFramesRight}");
                mdBuilder.AppendLine($"- Erro de Loop Root: {md.loopErrorRoot:F3}m");
                mdBuilder.AppendLine($"- Erro de Loop Left: {md.loopErrorLeft:F3}m");
                mdBuilder.AppendLine($"- Erro de Loop Right: {md.loopErrorRight:F3}m");
                mdBuilder.AppendLine($"- Has Valid Avatar: {md.hasValidAvatar}");
                if (!string.IsNullOrEmpty(md.measurementErrors))
                    mdBuilder.AppendLine($"- Errors: {md.measurementErrors}");
                mdBuilder.AppendLine();
            }
            
            string mdPath = Path.Combine(reportsPath, "Fase7I7_MeasurementReport.md");
            File.WriteAllText(mdPath, mdBuilder.ToString());
            
            EditorUtility.DisplayDialog("Relatórios Gerados", 
                $"Relatórios salvos em:\n{reportsPath}", "OK");
        }
        
        private string EscapeJson(string value)
        {
            return value.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n");
        }
    }
    
    /// <summary>
    /// Helper component to setup animator from clip avatar
    /// </summary>
    public class AnimationMeasurementSetup : MonoBehaviour
    {
        public HumanAvatar avatar;
        public bool initialized = false;
        
        public void InitializeFromClip(AnimationClip clip)
        {
            if (clip == null) return;
            
            // Build avatar from clip
            avatar = AvatarBuilder.BuildHumanAvatar(clip);
            
            if (avatar != null)
            {
                // Configurar o animator com o avatar
                var animator = GetComponent<Animator>();
                if (animator != null)
                {
                    animator.avatar = avatar;
                    animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
                    initialized = true;
                }
            }
        }
    }
}