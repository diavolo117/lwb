using System;
using UnityEngine;

[System.Serializable]
public struct ShopSlot
{
    [Tooltip("Название набора — для логов и будущего UI")]
    public string label;
    public GameObject packPrefab;
    public float price;
}

/// <summary>
/// Интерактивный экран-магазин.
///
/// Когда игрок заходит в триггер-зону:
///   — блокируется E-интеракт и захват руки (InteractionController проверяет IsActive)
///   — курсор разлочивается
///   — ЛКМ стреляет рейкастом по buttonAreas
///
/// Настройка в редакторе:
///   1. На объект экрана вешаешь этот скрипт
///   2. Создаёшь 6 дочерних GameObject'ов с BoxCollider (кнопки)
///      — они должны быть на слое buttonLayer
///   3. Назначаешь их в buttonAreas[0..5]
///   4. Заполняешь slots[0..5]: label, packPrefab, price
///   5. Отдельный BoxCollider (isTrigger) на этом же объекте — зона входа
/// </summary>
public class ShopScreen : MonoBehaviour
{
    // Статический флаг — InteractionController читает его чтобы блокировать E и ЛКМ
    public static bool IsActive { get; private set; }

    public event Action OnPurchased;

    [Header("Слоты (6 штук)")]
    [SerializeField] private ShopSlot[] slots = new ShopSlot[6];

    [Header("Кнопки — дочерние объекты с коллайдерами")]
    [SerializeField] private Transform[] buttonAreas = new Transform[6];

    [Header("Точка спавна паков")]
    [SerializeField] private Transform spawnPoint;

    [Header("Экономика")]
    [SerializeField] private WalletData wallet;

    [Header("Рейкаст")]
    [SerializeField] private Camera playerCamera;
    [Tooltip("Слой на котором лежат buttonAreas")]
    [SerializeField] private LayerMask buttonLayer;
    [SerializeField] private float rayDistance = 5f;

    private void Update()
    {
        if (!IsActive) return;
        if (Input.GetMouseButtonDown(0)) TryClick();
    }

    // ── Зона входа/выхода ────────────────────────────────────────

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        EnterMode();
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        ExitMode();
    }

    private void EnterMode()
    {
        IsActive = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void ExitMode()
    {
        IsActive = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // ── Клик ─────────────────────────────────────────────────────

    private void TryClick()
    {
        if (playerCamera == null)
        {
            Debug.LogWarning("[ShopScreen] playerCamera не назначена");
            return;
        }

        Ray ray = playerCamera.ScreenPointToRay(Input.mousePosition);

        if (!Physics.Raycast(ray, out RaycastHit hit, rayDistance, buttonLayer))
            return;

        for (int i = 0; i < buttonAreas.Length; i++)
        {
            if (buttonAreas[i] != null && hit.collider.transform == buttonAreas[i])
            {
                Buy(i);
                return;
            }
        }
    }

    private void Buy(int index)
    {
        if (index >= slots.Length) return;

        var slot = slots[index];

        if (slot.packPrefab == null)
        {
            Debug.LogWarning($"[ShopScreen] слот {index} ({slot.label}): packPrefab не назначен");
            return;
        }

        if (!wallet.Spend(slot.price))
        {
            Debug.Log($"[ShopScreen] недостаточно денег для «{slot.label}» (нужно {slot.price})");
            return;
        }

        Vector3 pos = spawnPoint != null ? spawnPoint.position : transform.position + Vector3.up * 2f;
        Quaternion rot = spawnPoint != null ? spawnPoint.rotation : Quaternion.identity;

        Instantiate(slot.packPrefab, pos, rot);
        Debug.Log($"[ShopScreen] куплено: {slot.label}");
        OnPurchased?.Invoke();
    }

    // На случай если игрок умрёт/телепортируется — чистим состояние
    private void OnDisable()
    {
        if (IsActive) ExitMode();
    }
}