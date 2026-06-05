using System.Collections.Generic;
using UnityEngine;

public class OrderResult
{
    public float finalPayout;
    public float payoutFraction;

    public int missingCount;
    public int extraCount;
    public int wrongCookCount;

    public List<FoodComponentType> missingComponents = new();
    public List<FoodComponentType> extraComponents = new();

    public override string ToString() =>
        $"Payout: {finalPayout:F0} ({payoutFraction * 100:F0}%) | " +
        $"Missing: {missingCount} | Extra: {extraCount} | WrongCook: {wrongCookCount}";
}

public static class OrderEvaluator
{
    private static readonly HashSet<string> BadCookStages = new() { "raw", "burned" };

    public static OrderResult Evaluate(
        OrderData order,
        BurgerBase burger,
        OrderScoringConfig config)
    {
        var result = new OrderResult();

        if (order == null) { Debug.LogError("[OrderEvaluator] order == null"); return result; }
        if (burger == null) { Debug.LogError("[OrderEvaluator] burger == null"); return result; }
        if (config == null) { Debug.LogError("[OrderEvaluator] config == null"); return result; }

        var remaining = new List<FoodComponentType>(order.requiredComponents);

        foreach (var state in burger.Components)
        {
            if (state == null)
            {
                Debug.LogError("[OrderEvaluator] state == null в списке компонентов бургера");
                continue;
            }
            if (state.data == null)
            {
                Debug.LogError($"[OrderEvaluator] {state.name}: data == null, назначь ScriptableObject");
                continue;
            }

            var type = state.data.componentType;
            int idx = remaining.IndexOf(type);

            if (idx >= 0)
            {
                remaining.RemoveAt(idx);

                if (state.data.canBeCooked && state.data.cookStages != null && state.data.cookStages.Length > 0)
                {
                    string stageId = state.data.cookStages[state.StageIndex].stageId;
                    if (BadCookStages.Contains(stageId))
                        result.wrongCookCount++;
                }
            }
            else
            {
                result.extraComponents.Add(type);
                result.extraCount++;
            }
        }

        result.missingComponents = remaining;
        result.missingCount = remaining.Count;

        float fraction = 1f;
        fraction -= result.missingCount * config.penaltyPerMissingIngredient;
        fraction -= result.extraCount * config.penaltyPerExtraIngredient;
        fraction -= result.wrongCookCount * config.penaltyPerWrongCook;
        fraction = Mathf.Max(fraction, config.minimumPayoutFraction);

        result.payoutFraction = fraction;
        result.finalPayout = order.basePayout * fraction;

        return result;
    }
}