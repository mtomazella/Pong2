using UnityEngine;

class PlayerController : MonoBehaviour
{
    private Player player;

    [SerializeField]
    string _axis;

    [SerializeField]
    string _fireAxis;

    void Awake()
    {
        player = GetComponent<Player>();
    }

    void Update()
    {
        player.Move(Input.GetAxis(_axis));

        if (Input.GetAxis(_fireAxis) < 0)
        {
            player.UsePower(0);
        }
        if (Input.GetAxis(_fireAxis) > 0)
        {
            player.UsePower(1);
        }
    }
}
