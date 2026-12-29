using UnityEngine;
using UnityEngine.UI;
using FootballLegends.Core;
using FootballLegends.Data;

namespace FootballLegends.UI
{
    public class HomeScreenController : MonoBehaviour
    {
        [Header("Controllers")]
        [SerializeField] private HeaderController headerController;
        [SerializeField] private CarouselController carouselController;
        [SerializeField] private HomeScene3DBuilder scene3DBuilder;

        [Header("Player Profile")]
        [SerializeField] private PlayerProfileData profileData = new PlayerProfileData();

        private void Start()
        {
            if (headerController == null) headerController = FindFirstObjectByType<HeaderController>();
            if (carouselController == null) carouselController = FindFirstObjectByType<CarouselController>();
            if (scene3DBuilder == null) scene3DBuilder = FindFirstObjectByType<HomeScene3DBuilder>();
            EnsureCanvas16x9();
            RefreshHome();
        }

        private void EnsureCanvas16x9()
        {
            if (FindObjectOfType<Canvas>() != null) return;
            var canvasGo = new GameObject("HomeCanvas_16x9");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();
        }

        public void RefreshHome()
        {
            if (headerController != null)
            {
                headerController.Bind(profileData);
            }
        }

        public void OpenMyTeam() => GameNavigation.Instance?.NavigateTo(GameScreen.MyTeam);
        public void OpenEvents() => GameNavigation.Instance?.NavigateTo(GameScreen.Events);
        public void OpenStory() => GameNavigation.Instance?.NavigateTo(GameScreen.Story);
        public void OpenVsAttack() => GameNavigation.Instance?.NavigateTo(GameScreen.VsAttack);
        public void OpenDivisions() => GameNavigation.Instance?.NavigateTo(GameScreen.Divisions);
        public void OpenLeagues() => GameNavigation.Instance?.NavigateTo(GameScreen.Leagues);
        public void OpenMarket() => GameNavigation.Instance?.NavigateTo(GameScreen.Market);
        public void OpenStore() => GameNavigation.Instance?.NavigateTo(GameScreen.Store);
        public void StartMatch() => GameNavigation.Instance?.NavigateTo(GameScreen.Match);
    }
}
