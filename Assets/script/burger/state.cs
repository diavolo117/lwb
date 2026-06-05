using UnityEngine;

public class FoodComponentState : MonoBehaviour
{
    [Header("Data")]
    public FoodComponentData data;

    [Header("Runtime (read only)")]
    [SerializeField] private float cookProgress;
    [SerializeField] private int currentStageIndex;

    public float CookProgress => cookProgress;
    public int StageIndex => currentStageIndex;

    private Renderer cachedRenderer;

    private void Awake()
    {
        cachedRenderer = GetComponentInChildren<Renderer>();
        ApplyStageVisual();
    }

    public void AddCookProgress(float amount)
    {
        if (!data.canBeCooked)
            return;

        cookProgress += amount;
        UpdateStage();
    }

    private void UpdateStage()
    {
        for (int i = data.cookStages.Length - 1; i >= 0; i--)
        {
            if (cookProgress >= data.cookStages[i].requiredProgress)
            {
                if (currentStageIndex != i)
                {
                    currentStageIndex = i;
                    ApplyStageVisual();
                }
                return;
            }
        }
    }

    private void ApplyStageVisual()
    {

        if (data == null)
            return;
        if (!data.canBeCooked)
            return;

        if (cachedRenderer == null)
            return;

        if (currentStageIndex < 0 || currentStageIndex >= data.cookStages.Length)
            return;

        var mat = data.cookStages[currentStageIndex].material;
        if (mat != null)
            cachedRenderer.material = mat;
    }
}
