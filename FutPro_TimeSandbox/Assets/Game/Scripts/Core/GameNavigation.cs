using System;
using UnityEngine;

namespace FootballLegends.Core
{
    public enum GameScreen
    {
        Home,
        MyTeam,
        Events,
        Story,
        VsAttack,
        Divisions,
        Leagues,
        Market,
        Store,
        Match
    }

    public class GameNavigation : MonoBehaviour
    {
        public static GameNavigation Instance { get; private set; }

        [SerializeField] private GameScreen currentScreen = GameScreen.Home;
        public GameScreen CurrentScreen => currentScreen;

        public event Action<GameScreen> OnScreenChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void NavigateTo(GameScreen screen)
        {
            if (currentScreen == screen) return;
            currentScreen = screen;
            OnScreenChanged?.Invoke(screen);
        }

        public void NavigateToByName(string screenName)
        {
            if (Enum.TryParse(screenName, true, out GameScreen screen))
            {
                NavigateTo(screen);
            }
        }
    }
}
