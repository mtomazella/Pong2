using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Dependencies.NCalc;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField]
    private float initialSpeed = 6f;
    public float speed { get; set; }

    [SerializeField]
    private GameObject canvas;

    [SerializeField]
    private GameObject powerIconPrefab;

    [SerializeField]
    private Sprite emptySlotIcon;
    private List<Power> passives = new List<Power>();
    public Power powerSlot0 = null;
    public Power powerSlot1 = null;

    public static int totalPlayerCount = 0;
    public int playerId;

    public void Awake()
    {
        speed = initialSpeed;
        playerId = totalPlayerCount++;

        UpdatePowerUI();
    }

    public void Move(float direction)
    {
        transform.Translate(new Vector3(0, direction * Time.deltaTime * speed, 0));
        transform.position = new Vector3(
            transform.position.x,
            Mathf.Clamp(transform.position.y, -2.6f, 2.6f),
            transform.position.z
        );
    }

    public void ReceivePower(Power power)
    {
        AudioManager.instance.Pickup();
        power.SetOwner(this);
        if (power.isPassive)
        {
            passives.Add(power);
            ActivatePower(power);
        }
        else
        {
            if (powerSlot0 == null)
            {
                powerSlot0 = power;
            }
            else if (powerSlot1 == null)
            {
                powerSlot1 = power;
            }
        }
        UpdatePowerUI();
    }

    public void UsePower(int slotNumber)
    {
        if (slotNumber == 0 && powerSlot0 != null)
        {
            ActivatePower(powerSlot0);
            powerSlot0 = null;
        }
        else if (slotNumber == 1 && powerSlot1 != null)
        {
            ActivatePower(powerSlot1);
            powerSlot1 = null;
        }
        UpdatePowerUI();
    }

    private void ActivatePower(Power power)
    {
        if (power == null)
        {
            return;
        }
        power.Activate(this);
        UpdatePowerUI();
        StartCoroutine(ExpirePower(power));
    }

    private IEnumerator ExpirePower(Power power)
    {
        yield return new WaitForSeconds(power.timeToLiveSec);

        AudioManager.instance.Timeup();
        power.Destroy();
        passives.Remove(power);
        UpdatePowerUI();
    }

    private void MovePowerIconToPosition(Transform powerIconTransform, int slotNumber)
    {
        Vector2 position = new Vector2((50f * slotNumber + 70f) * (playerId == 0 ? -1 : 1), -22f);
        RectTransform powerIconRect = powerIconTransform.GetComponent<RectTransform>();
        if (powerIconRect != null)
        {
            powerIconRect.anchoredPosition = position;
        }
        else
        {
            powerIconTransform.localPosition = new Vector3(position.x, position.y, 0);
        }
    }

    private PowerIcon InstantiatePowerIcon(Sprite icon, int slotNumber)
    {
        GameObject powerIcon = Instantiate(powerIconPrefab, canvas.transform);

        MovePowerIconToPosition(powerIcon.transform, slotNumber);

        powerIcon.GetComponent<UnityEngine.UI.Image>().sprite = icon;

        PowerIcon powerIconController = powerIcon.GetComponent<PowerIcon>();
        if (powerIconController != null)
        {
            powerIconController.SetPlayerId(playerId);
            return powerIconController;
        }
        else
        {
            Debug.LogError("PowerIcon component not found on prefab.");
            return null;
        }
    }

    private void UpdatePowerUI()
    {
        if (canvas == null)
        {
            return;
        }

        List<GameObject> powerChildren = new List<GameObject>();
        foreach (Transform child in canvas.transform)
        {
            PowerIcon powerIcon = child.GetComponent<PowerIcon>();
            if (powerIcon != null && powerIcon.playerId == playerId)
            {
                powerChildren.Add(child.gameObject);
            }
        }

        foreach (GameObject powerChild in powerChildren)
        {
            Destroy(powerChild);
        }

        InstantiatePowerIcon(powerSlot0 != null ? powerSlot0.icon : emptySlotIcon, 0);
        InstantiatePowerIcon(powerSlot1 != null ? powerSlot1.icon : emptySlotIcon, 1);

        for (int i = 0; i < passives.Count; i++)
        {
            InstantiatePowerIcon(passives[i].icon, i + 2);
        }
    }
}
