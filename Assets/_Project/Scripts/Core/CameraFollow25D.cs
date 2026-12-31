using UnityEngine;

namespace TropicalMonkey.Core
{
    /// <summary>
    /// Cámara 2.5D cinematográfica estilo Donkey Kong Country: Tropical Freeze.
    /// Funciona sin dependencias externas (no requiere instalar Cinemachine para compilar),
    /// con FOV 30°, seguimiento suave, Lookahead y límites de nivel.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class CameraFollow25D : MonoBehaviour
    {
        [Header("Objetivo")]
        [SerializeField] private Transform target;

        [Header("Encuadre 2.5D")]
        [SerializeField] private Vector3 offset = new Vector3(0f, 2.2f, -18f);
        [SerializeField] private float fieldOfView = 30f;

        [Header("Suavizado y Anticipación (Lookahead)")]
        [SerializeField] private float smoothTimeX = 0.18f;
        [SerializeField] private float smoothTimeY = 0.28f;
        [SerializeField] private float lookaheadDistance = 2.6f;
        [SerializeField] private float lookaheadSmooth = 4f;

        [Header("Límites del Nivel")]
        [SerializeField] private bool useBounds = true;
        [SerializeField] private Vector2 minBounds = new Vector2(-4f, -1f);
        [SerializeField] private Vector2 maxBounds = new Vector2(85f, 16f);

        private Camera _cam;
        private float _velX;
        private float _velY;
        private float _currentLookahead;
        private float _lastTargetX;

        private void Awake()
        {
            _cam = GetComponent<Camera>();
            _cam.fieldOfView = fieldOfView;
            if (target != null)
            {
                _lastTargetX = target.position.x;
            }
        }

        private void LateUpdate()
        {
            if (target == null) return;

            float deltaX = target.position.x - _lastTargetX;
            _lastTargetX = target.position.x;

            float targetLookahead = Mathf.Abs(deltaX) > 0.01f
                ? Mathf.Sign(deltaX) * lookaheadDistance
                : _currentLookahead * 0.98f;

            _currentLookahead = Mathf.Lerp(_currentLookahead, targetLookahead, lookaheadSmooth * Time.deltaTime);

            float desiredX = target.position.x + offset.x + _currentLookahead;
            float desiredY = target.position.y + offset.y;

            float newX = Mathf.SmoothDamp(transform.position.x, desiredX, ref _velX, smoothTimeX);
            float newY = Mathf.SmoothDamp(transform.position.y, desiredY, ref _velY, smoothTimeY);

            if (useBounds)
            {
                newX = Mathf.Clamp(newX, minBounds.x, maxBounds.x);
                newY = Mathf.Clamp(newY, minBounds.y, maxBounds.y);
            }

            transform.position = new Vector3(newX, newY, offset.z);
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
            if (target != null)
            {
                _lastTargetX = target.position.x;
                transform.position = new Vector3(target.position.x + offset.x, target.position.y + offset.y, offset.z);
            }
        }
    }
}
