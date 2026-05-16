using UnityEngine;

public abstract class PowerDefinition : ScriptableObject
{
    [SerializeField]
    private Sprite icon;

    [SerializeField, Min(0f)]
    private float timeToLiveSec = 5f;

    [SerializeField]
    private bool isPassive = true;

    [SerializeField]
    private AudioClip activateSound;

    public Sprite Icon => icon;
    public float TimeToLiveSec => timeToLiveSec;
    public bool IsPassive => isPassive;
    public AudioClip ActivateSound => activateSound;
    public abstract Power CreatePower();
}
