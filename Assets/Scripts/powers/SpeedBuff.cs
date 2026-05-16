using UnityEngine;

public class SpeedBuff : Power
{
    private readonly float speedMultiplier;

    public SpeedBuff(
        Sprite icon,
        AudioClip activateSound,
        float timeToLiveSec,
        bool isPassive,
        float speedMultiplier
    )
        : base(icon, activateSound, timeToLiveSec, isPassive)
    {
        this.timeToLiveSec = timeToLiveSec;
        this.isPassive = isPassive;
        this.speedMultiplier = speedMultiplier;
    }

    public override void Activate(Player player)
    {
        base.Activate(player);
        player.speed *= speedMultiplier;
    }

    public override void Destroy()
    {
        base.Destroy();
        player.speed /= speedMultiplier;
    }
}
