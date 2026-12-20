using System;
using UnityEngine;

// PATTERN: COMPONENTS
//   Can, hem oyuncunun hem düşmanın ortak sorumluluğu. İki ayrı yerde yazmak yerine
//   tek bir bileşen olarak yazıldı; Player'a da Enemy'ye de aynı bileşen takılıyor.
//
// PATTERN: OBSERVER (yayıncı tarafı)
//   Can değişince olay yayınlar. Düşmanın renk değiştirmesi ve can barı UI'ı bu olayları
//   dinler. Health, kimin dinlediğini bilmez.
public class Health : MonoBehaviour
{
    [SerializeField] private int maxHealth = 3;

    public int Current { get; private set; }
    public int Max => maxHealth;
    public bool IsAlive => Current > 0;

    public event Action<int, int> HealthChanged; // (şimdiki can, max can)
    public event Action Damaged;
    public event Action Died;

    private void Awake()
    {
        Current = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (!IsAlive) return;

        Current = Mathf.Max(0, Current - amount);
        HealthChanged?.Invoke(Current, maxHealth);
        Damaged?.Invoke();

        if (Current == 0) Died?.Invoke();
    }
}
