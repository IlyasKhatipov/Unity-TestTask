using System;
using UnityEngine;
using Cysharp.Threading.Tasks;

public class EnergyService
{
    private int _energy;
    private int _maxEnergy = 1000;

    public int Energy => _energy;

    public event Action<int> OnEnergyChanged;

    public EnergyService()
    {
        _energy = _maxEnergy;
        StartRegen().Forget();
    }

    public bool TrySpend(int amount)
    {
        if (_energy < amount)
            return false;

        _energy -= amount;
        OnEnergyChanged?.Invoke(_energy);

        return true;
    }

    public void AddEnergy(int amount)
    {
        _energy = Mathf.Min(_maxEnergy, _energy + amount);
        OnEnergyChanged?.Invoke(_energy);
    }

    private async UniTaskVoid StartRegen()
    {
        while (true)
        {
            await UniTask.Delay(10000);

            AddEnergy(10);
        }
    }
}