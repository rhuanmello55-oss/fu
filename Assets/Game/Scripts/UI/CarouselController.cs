using UnityEngine;

namespace FootballLegends.UI
{
    public class CarouselController : MonoBehaviour
    {
        [SerializeField] private RectTransform contentContainer;
        [SerializeField] private int currentIndex;
        [SerializeField] private int totalItems;

        public int CurrentIndex => currentIndex;

        public void Next()
        {
            if (totalItems <= 0) return;
            currentIndex = (currentIndex + 1) % totalItems;
            UpdateVisual();
        }

        public void Previous()
        {
            if (totalItems <= 0) return;
            currentIndex = (currentIndex - 1 + totalItems) % totalItems;
            UpdateVisual();
        }

        public void Select(int index)
        {
            if (index < 0 || index >= totalItems) return;
            currentIndex = index;
            UpdateVisual();
        }

        private void UpdateVisual()
        {
            if (contentContainer == null) return;
            // Position/scroll update hook for Unity UI layout
        }
    }
}
