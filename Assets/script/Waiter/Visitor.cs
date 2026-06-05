using System;
using UnityEngine;

public class Visitor : MonoBehaviour, IInteractable
{
    [Header("Данные")]
    [SerializeField] private OrderData order;
    [SerializeField] private OrderScoringConfig scoringConfig;

    [Header("Кошелёк игры")]
    [SerializeField] private WalletData wallet;

    public event Action OnOrderTaken;
    public event Action OnServed;
    public event Action<OrderResult> OnOrderReceived;
    public event Action<Visitor> OnVisitorLeaving;

    private bool _activated;
    private bool _served;

    // IInteractable — игрок жмёт E рядом с посетителем
    public void Interact(PlayerOrderSheet orderSheet)
    {
        if (_activated) return;
        _activated = true;

        // Показываем рецепт в листке заказов
        orderSheet?.AddOrder(this, order);

        OnOrderTaken?.Invoke();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!_activated) return;
        if (_served) return;

        var burger = other.GetComponent<BurgerBase>();
        if (burger == null) return;

        // Только закрытый бургер засчитывается
        if (!burger.IsSealed) return;

        Serve(burger);
    }

    private void Serve(BurgerBase burger)
    {
        _served = true;

        var result = OrderEvaluator.Evaluate(order, burger, scoringConfig);
        wallet.Add(result.finalPayout);

        OnServed?.Invoke();
        OnOrderReceived?.Invoke(result);

        Invoke(nameof(Leave), 2f);
    }

    private void Leave()
    {
        OnVisitorLeaving?.Invoke(this);
        Destroy(gameObject);
    }

    public OrderData Order => order;
}