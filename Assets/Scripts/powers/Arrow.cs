using UnityEngine;

public class Arrow : Power
{
    private GameObject arrowPrefab;

    public Arrow(
        Sprite icon,
        AudioClip activateSound,
        float timeToLiveSec,
        bool isPassive,
        GameObject arrowPrefab
    )
        : base(icon, activateSound, timeToLiveSec, isPassive)
    {
        this.arrowPrefab = arrowPrefab;
    }

    public override void Activate(Player player)
    {
        base.Activate(player);
        GameObject arrowInstance = GameObject.Instantiate(
            arrowPrefab,
            player.transform.position + new Vector3(player.playerId == 0 ? 1f : -1f, 0, 0),
            Quaternion.identity
        );
        arrowInstance
            .GetComponent<ArrowController>()
            .SetDirection(player.playerId == 0 ? Vector2.right : Vector2.left);
        GameManager.instance.AcknowledgeThreat(arrowInstance);
    }

    public override void Destroy()
    {
        base.Destroy();
    }

    public override bool AiShouldUse()
    {
        int ballQuantity = GameManager.instance.balls?.Count ?? 0;
        int ballsTowardsOpponent =
            GameManager
                .instance.balls?.FindAll(ball =>
                    ball != null
                    && ball.GetComponent<Rigidbody2D>().linearVelocityX
                        * (player.playerId == 0 ? 1 : -1)
                        < 0
                )
                .Count
            ?? 0;

        if (ballQuantity > 3 && ballsTowardsOpponent > 2)
        {
            return true;
        }
        return false;
    }
}
