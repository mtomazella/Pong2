using System.Collections.Generic;
using UnityEngine;

public class Explosion : Power
{
    private readonly float force;
    private readonly float aoeRadius;
    private readonly GameObject explosionParticlesPrefab;

    public Explosion(
        Sprite icon,
        AudioClip activateSound,
        float timeToLiveSec,
        bool isPassive,
        float force,
        float aoeRadius,
        GameObject explosionParticlesPrefab
    )
        : base(icon, activateSound, timeToLiveSec, isPassive)
    {
        this.force = force;
        this.aoeRadius = aoeRadius;
        this.explosionParticlesPrefab = explosionParticlesPrefab;
    }

    private void TriggerExplosion()
    {
        if (explosionParticlesPrefab == null)
        {
            Debug.LogWarning("Explosion particles prefab is not set.");
        }

        GameObject.Instantiate(
            explosionParticlesPrefab,
            player.transform.position,
            (player.playerId == 1) ? Quaternion.Euler(0, 0, 180) : Quaternion.identity
        );
    }

    public override void Activate(Player player)
    {
        base.Activate(player);

        TriggerExplosion();

        GameManager.instance.balls.ForEach(ball =>
        {
            if (ball == null)
                return;

            Vector2 direction = ball.transform.position - player.transform.position;

            float distance = direction.magnitude;
            if (distance < 0.1f)
                distance = 0.1f; // Prevent division by zero

            if (distance > aoeRadius)
                return;

            Vector2 forceVector = direction.normalized * force;
            ball.GetComponent<Rigidbody2D>().AddForce(forceVector, ForceMode2D.Impulse);
        });
    }

    public override void Destroy()
    {
        base.Destroy();
    }

    public override bool AiShouldUse()
    {
        foreach (GameObject ball in GameManager.instance?.balls ?? new List<GameObject>())
        {
            if (ball == null)
                continue;

            GameObject playerObject = GameObject.Find($"Player{player.playerId + 1}");
            if (playerObject == null)
            {
                Debug.LogError($"Player object not found for playerId {player.playerId}");
                continue;
            }

            float distance = Vector2.Distance(
                ball.transform.position,
                playerObject.transform.position
            );
            bool movingTowardsPlayer =
                ball.GetComponent<Rigidbody2D>().linearVelocityX * (player.playerId == 0 ? -1 : 1)
                > 0;

            if (distance <= aoeRadius && !movingTowardsPlayer)
                return true;
        }
        return false;
    }
}
