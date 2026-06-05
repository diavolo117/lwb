using UnityEngine;

/// <summary>
/// Настройки штрафов и бонусов за качество заказа.
/// Один экземпляр на всю игру, лежит в Resources или назначается через менеджер.
/// Все значения — множители к basePayout (0.0 - 1.0 и выше).
/// </summary>
[CreateAssetMenu(menuName = "Food/OrderScoringConfig")]
public class OrderScoringConfig : ScriptableObject
{
    [Header("Штраф за отсутствующий ингредиент")]
    [Tooltip("Вычитается за каждый недостающий компонент. 0.1 = -10% за штуку")]
    public float penaltyPerMissingIngredient = 0.1f;

    [Header("Штраф за лишний ингредиент")]
    [Tooltip("Вычитается за каждый компонент которого не было в заказе")]
    public float penaltyPerExtraIngredient = 0.05f;

    [Header("Штраф за неправильную прожарку")]
    [Tooltip("Вычитается за каждый компонент в недожаренной или пережаренной стадии")]
    public float penaltyPerWrongCook = 0.15f;

    [Header("Минимальная выплата")]
    [Tooltip("Нижний порог — посетитель платит хотя бы столько, даже если всё плохо. " +
             "0 = может не заплатить вообще")]
    [Range(0f, 1f)]
    public float minimumPayoutFraction = 0.0f;

    // Точки расширения: сюда можно добавить бонусы за спецкомпоненты,
    // например bonusForRatInBurger = 0.5f и обрабатывать их отдельно
}
