using UnityEngine;

[CreateAssetMenu(menuName = "Configs/ClickerConfig")]
public class ClickerConfig : ScriptableObject
{
    public int clickReward = 1;
    public int clickEnergyCost = 1;

    public int autoClickInterval = 3;

    public int energyRegenAmount = 10;
    public int energyRegenInterval = 10;

    public int maxEnergy = 1000;
}