using UnityEngine;

public enum FoodComponentType
{
    BunBottom,
    BunTop,
    Patty,
    Cheese,
    Lettuce,
    Tomato,
    Onion
}

[CreateAssetMenu(menuName = "Food/Component")]
public class FoodComponentData : ScriptableObject
{
    [Header("Identity")]
    public FoodComponentType componentType;

    [Header("Burger")]
    public bool canBeInBurger = true;

    [Header("Cooking")]
    public bool canBeCooked;
    public CookStage[] cookStages;
}

[System.Serializable]
public struct CookStage
{
    public string stageId;
    public float requiredProgress;
    public Material material;
}