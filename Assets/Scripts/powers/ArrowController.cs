using UnityEngine;

class ArrowController : MonoBehaviour
{
    [SerializeField]
    private float speed;

    [SerializeField]
    private Rigidbody2D rb;

    void Start()
    {
        rb.AddForce(transform.right * speed * rb.mass, ForceMode2D.Impulse);
    }

    public void SetDirection(Vector2 direction)
    {
        transform.rotation = Quaternion.Euler(
            0,
            0,
            Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg
        );
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (
            collision.gameObject.CompareTag("Player")
            || collision.gameObject.CompareTag("Player1")
            || collision.gameObject.CompareTag("Player2")
        )
        {
            AudioManager.instance.GenericExplosion();
            Destroy(gameObject);
        }
    }
}
