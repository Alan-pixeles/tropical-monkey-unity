using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TropicalMonkey.Core
{
    /// <summary>
    /// Administra el estado global de la partida: bananas, vidas, puntaje, pausa y reaparición.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Configuración del Nivel")]
        [SerializeField] private string levelDisplayName = "NIVEL 1-1: COSTA PALMERA";
        [SerializeField] private int startingHearts = 3;
        [SerializeField] private int maxHearts = 3;
        [SerializeField] private int bananasForExtraHeart = 100;

        [Header("Punto de Reaparición")]
        [SerializeField] private Transform respawnPoint;

        public int Bananas { get; private set; }
        public int Hearts { get; private set; }
        public int Score { get; private set; }
        public bool IsPaused { get; private set; }
        public string LevelDisplayName => levelDisplayName;

        public event Action<int> OnBananasChanged;
        public event Action<int> OnHeartsChanged;
        public event Action<int> OnScoreChanged;
        public event Action<bool> OnPauseChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            Application.targetFrameRate = 60;
            Hearts = startingHearts;
        }

        private void Start()
        {
            OnBananasChanged?.Invoke(Bananas);
            OnHeartsChanged?.Invoke(Hearts);
            OnScoreChanged?.Invoke(Score);
        }

        public void AddBananas(int amount, int scoreValue = 50)
        {
            Bananas += amount;
            AddScore(scoreValue);

            if (Bananas >= bananasForExtraHeart)
            {
                Bananas -= bananasForExtraHeart;
                Heal(1);
            }

            OnBananasChanged?.Invoke(Bananas);
        }

        public void AddScore(int points)
        {
            Score += points;
            OnScoreChanged?.Invoke(Score);
        }

        public void Heal(int amount)
        {
            Hearts = Mathf.Min(Hearts + amount, maxHearts);
            OnHeartsChanged?.Invoke(Hearts);
        }

        public void TakeDamage(int damage, Transform playerTransform)
        {
            Hearts = Mathf.Max(0, Hearts - damage);
            OnHeartsChanged?.Invoke(Hearts);

            if (Hearts <= 0)
            {
                RestartLevel();
            }
            else if (respawnPoint != null && playerTransform != null)
            {
                // Si cae al vacío o recibe daño fuerte, podemos reubicar si es necesario
            }
        }

        public void RespawnPlayer(Transform playerTransform)
        {
            Hearts = Mathf.Max(0, Hearts - 1);
            OnHeartsChanged?.Invoke(Hearts);

            if (Hearts <= 0)
            {
                RestartLevel();
                return;
            }

            if (playerTransform != null)
            {
                Vector3 targetPos = respawnPoint != null ? respawnPoint.position : new Vector3(0f, 3f, 0f);
                playerTransform.position = targetPos;

                Rigidbody rb = playerTransform.GetComponent<Rigidbody>();
                if (rb != null)
                {
#if UNITY_6000_0_OR_NEWER
                    rb.linearVelocity = Vector3.zero;
#else
                    rb.velocity = Vector3.zero;
#endif
                }
            }
        }

        public void SetRespawnPoint(Transform newPoint)
        {
            respawnPoint = newPoint;
        }

        public void TogglePause()
        {
            IsPaused = !IsPaused;
            Time.timeScale = IsPaused ? 0f : 1f;
            OnPauseChanged?.Invoke(IsPaused);
        }

        public void RestartLevel()
        {
            Time.timeScale = 1f;
            IsPaused = false;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
