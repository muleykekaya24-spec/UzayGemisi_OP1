using System.Collections.Generic;
using UnityEngine;

// Düşman gemisi.
// PROTOTYPE: 3 düşman da bu tek scripti kullanır; farkları prefab'daki değerlerdir.
//            Spawner prefab'ı (prototipi) Clone() ile kopyalar.
// OBSERVER : Kendi Health bileşenini dinler -> vurulunca rengi değişir, ölünce patlar.
[RequireComponent(typeof(Health), typeof(Rigidbody2D), typeof(SpriteRenderer))]
public class Enemy : MonoBehaviour
{
    [Header("Hareket")]
    [SerializeField] private float speed = 2f;
    [SerializeField] private float zigzagAmplitude = 0f;   // 0 = düz iner
    [SerializeField] private float zigzagFrequency = 0f;

    [Header("Puan")]
    [SerializeField] private int scoreValue = 10;

    [Header("Renk Değişimi")]
    [SerializeField] private Color damagedColor = new Color(1f, 0.25f, 0.25f); // can azaldıkça
    [SerializeField] private Color flashColor = Color.red;                     // vurulduğu an
    [SerializeField] private float flashDuration = 0.1f;
    [SerializeField] private Color explosionColor = new Color(1f, 0.6f, 0.1f);

    // Sahnedeki düşmanlar (roketin hedef bulması için)
    public static readonly List<Enemy> Active = new List<Enemy>();

    public int ScoreValue => scoreValue;
    public bool IsAlive => health.IsAlive;

    private Health health;
    private SpriteRenderer sr;
    private float startX;
    private float moveTime;
    private Color baseColor = Color.white;
    private float flashTimer;
    private bool givesScore = true;

    private void Awake()
    {
        health = GetComponent<Health>();
        sr = GetComponent<SpriteRenderer>();
        GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
        if (TryGetComponent(out Collider2D col)) col.isTrigger = true;
    }

    // OBSERVER: abone ol / aboneliği bırak
    private void OnEnable()
    {
        Active.Add(this);
        health.Damaged += OnDamaged;
        health.Died += OnDied;
    }

    private void OnDisable()
    {
        Active.Remove(this);
        health.Damaged -= OnDamaged;
        health.Died -= OnDied;
    }

    // PROTOTYPE: prefab kendinin bir kopyasını üretir
    public Enemy Clone(Vector3 position)
    {
        Enemy copy = Instantiate(this, position, transform.rotation);
        copy.startX = position.x;
        copy.moveTime = Random.Range(0f, 10f); // her biri zigzag'a farklı yerden başlasın
        return copy;
    }

    private void Update()
    {
        // Aşağı in + zigzag
        moveTime += Time.deltaTime;
        Vector3 pos = transform.position;
        pos.y -= speed * Time.deltaTime;
        pos.x = startX + Mathf.Sin(moveTime * zigzagFrequency) * zigzagAmplitude;
        transform.position = pos;

        // Kırmızı flaş bitince kalıcı renge dön
        if (flashTimer > 0f)
        {
            flashTimer -= Time.deltaTime;
            if (flashTimer <= 0f) sr.color = baseColor;
        }

        // Ekranın altından kaçtı
        if (pos.y < ScreenBounds.Bottom - 1f)
        {
            GameManager.Instance.EnemyEscaped();
            Destroy(gameObject);
        }
    }

    public void TakeDamage(int amount)
    {
        health.TakeDamage(amount);
    }

    // Oyuncuya çarpınca: puan vermeden öl
    public void Kill(bool awardScore)
    {
        givesScore = awardScore;
        health.TakeDamage(health.Current);
    }

    // "Mermi çarpınca canı düşer ve RENGİ DEĞİŞİR"
    private void OnDamaged()
    {
        float hpRatio = (float)health.Current / health.Max;
        baseColor = Color.Lerp(damagedColor, Color.white, hpRatio); // can azaldıkça kızarır
        sr.color = flashColor;                                      // anlık kırmızı flaş
        flashTimer = flashDuration;
    }

    private void OnDied()
    {
        SparkEffect.Play(transform.position, explosionColor, 40);   // patlama
        if (givesScore) GameManager.Instance.EnemyKilled(this);
        Destroy(gameObject);
    }

    public static Enemy FindNearest(Vector3 from)
    {
        Enemy nearest = null;
        float best = float.MaxValue;
        foreach (Enemy e in Active)
        {
            if (!e.IsAlive) continue;
            float d = (e.transform.position - from).sqrMagnitude;
            if (d < best) { best = d; nearest = e; }
        }
        return nearest;
    }
}
