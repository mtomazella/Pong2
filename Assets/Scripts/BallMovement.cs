using UnityEngine;

public class BallMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    public int ownedByPlayerId { get; set; } = -1;

    [SerializeField]
    private float initialSpeed = 5f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        rb.AddForce(
            new Vector2(Random.Range(-1f, 1f), Random.Range(-0.5f, 0.5f)).normalized * initialSpeed,
            ForceMode2D.Impulse
        );
    }

    void Own(int playerId)
    {
        ownedByPlayerId = playerId;
        spriteRenderer.color = GameManager.playerColors[playerId];
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Ball"))
        {
            GameManager.instance.BallCollision();
        }
        if (collision.gameObject.name == "Player1")
        {
            Own(0);
        }
        else if (collision.gameObject.name == "Player2")
        {
            Own(1);
        }
    }
}
