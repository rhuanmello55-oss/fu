using System;
using System.Collections.Generic;
using UnityEngine;

namespace FutPro.AnimationMeasurementLab
{
    /// <summary>
    /// Classifica a origem de cada dado registrado pelo laborat�rio.
    /// Obrigat�rio: separar claramente observado / estimado / n�o dispon�vel / inconclusivo.
    /// </summary>
    public enum DataOrigin
    {
        Measured,        // Medido diretamente no Unity (AnimationClip, curvas, AssetDatabase)
        Estimated,       // Calculado a partir de observados com suposi��o declarada
        NotAvailable,    // N�o pode ser obtido (asset ausente, curva n�o encontrada, etc.)
        Inconclusive     // Resultado amb�guo ou abaixo do limiar de confian�a
    }

    /// <summary>
    /// Fase de contato do p� durante o ciclo de locomo��o.
    /// </summary>
    public enum FootPhase
    {
        Undefined,
        Stance,   // P� apoiado no ch�o (sujeito a sliding)
        Swing,    // P� no ar (fase de balan�o)
        Transition // Transi��o entre apoio e balan�o (incerteza)
    }

    /// <summary>
    /// Medi��o de um �nico frame de um clip.
    /// </summary>
    [Serializable]
    public class FrameMeasurement
    {
        public int frameIndex;
        public float time;
        public float normalizedTime;

        // Root
        public Vector3 rootPosition;
        public Vector3 rootEulerAngles;
        public DataOrigin rootOrigin;

        // Quadril (hips)
        public Vector3 hipPosition;
        public DataOrigin hipOrigin;

        // P� esquerdo (local e mundial)
        public Vector3 leftFootLocalPosition;
        public Vector3 leftFootWorldPosition;
        public float leftFootHeight;        // altura em rela��o ao ch�o estimado
        public Vector3 leftFootVelocity;    // velocidade relativa dos p�s (mundo)
        public FootPhase leftFootPhase;
        public DataOrigin leftFootOrigin;

        // P� direito (local e mundial)
        public Vector3 rightFootLocalPosition;
        public Vector3 rightFootWorldPosition;
        public float rightFootHeight;
        public Vector3 rightFootVelocity;
        public FootPhase rightFootPhase;
        public DataOrigin rightFootOrigin;

        // Velocidade do personagem (root)
        public Vector3 characterVelocity;
        public float characterSpeed;

        // Deslocamento do p� durante apoio (sliding candidate)
        public float leftFootStanceDisplacement;
        public float rightFootStanceDisplacement;

        // Erro de fechamento de ciclo acumulado at� este frame
        public float cycleErrorAccumulated;
    }

    /// <summary>
    /// Intervalo prov�vel de apoio de um p�.
    /// </summary>
    [Serializable]
    public class StanceInterval
    {
        public int startFrame;
        public int endFrame;
        public float startTime;
        public float endTime;
        public float duration;
        public float avgFootHeight;
        public float maxVerticalVelocity;
        public float horizontalDisplacementDuringStance; // sliding candidato
        public DataOrigin origin;
    }

    /// <summary>
    /// Resultado completo da medi��o de um clip.
    /// </summary>
    [Serializable]
    public class ClipMeasurementResult
    {
        public string clipName;
        public string clipAssetPath;
        public string fbxName;
        public string fbxAssetPath;
        public string avatarName;
        public string animatorControllerPath;

        // Dados lidos diretamente do Unity (se\u00e7\u00e3o 4 do planejamento)
        public float clipLength;
        public float frameRate;
        public int sampleCount;
        public bool hasRootTransformPositionCurves;
        public bool hasRootTransformRotationCurves;
        public bool applyRootMotion;
        public bool rootMotionBakedIntoClip;
        public Vector3 rootPositionStart;
        public Vector3 rootPositionEnd;
        public Quaternion rootRotationStart;
        public Quaternion rootRotationEnd;
        public float rootDisplacementMagnitude;
        public float rootDisplacementX;
        public float rootDisplacementZ;

        // Ch�o estimado (m\u00ednimo da altura dos p�s ao longo do clip)
        public float estimatedGroundY;
        public DataOrigin groundOrigin;

        // Frames
        public List<FrameMeasurement> frames;

        // Intervalos de apoio
        public List<StanceInterval> leftFootStanceIntervals;
        public List<StanceInterval> rightFootStanceIntervals;

        // Ciclo
        public float cycleClosureErrorRoot;
        public float cycleClosureErrorLeftFoot;
        public float cycleClosureErrorRightFoot;
        public bool cycleIsClosed;
        public DataOrigin cycleOrigin;

        // Classifica\u00e7\u00e3o de contato
        public int leftFootStanceFrameCount;
        public int leftFootSwingFrameCount;
        public int rightFootStanceFrameCount;
        public int rightFootSwingFrameCount;
        public float leftFootContactUncertainty; // 0 = confiante, 1 = incerto
        public float rightFootContactUncertainty;

        // Sliding
        public float maxLeftFootStanceDisplacement;
        public float maxRightFootStanceDisplacement;
        public bool leftFootLikelySliding;
        public bool rightFootLikelySliding;

        // Metadados de incerteza
        public List<string> limitations;
        public List<string> unverifiedMetrics;

        public ClipMeasurementResult()
        {
            frames = new List<FrameMeasurement>();
            leftFootStanceIntervals = new List<StanceInterval>();
            rightFootStanceIntervals = new List<StanceInterval>();
            limitations = new List<string>();
            unverifiedMetrics = new List<string>();
        }
    }

    /// <summary>
    /// Resultado agregado dos quatro clips.
    /// </summary>
    [Serializable]
    public class LabReport
    {
        public string generatedAt;
        public string unityVersion;
        public string projectPath;
        public List<ClipMeasurementResult> clips;
        public string overallConclusion;
        public List<string> globalLimitations;

        public LabReport()
        {
            clips = new List<ClipMeasurementResult>();
            globalLimitations = new List<string>();
        }
    }
}
