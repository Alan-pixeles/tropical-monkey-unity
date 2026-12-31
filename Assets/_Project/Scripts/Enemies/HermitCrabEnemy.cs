using UnityEngine;
using TropicalMonkey.Core;
using TropicalMonkey.Player;

namespace TropicalMonkey.Enemies
{
    /// <summary>
    /// Enemigo Cangrejo Ermitaño del Nivel 1-1 (Costa Palmera).
    /// Patrulla horizontalmente; el mono puede derrotarlo saltándole encima o con voltereta (Botón B).
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class HermitCrabEnemy : MonoBehaviour
    {
        [Header("Patrulla")]
        [SerializeField] private float patrolDistance = 3.5f;
        [SerializeField] private float moveSpeed = 2.4f;
        [SerializeField] private int scoreReward = 250;

        private Vector3 _origin;
        private int _direction = 1;

        private void Start()
        {
            _origin = transform.position;
        }

        private void Update()
        {
            transform.Translate(Vector3.right * (_direction * moveSpeed * Time.deltaTime), Space.World);

            if (transform.position.x > _origin.x + patrolDistance)
            {
                _direction = -1;
                transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            }
            else if (transform.position.x < _origin.x - patrolDistance)
            {
                _direction = 1;
                transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            MonkeyController monkey = collision.gameObject.GetComponent<MonkeyController>();
            if (monkey == null) return;

            bool stompedFromAbove = monkey.transform.position.y > transform.position.y + 0.35f;

            if (stompedFromAbove || monkey.IsRolling)
            {
                if (stompedFromAbove)
                {
                    monkey.BounceFromEnemy(13f);
                }

                if (GameManager.Instance != null)
                {
                    GameManager.Instance.AddScore(scoreReward);
                }

                Destroy(gameObject);
            }
            else
            {
                monkey.ReceiveEnemyHit(transform.position);
            }
        }
    }
}
