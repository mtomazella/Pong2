using UnityEngine;
using UnityEngine.UIElements;

public class PowerPickupController : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Power power;

    [SerializeField]
    private PowerCatalog powerCatalog;
    private int powerIndex;
    private Vector2 initialPosition;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (powerCatalog == null)
        {
            Debug.LogError($"{name} is missing a PowerCatalog reference.");
            enabled = false;
            return;
        }

        powerIndex = Random.Range(0, powerCatalog.Powers.Count);

        PowerDefinition powerDefinition = powerCatalog.GetPower(powerIndex);
        if (powerDefinition == null)
        {
            Debug.LogError($"{name} has an invalid power index: {powerIndex}.");
            enabled = false;
            return;
        }

        if (powerDefinition.Icon != null)
        {
            spriteRenderer.sprite = powerDefinition.Icon;
        }

        power = powerDefinition.CreatePower();

        initialPosition = new Vector2(Random.Range(-8f, 8f), Random.Range(-4f, 4f));
        transform.position = initialPosition;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.gameObject.CompareTag("Ball"))
            return;

        BallMovement ballMovement = collision.gameObject.GetComponent<BallMovement>();
        if (ballMovement.ownedByPlayerId == -1)
            return;

        int playerId = ballMovement.ownedByPlayerId;
        Player player = GameObject.Find("Player" + (playerId + 1)).GetComponent<Player>();
        player.ReceivePower(power);

        Destroy(gameObject);
    }
}
