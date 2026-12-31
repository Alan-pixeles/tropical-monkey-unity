using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace TropicalMonkey.UI
{
    /// <summary>
    /// Botón táctil instantáneo para Android (responde en PointerDown y PointerUp sin retraso de click).
    /// Ideal para los botones A (Salto) y B (Voltereta/Ataque).
    /// </summary>
    public class TouchButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public UnityEvent onButtonDown;
        public UnityEvent onButtonUp;

        private bool _isPressed;
        private Vector3 _originalScale;

        private void Awake()
        {
            _originalScale = transform.localScale;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_isPressed) return;
            _isPressed = true;
            transform.localScale = _originalScale * 0.92f;
            onButtonDown?.Invoke();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            Release();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            Release();
        }

        private void Release()
        {
            if (!_isPressed) return;
            _isPressed = false;
            transform.localScale = _originalScale;
            onButtonUp?.Invoke();
        }
    }
}
