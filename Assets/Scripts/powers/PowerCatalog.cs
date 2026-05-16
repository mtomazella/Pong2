using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PowerCatalog", menuName = "Pong/Powers/Power Catalog")]
public class PowerCatalog : ScriptableObject
{
    [SerializeField] private List<PowerDefinition> powers = new List<PowerDefinition>();

    public IReadOnlyList<PowerDefinition> Powers => powers;

    public PowerDefinition GetPower(int index)
    {
        if (index < 0 || index >= powers.Count)
        {
            return null;
        }

        return powers[index];
    }
}