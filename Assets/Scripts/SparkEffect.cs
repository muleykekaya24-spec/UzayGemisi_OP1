using UnityEngine;

// PATTERN: FLYWEIGHT (Particle effects)
// "Merminin çıktığı noktada kıvılcımlar gösterilir."
// Her mermiye ayrı bir ParticleSystem koymak yerine sahnede TEK bir ParticleSystem var
// ve bütün kıvılcımlar onu paylaşır.
//   Paylaşılan veri : materyal, şekil, ömür, boyut (ParticleSystem ayarları)
//   Dışarıdan veri  : konum ve renk (her çağrıda verilir)
[RequireComponent(typeof(ParticleSystem))]
public class SparkEffect : MonoBehaviour
{
    private static ParticleSystem shared;

    private void Awake()
    {
        shared = GetComponent<ParticleSystem>();
    }

    public static void Play(Vector3 position, Color color, int count)
    {
        if (shared == null) return;

        var emitParams = new ParticleSystem.EmitParams
        {
            position = position,
            startColor = color,
            applyShapeToPosition = true
        };
        shared.Emit(emitParams, count);
    }
}
