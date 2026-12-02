using UnityEngine;
using UnityEngine.UIElements;

namespace DeadTag.ConsoleHero.SimpleComponents
{
    public static class UIExtensions
    {
        public static void Show(this VisualElement visualElement)
        {
            visualElement.style.display = DisplayStyle.Flex;
        }

        public static void Hide(this VisualElement visualElement)
        {
            visualElement.style.display = DisplayStyle.None;
        }

        public static bool IsVisible(this VisualElement visualElement)
        {
            return visualElement.style.display == DisplayStyle.Flex;
        }
		
        public static bool IsHidden(this VisualElement visualElement)
        {
            return visualElement.style.display == DisplayStyle.None;
        }

        public static void ToggleVisibility(this VisualElement visualElement)
        {
            visualElement.style.display = visualElement.IsHidden() ? DisplayStyle.Flex : DisplayStyle.None;
        }

        public static void SetVisibility(this VisualElement visualElement, bool isVisible)
        {
            visualElement.style.display = isVisible ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}
