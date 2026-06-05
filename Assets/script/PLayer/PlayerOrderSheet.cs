using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

/// <summary>
/// Листок заказов — индивидуальный для каждого игрока.
///
/// Настройка Canvas:
/// Screen Space Overlay → Panel (orderPanel)
///   ├── SlotText[0]  ← TMP_Text, первый слот
///   ├── SlotText[1]  ← TMP_Text, второй слот
///   └── SlotText[2]  ← TMP_Text, третий слот
/// Назначь все три в массив slotTexts в инспекторе.
///
/// Управление:
///   C — переключить видимость листка
///   Взятие заказа — показывает листок на autoHideDelay секунд, потом прячет
/// </summary>
public class PlayerOrderSheet : MonoBehaviour
{
    [Header("UI — листок")]
    [SerializeField] private GameObject orderPanel;
    [Tooltip("Ровно 3 TMP_Text — по одному на каждый слот")]
    [SerializeField] private TMP_Text[] slotTexts = new TMP_Text[3];
    [Tooltip("Текст который показывается если все слоты заняты")]
    [SerializeField] private TMP_Text fullNoticeText;

    [Header("UI — деньги (управляется WalletUI)")]
    // Деньги вынесены в отдельный скрипт WalletUI — здесь не нужны

    [Header("Настройки")]
    [SerializeField] private float autoHideDelay = 4f;
    [Tooltip("Сколько секунд показывать уведомление 'лист полон'")]
    [SerializeField] private float fullNoticeTime = 2f;

    private const int MaxOrders = 3;

    // Список сохраняет порядок — важно для слотов
    private readonly List<(Visitor visitor, OrderData order)> _orders = new();

    private bool _manuallyVisible; // включён ли листок через C
    private Coroutine _autoHideCoroutine;
    private Coroutine _fullNoticeCoroutine;

    private void Start()
    {
        orderPanel.SetActive(false);
        if (fullNoticeText != null)
            fullNoticeText.gameObject.SetActive(false);
        RefreshSlots();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            _manuallyVisible = !_manuallyVisible;

            if (_manuallyVisible)
            {
                // Если вручную открыли — отменяем автоскрытие
                StopAutoHide();
                orderPanel.SetActive(true);
            }
            else
            {
                orderPanel.SetActive(false);
            }
        }
    }

    // ── Публичное API (вызывается из Visitor) ─────────────────────────────────

    // Возвращает false если слоты заняты — Visitor не помечает заказ как взятый
    public bool AddOrder(Visitor visitor, OrderData order)
    {
        if (_orders.Count >= MaxOrders)
        {
            ShowFullNotice();
            return false;
        }

        _orders.Add((visitor, order));
        RefreshSlots();
        ShowAutomatic(); // показываем листок на autoHideDelay секунд
        return true;
    }

    public void CompleteOrder(Visitor visitor, float payout)
    {
        int idx = _orders.FindIndex(e => e.visitor == visitor);
        if (idx < 0) return;

        _orders.RemoveAt(idx);
        // Заказы после удалённого сдвигаются вверх автоматически (List)
        RefreshSlots();
        ShowAutomatic();
    }

    public void RemoveOrder(Visitor visitor)
    {
        int idx = _orders.FindIndex(e => e.visitor == visitor);
        if (idx < 0) return;

        _orders.RemoveAt(idx);
        RefreshSlots();
    }

    // ── Слоты ─────────────────────────────────────────────────────────────────

    private void RefreshSlots()
    {
        for (int i = 0; i < slotTexts.Length; i++)
        {
            if (slotTexts[i] == null) continue;

            if (i < _orders.Count)
            {
                string desc = _orders[i].order.description;
                if (string.IsNullOrEmpty(desc))
                    desc = _orders[i].order.name;
                slotTexts[i].text = $"• {desc}";
                slotTexts[i].enabled = true;
            }
            else
            {
                // Пустой слот — показываем placeholder или скрываем
                slotTexts[i].text = "";
                slotTexts[i].enabled = false;
            }
        }
    }

    // ── Видимость ─────────────────────────────────────────────────────────────

    // Показывает панель автоматически и прячет через autoHideDelay
    // если игрок не держит её открытой вручную через C
    private void ShowAutomatic()
    {
        if (_manuallyVisible) return; // C открыл — не вмешиваемся

        orderPanel.SetActive(true);
        StopAutoHide();
        _autoHideCoroutine = StartCoroutine(AutoHideRoutine());
    }

    private void StopAutoHide()
    {
        if (_autoHideCoroutine != null)
        {
            StopCoroutine(_autoHideCoroutine);
            _autoHideCoroutine = null;
        }
    }

    private IEnumerator AutoHideRoutine()
    {
        yield return new WaitForSeconds(autoHideDelay);

        if (!_manuallyVisible)
            orderPanel.SetActive(false);

        _autoHideCoroutine = null;
    }

    // ── Уведомление "лист полон" ──────────────────────────────────────────────

    private void ShowFullNotice()
    {
        if (fullNoticeText == null) return;

        if (_fullNoticeCoroutine != null)
            StopCoroutine(_fullNoticeCoroutine);

        _fullNoticeCoroutine = StartCoroutine(FullNoticeRoutine());
    }

    private IEnumerator FullNoticeRoutine()
    {
        fullNoticeText.text = "Листок полон!";
        fullNoticeText.gameObject.SetActive(true);
        yield return new WaitForSeconds(fullNoticeTime);
        fullNoticeText.gameObject.SetActive(false);
        _fullNoticeCoroutine = null;
    }
}