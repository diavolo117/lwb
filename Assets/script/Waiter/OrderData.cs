using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Food/Order")]
public class OrderData : ScriptableObject
{
    [Header("Состав бургера (для логики)")]
    public List<FoodComponentType> requiredComponents = new();

    [Header("Текст заказа (для UI листа)")]
    [Tooltip("Человекочитаемый текст. Например: 'Двойной чизбургер с помидоркой'")]
    [TextArea(2, 4)]
    public string description = "";

    [Header("Базовая выплата")]
    public float basePayout = 100f;
}