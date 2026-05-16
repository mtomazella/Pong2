using UnityEngine;

[CreateAssetMenu(fileName = "ArrowDefinition", menuName = "Pong/Powers/Arrow")]
public class ArrowDefinition : PowerDefinition
{
    [SerializeField]
    private GameObject arrowPrefab;

    public override Power CreatePower()
    {
        return new Arrow(Icon, ActivateSound, TimeToLiveSec, IsPassive, arrowPrefab);
    }
}
