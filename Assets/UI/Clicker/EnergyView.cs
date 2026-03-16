using TMPro;
using UnityEngine;
using Zenject;

public class EnergyView : MonoBehaviour
{
    [Inject] EnergyService energy;

    [SerializeField] TMP_Text text;

    void Start()
    {
        UpdateEnergy(energy.Energy);
        energy.OnEnergyChanged += UpdateEnergy;
    }

    void UpdateEnergy(int value)
    {
        text.text = "Energy: " + value;
    }
}