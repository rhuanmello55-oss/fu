using System;
using System.Collections.Generic;
using UnityEngine;

namespace FutPro.AnimationMeasurementLab
{
    /// <summary>
    /// Classifica a origem de cada dado registrado pelo laborat�rio.
    /// Obrigat�rio: separar claramente observado / estimado / simulado / n�o dispon�vel / inconclusivo.
    /// </summary>
    public enum DataOrigin
    {
        Measured,        // Medido diretamente no Unity (AnimationMode.SampleAnimationClip + GetBoneTransform)
        Estimated,       // Calculado a partir de observados com suposi��o declarada (ex: ch�o = m�nimo dos p�s)
        Simulated,       // Resultado de simula��o matem�tica (Modo B), n�o medi��o direta
        NotAvailable,    // N�o pode ser obtido (asset ausente, osso n�o encontrado, etc.)
        Inconclusive     // Resultado amb�guo ou abaixo do limiar de confian�a
    }

    /// <summary>
    /// Modo de an�lise do laborat�rio.
    /// </summary>
    public enum MeasurementMode
    {
        ClipAnalysis,        // Modo A: analisa o clip no personagem Humanoid
        GameplaySimulation   // Modo B: simula deslocamento externo de gameplay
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
    /// N�vel de confian�a da classifica��o de contato.
    /// </summary>
    public enum ContactConfidence
    {
        Low,      // Muitos frames em transi��o, sem refer�ncia de ch�o confi�vel
        Medium,   // Refer�ncia de ch�o parcial, algum frames em transi��o
        High      // Refer�ncia de ch�o confirmada, poucos frames em transi��o
    }

    /// <summary>
    * Refer�ncia de ch�o utilizada para classifica��o de contato.
    /// </summary>
    [Serializable]
    public class GroundReference
    {
        public bool hasCharacterController;
        public bool hasCollider;
        public float characterControllerHeight;
        public Vector3 characterControllerCenter;
        public float pivotY;
        public float estimatedGroundY;
        public DataOrigin origin;
        public string description;

        public GroundReference()
        {
            origin = DataOrigin.NotAvailable;
        }
    }

    /// <summary>
    * Medi��o de um �nico frame de um clip.
    /// </summary>
    [Serializable]
    public class FrameMeasurement
    {
        public int frameIndex;
        public float time;
        public float normalizedTime;

        // Root (GameObject do personagem)
        public Vector3 rootPosition;
        public Vector3 rootEulerAngles;
        public Quaternion rootRotation;
        public DataOrigin rootOrigin;

        // Quadril (Hips) - posi��o mundial real do osso
        public Vector3 hipPosition;
        public DataOrigin hipOrigin;

        // P� esquerdo
        public Vector3 leftFootLocalPosition;   // local ao osso pai
        public Vector3 leftFootWorldPosition;   // mundial real ap�s SampleAnimationClip
        public float leftFootHeight;            // altura em rela��o ao ch�o
        public Vector3 leftFootVelocity;        // velocidade mundial do p�
        public Vector3 leftFootVelocityRelative;// velocidade relativa ao personagem (root subtraído)
        public FootPhase leftFootPhase;
        public DataOrigin leftFootOrigin;
        public ContactConfidence leftFootConfidence;

        // P� direito
        public Vector3 rightFootLocalPosition;
        public Vector3 rightFootWorldPosition;
        public float rightFootHeight;
        public Vector3 rightFootVelocity;
        public Vector3 rightFootVelocityRelative;
        public FootPhase rightFootPhase;
        public DataOrigin rightFootOrigin;
        public ContactConfidence rightFootConfidence;

        // Velocidade do personagem (Root) - deslocamento externo controlado por gameplay
        public Vector3 characterVelocity;
        public float characterSpeed;

        // Velocidade externa simulada (Modo B) - deslocamento do jogador sobre o gramado
        public Vector3 simulatedExternalVelocity;
        public float simulatedExternalSpeed;

        // Deslocamento do p� durante apoio (sliding candidato, em rela��o ao ch�o)
        public float leftFootStanceDisplacement;
        public float rightFootStanceDisplacement;

        // Erro de fechamento de ciclo acumulado at� este frame
        public float cycleErrorAccumulated;

        // Modo de an�lise deste frame
        public MeasurementMode mode;
    }

    /// <summary>
    * Intervalo prov�vel de apoio de um p�.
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
        public ContactConfidence confidence;
    }

    /// <summary>
    * Resultado completo da medi��o de um clip.
    /// </summary>
    [Serializable]
    public class ClipMeasurementResult
    {
        public string clipName;
        public string clipAssetPath;
        public string clipGUID;
        public string fbxName;
        public string fbxAssetPath;
        public string fbxGUID;
        public string avatarName;
        public string avatarGUID;
        public string animatorControllerPath;

        // Modo de an�lise
        public MeasurementMode mode;
        public float simulatedExternalSpeed; // apenas Modo B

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

        // Refer�ncia de ch�o
        public GroundReference groundReference;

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

        // Classifica��o de contato
        public int leftFootStanceFrameCount;
        public int leftFootSwingFrameCount;
        public int rightFootStanceFrameCount;
        public int rightFootSwingFrameCount;
        public float leftFootContactUncertainty;
        public float rightFootContactUncertainty;
        public ContactConfidence leftFootContactConfidence;
        public ContactConfidence rightFootContactConfidence;

        // Sliding
        public float maxLeftFootStanceDisplacement;
        public float maxRightFootStanceDisplacement;
        public bool leftFootLikelySliding;
        public bool rightFootLikelySliding;

        // Altura do quadril
        public float hipHeightMin;
        public float hipHeightMax;
        public float hipHeightRange;

        // Metadados de incerteza
        public List<string> limitations;
        public List<string> unverifiedMetrics;
        public List<string> simulatedMetrics;

        public ClipMeasurementResult()
        {
            frames = new List<FrameMeasurement>();
            leftFootStanceIntervals = new List<StanceInterval>();
            rightFootStanceIntervals = new List<StanceInterval>();
            limitations = new List<string>();
            unverifiedMetrics = new List<string>();
            simulatedMetrics = new List<string>();
            groundReference = new GroundReference();
        }
    }

    /// <summary>
    * Resultado agregado dos clips analisados.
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
