using UnityEngine;

namespace FutPro.Gameplay
{
    public enum GoalkeeperAction
    {
        Positioning,
        RushOut,
        SaveLow,
        SaveHigh,
        Catch,
        Parry,
        Distribute
    }

    /// <summary>
    /// Comportamento específico do goleiro: posicionamento no arco do gol,
    /// antecipação de trajetória, saída do gol e decisão de defesa.
    /// </summary>
    public static class GoalkeeperAI
    {
        public static Vector3 ComputeGoalPosition(
            float goalLineX,
            Vector3 ballPos,
            float maxOutDist = 4.2f)
        {
            var sign = goalLineX < 0f ? 1f : -1f;
            var distToBall = Mathf.Abs(ballPos.x - goalLineX);
            var advance = Mathf.Clamp(distToBall * 0.14f, 0.8f, maxOutDist);
            var targetX = goalLineX + sign * advance;
            var targetZ = Mathf.Clamp(ballPos.z * 0.28f, -3.1f, 3.1f);
            return new Vector3(targetX, 0f, targetZ);
        }

        public static GoalkeeperAction DecideAction(
            Vector3 gkPos,
            Vector3 ballPos,
            Vector3 ballVel,
            bool ballFree,
            int gkStat)
        {
            var dist = Vector3.Distance(gkPos, ballPos);
            var ballSpeed = ballVel.magnitude;

            if (ballFree && dist < 5.5f && ballSpeed < 8f)
                return GoalkeeperAction.RushOut;

            if (ballSpeed > 13f && dist < 8.5f)
                return ballPos.y > 1.25f ? GoalkeeperAction.SaveHigh : GoalkeeperAction.SaveLow;

            if (dist < 1.6f)
                return gkStat >= 75 && ballSpeed < 16f ? GoalkeeperAction.Catch : GoalkeeperAction.Parry;

            return GoalkeeperAction.Positioning;
        }
    }
}
