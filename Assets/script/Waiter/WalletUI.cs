using System.Collections;
using UnityEngine;
using TMPro;

/// <summary>
/// HUD баланса — показывает деньги.
///
/// Настройка:
/// Screen Space Overlay → Panel (walletPanel)
///   └── TMP_Text (balanceText) — сюда пишется баланс
///
/// Поведение:
///   - При изменении баланса (WalletData.OnChanged) — показывается на autoHideDelay сек
///   - C — переключить видимость вручную (работает совместно с листком)
/// </summary>
public class WalletUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject walletPanel;
    [SerializeField] private TMP_Text   balanceText;
    [Tooltip("TMP_Text для отображения дельты — например +150$. Опционально.")]
    [SerializeField] private TMP_Text   deltaText;

    [Header("Данные")]
    [SerializeField] private WalletData wallet;

    [Header("Настройки")]
    [SerializeField] private float autoHideDelay = 3f;

    private bool      _manuallyVisible;
    private Coroutine _autoHideCoroutine;
    private float     _lastBalance;

    private void Start()
    {
        walletPanel.SetActive(false);
        if (deltaText != null) deltaText.gameObject.SetActive(false);

        if (wallet != null)
        {
            _lastBalance = wallet.Balance;
            UpdateBalanceText(wallet.Balance);
            wallet.OnChanged += HandleBalanceChanged;
        }
    }

    private void OnDestroy()
    {
        if (wallet != null)
            wallet.OnChanged -= HandleBalanceChanged;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            _manuallyVisible = !_manuallyVisible;

            if (_manuallyVisible)
            {
                StopAutoHide();
                walletPanel.SetActive(true);
            }
            else
            {
                walletPanel.SetActive(false);
            }
        }
    }

    // ── Обработка изменения баланса ───────────────────────────────────────────

    private void HandleBalanceChanged(float newBalance)
    {
        float delta = newBalance - _lastBalance;
        _lastBalance = newBalance;

        UpdateBalanceText(newBalance);

        if (deltaText != null && delta != 0f)
            StartCoroutine(ShowDelta(delta));

        // Показываем панель автоматически
        ShowAutomatic();
    }

    private void UpdateBalanceText(float balance)
    {
        if (balanceText != null)
            balanceText.text = $"{balance:F0}$";
    }

    private IEnumerator ShowDelta(float delta)
    {
        deltaText.text = delta > 0 ? $"+{delta:F0}$" : $"{delta:F0}$";
        deltaText.gameObject.SetActive(true);
        yield return new WaitForSeconds(2f);
        deltaText.gameObject.SetActive(false);
    }

    // ── Видимость ─────────────────────────────────────────────────────────────

    private void ShowAutomatic()
    {
        if (_manuallyVisible) return;

        walletPanel.SetActive(true);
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
            walletPanel.SetActive(false);
        _autoHideCoroutine = null;
    }
}
