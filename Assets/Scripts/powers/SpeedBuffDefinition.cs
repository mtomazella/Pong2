using UnityEngine;

[CreateAssetMenu(fileName = "SpeedBuffDefinition", menuName = "Pong/Powers/Speed Buff")]
public class SpeedBuffDefinition : PowerDefinition
{
    [SerializeField, Min(0.01f)]
    private float speedMultiplier = 2f;

    public override Power CreatePower()
    {
        return new SpeedBuff(Icon, ActivateSound, TimeToLiveSec, IsPassive, speedMultiplier);
    }
}
