using UnityEngine;
namespace FutPro.GameplaySandbox
{
    public sealed class GameplayTestHud : MonoBehaviour
    {
        public PlayerMovementController player; public BallPossessionController possession; public VerticeAssistRuntime assist; public PlayerAttributes attributes;
        void OnGUI() { if (!player) return; GUI.Box(new Rect(16, 16, 340, 150), "FUTPRO GAMEPLAY SANDBOX"); GUI.Label(new Rect(30, 45, 320, 22), "WASD/Setas: mover | Espaço: dominar"); GUI.Label(new Rect(30, 70, 320, 22), "Velocidade: " + player.Velocity.magnitude.ToString("F2")); GUI.Label(new Rect(30, 94, 320, 22), "Posse: " + (possession && possession.HasPossession ? "DOMINADA" : "LIVRE")); GUI.Label(new Rect(30, 118, 320, 22), "Vértice: " + (assist ? assist.profile.ToString() : "não conectado")); GUI.Label(new Rect(30, 142, 320, 22), "Controle: " + (attributes ? attributes.control.ToString("0") : "-") + " | teclas 1/2"); }
    }
}
