using System.Collections;
using UnityEngine;
using TropicalMonkey.Player;

namespace TropicalMonkey.Mechanics
{
    /// <summary>
    /// Barril Cañón clásico estilo Donkey Kong Country.
    /// Soporta disparo automático (Auto-Fire) o manual al presionar el botón A/Espacio.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class BarrelCannon : MonoBehaviour
    {
        [Header("Disparo")]
        [SerializeField] private Vector2 launchDirection = new Vector2(0.75f, 1f);
        [SerializeField] private float launchSpeed = 19f;
        [SerializeField] private bool autoFire = false;
        [SerializeField] private float autoFireDelay = 0.25f;
        [SerializeField] private float reEntryCooldown = 0.55f;

        [Header("Rotación Oscilante (Opcional)")]
        [SerializeField] private bool oscillateAim = false;
        [SerializeField] private float minAngle = -35f;
        [SerializeField] private float maxAngle = 35f;
        [SerializeField] private float oscillateSpeed = 2f;

        private MonkeyController _trappedMonkey;
        private float _cooldownTimer;
        private Vector3 _initialScale;

        private void Awake()
        {
            _initialScale = transform.localScale;
            Collider col = GetComponent<Collider>();
            col.isTrigger = true;
        }

        private void Update()
        {
            if (_cooldownTimer > 0f)
            {
                _cooldownTimer -= Time.deltaTime;
            }

            if (oscillateAim)
            {
                float t = (Mathf.Sin(Time.time * oscillateSpeed) + 1f) * 0.5f;
                float angle = Mathf.Lerp(minAngle, maxAngle, t);
                transform.localRotation = Quaternion.Euler(0f, 0f, angle);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_cooldownTimer > 0f || _trappedMonkey != null) return;

            MonkeyController monkey = other.GetComponent<MonkeyController>();
            if (monkey != null && !monkey.IsInBarrel)
            {
                _trappedMonkey = monkey;
                _trappedMonkey.EnterBarrel(transform.position, Fire);
                StartCoroutine(SquashFeedback());

                if (autoFire)
                {
                    StartCoroutine(AutoFireRoutine());
                }
            }
        }

        private IEnumerator AutoFireRoutine()
        {
            yield return new WaitForSeconds(autoFireDelay);
            Fire();
        }

        public void Fire()
        {
            if (_trappedMonkey == null) return;

            Vector2 dir = oscillateAim
                ? new Vector2(-Mathf.Sin(transform.eulerAngles.z * Mathf.Deg2Rad), Mathf.Cos(transform.eulerAngles.z * Mathf.Deg2Rad))
                : launchDirection.normalized;

            Vector3 exitPos = transform.position + new Vector3(dir.x, dir.y, 0f) * 0.9f;
            _trappedMonkey.LaunchFromBarrel(exitPos, dir * launchSpeed);
            _trappedMonkey = null;
            _cooldownTimer = reEntryCooldown;

            StartCoroutine(SquashFeedback());
        }

        private IEnumerator SquashFeedback()
        {
            transform.localScale = new Vector3(_initialScale.x * 1.22f, _initialScale.y * 0.82f, _initialScale.z * 1.22f);
            yield return new WaitForSeconds(0.1f);
            transform.localScale = _initialScale;
        }

        public void Configure(Vector2 direction, float speed, bool isAutoFire)
        {
            launchDirection = direction;
            launchSpeed = speed;
            autoFire = isAutoFire;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.yellow;
            Vector3 dir = new Vector3(launchDirection.x, launchDirection.y, 0f).normalized;
            Gizmos.DrawRay(transform.position, dir * 3.5f);
            Gizmos.DrawWireSphere(transform.position + dir * 3.5f, 0.25f);
        }
    }
}
