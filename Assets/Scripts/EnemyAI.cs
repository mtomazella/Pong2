using System;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    Player player;

    [SerializeField]
    private float distanceWeight = 10f;

    [SerializeField]
    private float velocityWeight = 1f;

    void Awake()
    {
        player = GetComponent<Player>();
    }

    void HandleMovement()
    {
        GameObject priorityThreat = null;
        float priorityScore = 0;
        foreach (GameObject threat in GameManager.instance.threats)
        {
            if (!threat)
                continue;

            float velocity = threat.GetComponent<Rigidbody2D>().linearVelocityX;
            float distance = MathF.Abs(threat.transform.position.x - transform.position.x);
            float distanceScore = distanceWeight / distance;
            float velocityScore = velocityWeight * velocity * (player.playerId == 0 ? -1 : 1);
            float score = distanceScore * velocityScore;

            // if (player.playerId == 1)
            // {
            //     Debug.Log($"Velocity: {velocityScore}, distance: {distanceScore}, score: {score}");
            // }

            if (priorityThreat == null || score > priorityScore)
            {
                priorityThreat = threat;
                priorityScore = score;
            }
        }

        if (!priorityThreat)
            return;

        if (priorityThreat.transform.position.y > transform.position.y)
        {
            player.Move(1f);
        }
        else if (priorityThreat.transform.position.y < transform.position.y)
        {
            player.Move(-1f);
        }
        else
        {
            player.Move(0f);
        }
    }

    void HandlePowers()
    {
        if (player.powerSlot0 != null && player.powerSlot0.AiShouldUse())
        {
            player.UsePower(0);
        }
        else if (player.powerSlot1 != null && player.powerSlot1.AiShouldUse())
        {
            player.UsePower(1);
        }
    }

    void Update()
    {
        HandleMovement();
        HandlePowers();
    }
}
