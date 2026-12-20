using UnityEngine;

// PATTERN: PROTOTYPE  ("Aynı zeminde farklı davranışlar sergilemesi")
// 3 mermi için 3 ayrı script YOK. Tek bir Bullet scripti var.
// Bu scripti taşıyan 3 prefab (Lazer, Ateş Topu, Roket) Inspector'da farklı değerlerle
// ayarlanır. Bu prefab'lar "prototip"tir; oyuncu ateş edince prototip Clone() ile kopyalanır.
// Aynı kod + farklı değerler = farklı davranış:
//   Lazer     : hızlı, düz, 2 namludan çift atış
//   Ateş Topu : 3'lü yelpaze, yavaşlar, büyür, 2 düşmanı delip geçer
//   Roket     : yavaş başlar hızlanır, en yakın düşmanı takip eder, alan hasarı verir
[RequireComponent(typeof(Rigidbody2D))]   // + bir Collider 2D ekle
public class Bullet : MonoBehaviour
{
    [Header("Genel")]
    public string displayName = "Lazer";
    public int damage = 1;
    public float fireRate = 6f;             // saniyede kaç atış
    public float lifetime = 3f;
    public Color sparkColor = Color.cyan;

    [Header("Atış Şekli")]
    public int shotCount = 1;               // tek seferde kaç mermi
    public float shotSpacing = 0f;          // mermiler arası yatay mesafe
    public float spreadAngle = 0f;          // yelpaze açısı (derece)

    [Header("Hız")]
    [SerializeField] private float startSpeed = 14f;
    [SerializeField] private float endSpeed = 14f;      // zamanla bu hıza ulaşır
    [SerializeField] private float acceleration = 0f;   // hız değişim miktarı (sn başına)

    [Header("Özel Davranışlar (0 = kapalı)")]
    [SerializeField] private float homingTurnSpeed = 0f; // > 0 ise düşmanı takip eder
    [SerializeField] private int pierceCount = 1;        // kaç düşmana çarpınca yok olur
    [SerializeField] private float growPerSecond = 0f;   // > 0 ise giderken büyür
    [SerializeField] private float splashRadius = 0f;    // > 0 ise alan hasarı verir
    [SerializeField] private int splashDamage = 1;

    private Vector2 direction;
    private float currentSpeed;
    private float age;
    private int hitsLeft;
    private Vector3 baseScale;
    private Enemy target;

    private void Awake()
    {
        GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic; // yerçekimi olmasın
        if (TryGetComponent(out Collider2D col)) col.isTrigger = true;
        else Debug.LogError($"{name}: Mermi prefab'ında Collider 2D yok!", this);
    }

    // PROTOTYPE: prefab (prototip) kendinin bir kopyasını üretir
    public Bullet Clone(Vector3 position, Vector2 dir)
    {
        Bullet copy = Instantiate(this, position, Quaternion.identity);
        copy.direction = dir.normalized;
        copy.currentSpeed = startSpeed;
        copy.hitsLeft = pierceCount;
        copy.baseScale = copy.transform.localScale;
        copy.FaceDirection();
        return copy;
    }

    private void Update()
    {
        float dt = Time.deltaTime;

        age += dt;
        if (age >= lifetime || ScreenBounds.IsOutside(transform.position))
        {
            Destroy(gameObject);
            return;
        }

        // Hedef takibi (sadece homingTurnSpeed > 0 olan mermide)
        if (homingTurnSpeed > 0f)
        {
            if (target == null || !target.IsAlive) target = Enemy.FindNearest(transform.position);
            if (target != null) SteerTowards(target.transform.position, dt);
        }

        // Hızlanma / yavaşlama
        currentSpeed = Mathf.MoveTowards(currentSpeed, endSpeed, acceleration * dt);
        transform.position += (Vector3)(direction * currentSpeed * dt);

        // Büyüme
        if (growPerSecond > 0f)
            transform.localScale += baseScale * (growPerSecond * dt);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.TryGetComponent(out Enemy enemy) || !enemy.IsAlive) return;

        enemy.TakeDamage(damage);
        SparkEffect.Play(transform.position, sparkColor, 8);   // çarpma kıvılcımı

        if (splashRadius > 0f) DamageArea(enemy);

        hitsLeft--;
        if (hitsLeft <= 0) Destroy(gameObject);
    }

    private void DamageArea(Enemy except)
    {
        foreach (Enemy e in Enemy.Active.ToArray())
        {
            if (e == except || !e.IsAlive) continue;
            if (Vector2.Distance(e.transform.position, transform.position) <= splashRadius)
                e.TakeDamage(splashDamage);
        }
    }

    private void SteerTowards(Vector3 targetPos, float dt)
    {
        Vector2 desired = ((Vector2)(targetPos - transform.position)).normalized;
        direction = Vector3.RotateTowards(direction, desired, homingTurnSpeed * Mathf.Deg2Rad * dt, 0f).normalized;
        FaceDirection();
    }

    private void FaceDirection()
    {
        // Sprite yukarı baktığı için -90 derece düzeltme
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }
}
