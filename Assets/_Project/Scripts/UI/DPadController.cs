using UnityEngine;
using UnityEngine.EventSystems;
using TropicalMonkey.Player;

namespace TropicalMonkey.UI
{
    /// <summary>
    /// D-Pad táctil deslizable para Android: permite mover el dedo entre izquierda y derecha sin levantarlo.
    /// </summary>
    public class DPadController : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private MonkeyController targetMonkey;
        [SerializeField] private RectTransform dpadRect;
        [SerializeField] private float deadZone = 0.15f;

        private void Awake()
        {
            if (dpadRect == null) dpadRect = GetComponent<RectTransform>();
        }

        public void AssignMonkey(MonkeyController monkey)
        {
            targetMonkey = monkey;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            ProcessInput(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            ProcessInput(eventData);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (targetMonkey != null)
            {
                targetMonkey.SetMobileMoveInput(0f);
            }
        }

        private void ProcessInput(PointerEventData eventData)
        {
            if (targetMonkey == null || dpadRect == null) return;

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    dpadRect,
                    eventData.position,
                    eventData.pressEventCamera,
                    out Vector2 localPoint))
            {
                float normalizedX = Mathf.Clamp(localPoint.x / (dpadRect.rect.width * 0.45f), -1f, 1f);
                if (Mathf.Abs(normalizedX) < deadZone) normalizedX = 0f;
                targetMonkey.SetMobileMoveInput(normalizedX);
            }
        }
    }
}
