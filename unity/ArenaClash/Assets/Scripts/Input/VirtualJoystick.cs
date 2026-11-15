using ArenaClash.Champions;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ArenaClash.Input
{
    /// <summary>UI-Joystick: Auf ein Panel (linke Bildschirmhälfte) legen, Knob-RectTransform zuweisen.</summary>
    public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform background;
        [SerializeField] private RectTransform knob;
        [SerializeField] private ChampionController champion;
        [SerializeField] private float radius = 100f;

        public void OnPointerDown(PointerEventData e)
        {
            background.position = e.position;
            OnDrag(e);
        }

        public void OnDrag(PointerEventData e)
        {
            Vector2 offset = e.position - (Vector2)background.position;
            Vector2 clamped = Vector2.ClampMagnitude(offset, radius);
            knob.anchoredPosition = clamped;
            champion.SetMoveInput(clamped / radius);
        }

        public void OnPointerUp(PointerEventData e)
        {
            knob.anchoredPosition = Vector2.zero;
            champion.SetMoveInput(Vector2.zero);
        }
    }
}
