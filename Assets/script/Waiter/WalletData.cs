using System;
using UnityEngine;

/// <summary>
/// Кошелёк — ScriptableObject, данные не перезаписываются в рантайме напрямую.
/// Используй Add/Spend, подписывайся на OnChanged для UI.
/// </summary>
[CreateAssetMenu(menuName = "Economy/Wallet")]
public class WalletData : ScriptableObject
{
    [SerializeField] private float balance;

    public float Balance => balance;

    public event Action<float> OnChanged;

    public void Add(float amount)
    {
        balance += amount;
        OnChanged?.Invoke(balance);
    }

    public bool Spend(float amount)
    {
        if (balance < amount)
            return false;

        balance -= amount;
        OnChanged?.Invoke(balance);
        return true;
    }

    // Сброс между сессиями/днями
    public void Reset()
    {
        balance = 0f;
        OnChanged?.Invoke(balance);
    }
}
