using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    [Header("Kaynak")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private PlayerController player;
    [Header("Üst Panel")]
    [SerializeField] private Slider healthSlider;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text comboText;
    [SerializeField] private TMP_Text weaponText;
    [Header("Başarı")]
    [SerializeField] private TMP_Text rewardText;
    [SerializeField] private float rewardDuration = 1.5f;
    [Header("Oyun Sonu")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text gameOverText;

    private float rewardTimer;
    private void Start()
    {
        
        player.Health.HealthChanged += OnHealthChanged;
        player.WeaponChanged += OnWeaponChanged;
        player.ComboChanged += OnComboChanged;
        gameManager.ScoreChanged += OnScoreChanged;
        gameManager.GameOver += OnGameOver;

        OnHealthChanged(player.Health.Current, player.Health.Max);
        OnScoreChanged(gameManager.Score);
        OnComboChanged(player.Combo);
        OnWeaponChanged(player.CurrentBullet, false);
        rewardText.gameObject.SetActive(false);
        gameOverPanel.SetActive(false);
    }
    private void OnDestroy()
    {
        if (player != null)
        {
            player.Health.HealthChanged -= OnHealthChanged;
            player.WeaponChanged -= OnWeaponChanged;
            player.ComboChanged -= OnComboChanged;
        }
        if (gameManager != null)
        {
            gameManager.ScoreChanged -= OnScoreChanged;
            gameManager.GameOver -= OnGameOver;
        }
    }
    private void OnHealthChanged(int current, int max)
    {
        healthSlider.maxValue = max;
        healthSlider.value = current;
        healthText.text = $"CAN  {current}/{max}";
    }

    private void OnScoreChanged(int score) => scoreText.text = $"SKOR  {score}";
    private void OnComboChanged(int combo) => comboText.text = $"KOMBO  {combo}/{player.KillsToUpgrade}";
    private void OnWeaponChanged(Bullet bullet, bool isReward)
    {
        weaponText.color = bullet.sparkColor;

        if (!isReward) return;
        rewardText.text = $"Yeni Mermi : {bullet.displayName}!";
        rewardText.color = bullet.sparkColor;
        rewardText.gameObject.SetActive(true);
        rewardTimer = rewardDuration;
    }
    private void OnGameOver()
    {
        gameOverPanel.SetActive(true);
        gameOverText.text = $"öldün ! \n\nSkor: {gameManager.Score}\n\nTekrar Oynamak için H";
    }
    private void Update()
    {
        float timeLeft = player.WeaponTimeLeft;
        weaponText.text = timeLeft > 0f
            ? $"MERMİ  {player.CurrentBullet.displayName}  ({timeLeft:0}s)"
            : $"MERMİ  {player.CurrentBullet.displayName}";
        if (rewardTimer > 0f)
        {
            rewardTimer -= Time.deltaTime;
            float t = Mathf.Clamp01(rewardTimer / rewardDuration);
            rewardText.transform.localScale = Vector3.one * Mathf.Lerp(1f, 1.5f, t * t);
            if (rewardTimer <= 0f) rewardText.gameObject.SetActive(false);
        }
    }
}
