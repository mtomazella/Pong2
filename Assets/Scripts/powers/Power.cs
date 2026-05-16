using UnityEngine;

public abstract class Power
{
    protected Player player { get; private set; }

    public float timeToLiveSec { get; protected set; }
    public bool isPassive { get; protected set; }
    public Sprite icon;
    public AudioClip activateSound;

    public Power(
        Sprite icon,
        AudioClip activateSound,
        float timeToLiveSec = 5f,
        bool isPassive = true
    )
    {
        this.icon = icon;
        this.activateSound = activateSound;
        this.timeToLiveSec = timeToLiveSec;
        this.isPassive = isPassive;
    }

    public virtual void Activate(Player player)
    {
        this.player = player;
        AudioManager.instance.PlaySound(activateSound);
    }

    public virtual void SetOwner(Player player)
    {
        this.player = player;
    }

    public virtual void Destroy() { }

    public virtual bool AiShouldUse() => true;
}
