using UnityEngine;
using UnityEngine.UI;
using TropicalMonkey.Core;

namespace TropicalMonkey.UI
{
    /// <summary>
    /// Controla el HUD móvil 16:9 exactamente con la distribución de las imágenes conceptuales:
    /// Arriba-Izq: Bananas y Corazones | Arriba-Centro: Nombre del Nivel | Arriba-Der: Puntaje y Pausa.
    /// </summary>
    public class MobileHUDController : MonoBehaviour
    {
        [SerializeField] private Text bananaCountText;
        [SerializeField] private Text heartCountText;
        [SerializeField] private Text levelTitleText;
        [SerializeField] private Text scoreText;
        [SerializeField] private GameObject pauseOverlay;

        private void Start()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnBananasChanged += UpdateBananas;
                GameManager.Instance.OnHeartsChanged += UpdateHearts;
                GameManager.Instance.OnScoreChanged += UpdateScore;
                GameManager.Instance.OnPauseChanged += UpdatePauseUI;

                if (levelTitleText != null)
                {
                    levelTitleText.text = GameManager.Instance.LevelDisplayName;
                }

                UpdateBananas(GameManager.Instance.Bananas);
                UpdateHearts(GameManager.Instance.Hearts);
                UpdateScore(GameManager.Instance.Score);
                UpdatePauseUI(false);
            }
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnBananasChanged -= UpdateBananas;
                GameManager.Instance.OnHeartsChanged -= UpdateHearts;
                GameManager.Instance.OnScoreChanged -= UpdateScore;
                GameManager.Instance.OnPauseChanged -= UpdatePauseUI;
            }
        }

        private void UpdateBananas(int count)
        {
            if (bananaCountText != null) bananaCountText.text = $"x {count}";
        }

        private void UpdateHearts(int count)
        {
            if (heartCountText != null) heartCountText.text = $"x {count}";
        }

        private void UpdateScore(int score)
        {
            if (scoreText != null) scoreText.text = score.ToString("00,000");
        }

        private void UpdatePauseUI(bool isPaused)
        {
            if (pauseOverlay != null) pauseOverlay.SetActive(isPaused);
        }

        public void OnPauseButtonClicked()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.TogglePause();
            }
        }

        public void AssignUIReferences(Text bananas, Text hearts, Text title, Text score, GameObject pausePanel)
        {
            bananaCountText = bananas;
            heartCountText = hearts;
            levelTitleText = title;
            scoreText = score;
            pauseOverlay = pausePanel;
        }
    }
}
