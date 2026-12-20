using System;
using UnityEngine;

// Oyuncu gemisi: sadece sağa-sola hareket, ateş etme ve mermi verme kuralı.
//
// MERMİ VERME KURALI:
//   * Oyun Lazer ile başlar (süresiz).
//   * Arka arkaya 5 düşman öldürünce bir üst mermi verilir: Lazer -> Ateş Topu -> Roket
//   * Ateş Topu 12 sn, Roket 8 sn sürer. Süre bitince Lazer'e dönülür.
//   * Oyuncu hasar alırsa kombo sıfırlanır.
[RequireComponent(typeof(Health), typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Hareket")]
    [SerializeField] private float speed = 8f;
    [SerializeField] private float edgePadding = 1.2f;

    [Header("Ateş")]
    [SerializeField] private Transform firePoint;   // geminin üst ortasındaki boş obje

    [Header("Mermi Prototipleri: 0 = Lazer, 1 = Ateş Topu, 2 = Roket")]
    [SerializeField] private Bullet[] bulletPrototypes = new Bullet[3];
    [SerializeField] private float[] bulletDurations = { 0f, 12f, 8f };  // 0 = süresiz

    [Header("Mermi Verme Kuralı")]
    [SerializeField] private int killsToUpgrade = 5;

    // OBSERVER: UI bu olayları dinler
    public event Action<Bullet, bool> WeaponChanged;   // (yeni mermi, ödül mü?)
    public event Action<int> ComboChanged;

    public Health Health { get; private set; }
    public Bullet CurrentBullet => bulletPrototypes[level];
    public float WeaponTimeLeft => bulletDurations[level] > 0f ? levelTimer : 0f;
    public int Combo => combo;
    public int KillsToUpgrade => killsToUpgrade;

    private int level;       // aktif mermi: 0, 1, 2
    private float levelTimer;
    private float cooldown;
    private int combo;

    private void Awake()
    {
        Health = GetComponent<Health>();
        GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
        if (TryGetComponent(out Collider2D col)) col.isTrigger = true;
    }

    private void OnEnable() => Health.Damaged += OnDamaged;
    private void OnDisable() => Health.Damaged -= OnDamaged;

    private void Update()
    {
        if (Time.timeScale == 0f) return; // oyun bitti

        // --- Hareket: sadece X ekseni ---
        float input = 0f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) input -= 1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) input += 1f;

        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x + input * speed * Time.deltaTime,
                            ScreenBounds.Left + edgePadding, ScreenBounds.Right - edgePadding);
        transform.position = pos;

        // --- Ateş ---
        cooldown -= Time.deltaTime;
        if (Input.GetKey(KeyCode.Space) && cooldown <= 0f) Fire();

        // --- Süreli merminin süresi ---
        if (bulletDurations[level] > 0f)
        {
            levelTimer -= Time.deltaTime;
            if (levelTimer <= 0f) SetWeapon(0, false); // süre bitti, Lazer'e dön
        }
    }

    // Aktif prototipin "Atış Şekli" değerlerine göre mermileri kopyalar (switch yok)
    private void Fire()
    {
        Bullet prototype = CurrentBullet;
        cooldown = 1f / prototype.fireRate;

        for (int i = 0; i < prototype.shotCount; i++)
        {
            // t: -0.5 (en sol) ... +0.5 (en sağ). Tek mermide 0.
            float t = prototype.shotCount == 1 ? 0f : (float)i / (prototype.shotCount - 1) - 0.5f;

            Vector3 spawnPos = firePoint.position + Vector3.right * (t * prototype.shotSpacing);
            float angle = -t * 2f * prototype.spreadAngle;
            Vector2 dir = Quaternion.Euler(0f, 0f, angle) * Vector2.up;

            prototype.Clone(spawnPos, dir);                           // PROTOTYPE
            SparkEffect.Play(spawnPos, prototype.sparkColor, 8);      // çıkış kıvılcımı
        }
    }

    // GameManager her düşman ölünce çağırır
    public void RegisterKill()
    {
        combo++;
        if (combo >= killsToUpgrade)
        {
            combo = 0;
            SetWeapon(Mathf.Min(level + 1, bulletPrototypes.Length - 1), true); // ÖDÜL
        }
        ComboChanged?.Invoke(combo);
    }

    private void SetWeapon(int newLevel, bool isReward)
    {
        level = newLevel;
        levelTimer = bulletDurations[level];
        WeaponChanged?.Invoke(CurrentBullet, isReward);
    }

    // Düşman gemiye çarparsa
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent(out Enemy enemy) || !enemy.IsAlive) return;
        enemy.Kill(false);
        Health.TakeDamage(1);
    }

    private void OnDamaged()
    {
        combo = 0;
        ComboChanged?.Invoke(combo);
    }
}
