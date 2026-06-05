using System;
using TMPro;
using UnityEngine;

/// <summary>
/// Диалоговая панель снизу экрана.
/// Открывается форсированно через Show(), листается клавишей E,
/// на последней строке закрывается и стреляет OnClosed.
/// 
/// Блокирует Interact (InteractionController проверяет IsOpen).
/// </summary>
public class DialoguePanel : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text   dialogueText;
    [SerializeField] private TMP_Text   promptText; // "E — продолжить" и т.п.

    public static bool IsOpen { get; private set; }

    public event Action OnClosed;

    private string[] _lines;
    private int      _index;

    private void Update()
    {
        if (!IsOpen) return;
        if (Input.GetKeyDown(KeyCode.E)) Advance();
    }

    public void Show(string[] lines)
    {
        if (lines == null || lines.Length == 0) return;

        _lines = lines;
        _index = 0;
        IsOpen = true;
        panel.SetActive(true);
        Refresh();
    }

    private void Advance()
    {
        _index++;
        if (_index >= _lines.Length)
        {
            Close();
            return;
        }
        Refresh();
    }

    private void Refresh()
    {
        dialogueText.text = _lines[_index];
        bool isLast = _index == _lines.Length - 1;
        if (promptText != null)
            promptText.text = isLast ? "[E] Закрыть" : "[E] Далее";
    }

    private void Close()
    {
        IsOpen = false;
        panel.SetActive(false);
        OnClosed?.Invoke();
    }
}
