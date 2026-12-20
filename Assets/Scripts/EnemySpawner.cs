using UnityEngine;

// "Rastgele sıralarda 3 gemiden biri rastgele bir şekilde ekranın üst bölümünden gelir."
// PROTOTYPE: Elindeki 3 prototipten (prefab) rastgele birini seçip kopyalar.
public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private Enemy[] prototypes;       // 3 düşman prefab'ı
    [SerializeField] private float minInterval = 0.8f;
    [SerializeField] private float maxInterval = 2.0f;
    [SerializeField] private float edgePadding = 1f;

    private float timer = 1f;

    private void Update()
    {
        timer -= Time.deltaTime;
        if (timer > 0f) return;

        timer = Random.Range(minInterval, maxInterval);              // rastgele bekleme

        Enemy prototype = prototypes[Random.Range(0, prototypes.Length)];  // rastgele gemi
        float x = Random.Range(ScreenBounds.Left + edgePadding,            // rastgele konum
                               ScreenBounds.Right - edgePadding);

        prototype.Clone(new Vector3(x, ScreenBounds.Top + 1f, 0f));
    }
}
