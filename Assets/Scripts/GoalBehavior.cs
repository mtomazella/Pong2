using UnityEngine;

public class GoalBehavior : MonoBehaviour
{
    private int playerId;

    void Awake()
    {
        playerId = gameObject.tag == "Player1" ? 0 : 1;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        GameManager.instance.ScoreGoal(playerId);
    }
}
