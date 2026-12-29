using UnityEngine;
using UnityEngine.UI;
using FootballLegends.Data;

namespace FootballLegends.UI
{
    public class HeaderController : MonoBehaviour
    {
        [Header("Profile")]
        [SerializeField] private Text playerNameText;
        [SerializeField] private Text clubNameText;
        [SerializeField] private Text levelText;
        [SerializeField] private Text ovrText;
        [SerializeField] private Image xpFillBar;

        [Header("Resources")]
        [SerializeField] private Text coinsText;
        [SerializeField] private Text footPointsText;
        [SerializeField] private Text energyText;

        public void Bind(PlayerProfileData profile)
        {
            if (profile == null) return;

            if (playerNameText != null) playerNameText.text = profile.playerName;
            if (clubNameText != null) clubNameText.text = profile.clubName;
            if (levelText != null) levelText.text = $"NV {profile.level}";
            if (ovrText != null) ovrText.text = $"OVR {profile.teamOvr}";

            if (xpFillBar != null)
            {
                int xpMax = Mathf.Max(1, profile.level * 100);
                xpFillBar.fillAmount = Mathf.Clamp01((float)profile.xp / xpMax);
            }

            if (coinsText != null) coinsText.text = profile.coins.ToString("N0");
            if (footPointsText != null) footPointsText.text = profile.footPoints.ToString("N0");
            if (energyText != null) energyText.text = $"{profile.energy}/{profile.maxEnergy}";
        }
    }
}
