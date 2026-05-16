using UnityEngine;

public class PowerIcon : MonoBehaviour
{
    public int playerId { get; private set; }

    public void SetPlayerId(int playerId)
    {
        this.playerId = playerId;
    }
}