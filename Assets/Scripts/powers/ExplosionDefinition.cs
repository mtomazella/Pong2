using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "ExplosionDefinition", menuName = "Pong/Powers/Explosion")]
public class ExplosionDefinition : PowerDefinition
{
    [SerializeField, Min(0.01f)]
    private float force = 2f;

    [SerializeField]
    private float aoeRadius = 2.5f;

    [SerializeField]
    private GameObject explosionParticlesPrefab;

    public override Power CreatePower()
    {
        return new Explosion(
            Icon,
            ActivateSound,
            TimeToLiveSec,
            IsPassive,
            force,
            aoeRadius,
            explosionParticlesPrefab
        );
    }
}
