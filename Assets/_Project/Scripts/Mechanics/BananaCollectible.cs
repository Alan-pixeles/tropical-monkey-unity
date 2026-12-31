using UnityEngine;
using TropicalMonkey.Core;
using TropicalMonkey.Player;

namespace TropicalMonkey.Mechanics
{
    /// <summary>
    /// Banana o Moneda Banana coleccionable con animación flotante y brillo tropical.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class BananaCollectible : MonoBehaviour
    {
        [Header("Valores")]
        [SerializeField] private int bananaAmount = 1;
        [SerializeField] private int scorePoints = 100;

        [Header("Animación Flotante")]
        [SerializeField] private float rotateSpeed = 110f;
        [SerializeField] private float bobHeight = 0.18f;
        [SerializeField] private float bobSpeed = 3.2f;

        private Vector3 _startPos;
        private float _phaseOffset;

        private void Awake()
        {
            GetComponent<Collider>().isTrigger = true;
            _startPos = transform.position;
            _phaseOffset = transform.position.x * 0.5f;
        }

        private void Update()
        {
            transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);
            float newY = _startPos.y + Mathf.Sin(Time.time * bobSpeed + _phaseOffset) * bobHeight;
            transform.position = new Vector3(_startPos.x, newY, _startPos.z);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<MonkeyController>() != null)
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.AddBananas(bananaAmount, scorePoints);
                }
                Destroy(gameObject);
            }
        }
    }
}
