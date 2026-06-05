using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BurgerBase : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] private Transform stackOrigin;
    [SerializeField] private Transform attachTrigger;

    [Header("State (read only)")]
    [SerializeField] private bool isSealed;
    [SerializeField] private List<FoodComponentState> components = new();

    public event Action OnSealed;

    public IReadOnlyList<FoodComponentState> Components => components;
    public bool IsSealed => isSealed;
    public bool IsStarted => components.Count > 0;

    private float _stackTopLocal;
    private int _attachingCount;

    private void Awake()
    {
        if (stackOrigin == null)
        {
            Debug.LogError("[BurgerBase] stackOrigin не назначен!");
            return;
        }

        _stackTopLocal = transform.InverseTransformPoint(stackOrigin.position).y;
        UpdateTriggerPosition();

        var selfState = GetComponent<FoodComponentState>();
        if (selfState != null)
            components.Add(selfState);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isSealed)
            return;

        var state = other.GetComponent<FoodComponentState>();
        if (state == null)
            state = other.GetComponentInParent<FoodComponentState>();
        if (state == null)
            return;

        if (components.Contains(state))
            return;

        if (!CanAccept(state))
            return;

        StartCoroutine(AttachRoutine(state));
    }

    private bool CanAccept(FoodComponentState state)
    {
        if (state.data == null)
        {
            Debug.LogError($"[BurgerBase] {state.name}: data == null");
            return false;
        }

        if (components.Count == 0)
            return state.data.componentType == FoodComponentType.BunBottom;

        return true;
    }

    private IEnumerator AttachRoutine(FoodComponentState state)
    {
        _attachingCount++;

        Transform ingredient = state.transform;

        float worldHeight = GetWorldHeight(ingredient);
        float localHeight = worldHeight / transform.lossyScale.y;

        var grab = ingredient.GetComponent<Grabbable>();
        if (grab == null)
            grab = ingredient.GetComponentInParent<Grabbable>();
        grab?.DisableGrabbing();

        var rb = ingredient.GetComponent<Rigidbody>();
        if (rb == null)
            rb = ingredient.GetComponentInParent<Rigidbody>();
        if (rb != null)
            Destroy(rb);

        foreach (var col in ingredient.GetComponentsInChildren<Collider>())
            col.enabled = false;

        Transform root = state.transform;
        root.SetParent(transform);

        root.localPosition = new Vector3(0f, _stackTopLocal, 0f);
        root.localRotation = Quaternion.identity;

        _stackTopLocal += localHeight;
        UpdateTriggerPosition();

        components.Add(state);

        if (state.data.componentType == FoodComponentType.BunTop)
        {
            isSealed = true;
            OnSealed?.Invoke();
        }

        yield return null;

        _attachingCount--;
    }

    private void UpdateTriggerPosition()
    {
        if (attachTrigger == null)
            return;

        Vector3 local = attachTrigger.localPosition;
        local.y = _stackTopLocal;
        attachTrigger.localPosition = local;
    }

    private float GetWorldHeight(Transform t)
    {
        var renderers = t.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0)
        {
            Debug.LogWarning($"[BurgerBase] {t.name} нет Renderer, fallback 0.1f");
            return 0.1f;
        }

        Bounds combined = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            combined.Encapsulate(renderers[i].bounds);

        return combined.size.y;
    }

    public List<FoodComponentType> GetComponentTypes()
    {
        var result = new List<FoodComponentType>(components.Count);
        foreach (var c in components)
            result.Add(c.data.componentType);
        return result;
    }
}