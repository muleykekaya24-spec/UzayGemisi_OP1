using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// PATTERN: SINGLETON
// Oyunun tek "beyni": skor, can kaybı kuralı, oyun bitişi ve yeniden başlatma.
// Sahnede tek bir tane olur ve düşmanlar "öldüm / kaçtım" bilgisini her yerden
// GameManager.Instance ile bildirir.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    [SerializeField] private PlayerController player;
    public int Score { get; private set; }

    // OBSERVER: UI bu olayları dinler

    public event Action<int> ScoreChanged;
    public event Action GameOver;
    private bool isGameOver;
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        Time.timeScale = 1f;
    }
    private void Start()
    {
        player.Health.Died += OnPlayerDied;
    }
    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        if (player != null) player.Health.Died -= OnPlayerDied;
    }
    public void EnemyKilled(Enemy enemy)
    {
        Score += enemy.ScoreValue;
        ScoreChanged?.Invoke(Score);
        player.RegisterKill();
    }
    public void EnemyEscaped()
    {
        player.Health.TakeDamage(1);
    }
    private void OnPlayerDied()
    {
        isGameOver = true;
        Time.timeScale = 0f;   
        GameOver?.Invoke();
    }
    private void Update()
    {
        if (isGameOver && Input.GetKeyDown(KeyCode.H))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
public static class ScreenBounds
{
    private static Camera Cam => Camera.main;
    public static float Left => Cam.transform.position.x - Cam.orthographicSize * Cam.aspect;
    public static float Right => Cam.transform.position.x + Cam.orthographicSize * Cam.aspect;
    public static float Top => Cam.transform.position.y + Cam.orthographicSize;
    public static float Bottom => Cam.transform.position.y - Cam.orthographicSize;
    public static bool IsOutside(Vector3 pos, float margin = 1f)
    {
        return pos.x < Left - margin || pos.x > Right + margin ||
               pos.y < Bottom - margin || pos.y > Top + margin;
    }
}
