using System;
using UnityEngine;

/// <summary>
/// Точка покупки компонентов.
/// Игрок жмёт E → списываются деньги → инстантиейтится пак префабов.
/// Количество и тип — в самом префабе (пустой GameObject с дочерними компонентами).
/// </summary>
public class ShopPoint : MonoBehaviour, IInteractable
{
    [Header("Товар")]
    [SerializeField] private GameObject packPrefab;
    [Tooltip("Куда спавнить пак — например пустой Transform под потолком")]
    [SerializeField] private Transform  spawnPoint;
    [SerializeField] private float      price = 50f;

    [Header("Кошелёк")]
    [SerializeField] private WalletData wallet;

    public event Action OnPurchased;

    public void Interact(PlayerOrderSheet orderSheet)
    {
        if (packPrefab == null)
        {
            Debug.LogWarning("[ShopPoint] packPrefab не назначен");
            return;
        }

        if (!wallet.Spend(price))
        {
            Debug.Log("[ShopPoint] недостаточно денег");
            return;
        }

        Vector3    pos = spawnPoint != null ? spawnPoint.position : transform.position + Vector3.up * 2f;
        Quaternion rot = spawnPoint != null ? spawnPoint.rotation : Quaternion.identity;
        Instantiate(packPrefab, pos, rot);

        OnPurchased?.Invoke();
    }
}
