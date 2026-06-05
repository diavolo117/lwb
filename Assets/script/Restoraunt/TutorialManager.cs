using System;
using UnityEngine;

/// <summary>
/// Туториал по бургеру — 4 шага: TakeOrder, Assemble, Serve, Buy.
/// </summary>
public class TutorialManager : MonoBehaviour
{
    [Header("Участники")]
    [SerializeField] private Visitor tutorialVisitor;
    [SerializeField] private BurgerBase tutorialBurger;
    [SerializeField] private ShopScreen shopScreen;
    [SerializeField] private DialoguePanel dialogue;
    [SerializeField] private PlayerOrderSheet orderSheet; // для отображения рецепта

    [Header("Диалоги")]
    [TextArea(2, 5)][SerializeField] private string[] step1Lines = { "Привет! Подойди ко мне и нажми E чтобы взять заказ." };
    [TextArea(2, 5)][SerializeField] private string[] step2Lines = { "Отлично! Теперь собери бургер:", "Положи булку снизу, потом начинку, потом булку сверху." };
    [TextArea(2, 5)][SerializeField] private string[] step3Lines = { "Бургер готов! Принеси его мне." };
    [TextArea(2, 5)][SerializeField] private string[] step4Lines = { "Молодец! Вот твои деньги.", "Теперь купи пак компонентов на стойке справа — нажми E на ней." };
    [TextArea(2, 5)][SerializeField] private string[] endLines = { "Всё понял? Тогда удачи! Клиенты уже идут." };

    private enum Step { TakeOrder, Assemble, Serve, Buy, Done }
    private Step _step = Step.TakeOrder;

    private void Start()
    {
        // Подписка на события
        tutorialVisitor.OnOrderTaken += OnOrderTaken;
        tutorialBurger.OnSealed += OnBurgerSealed;
        tutorialVisitor.OnServed += OnServed;
        shopScreen.OnPurchased += OnPurchased;
        dialogue.OnClosed += OnDialogueClosed;

        // Показываем первый диалог
        dialogue.Show(step1Lines);

        // Если бургер уже закрыт в сцене — форсим шаг Assemble
        if (tutorialBurger.IsSealed && _step == Step.Assemble)
            OnBurgerSealed();
    }

    private void OnDialogueClosed()
    {
        if (_step == Step.Done)
            EndTutorial();
    }

    private void OnOrderTaken()
    {
        if (_step != Step.TakeOrder) return;

        _step = Step.Assemble;

        // Показываем рецепт в листке заказов
        ShowRecipeInUI(tutorialVisitor.Order);

        dialogue.Show(step2Lines);
    }

    private void OnBurgerSealed()
    {
        if (_step != Step.Assemble) return;

        _step = Step.Serve;
        dialogue.Show(step3Lines);
    }

    private void OnServed()
    {
        if (_step != Step.Serve) return;

        _step = Step.Buy;
        dialogue.Show(step4Lines);
    }

    private void OnPurchased()
    {
        if (_step != Step.Buy) return;

        _step = Step.Done;
        dialogue.Show(endLines);
    }

    private void ShowRecipeInUI(OrderData order)
    {
        if (orderSheet != null)
        {
            // Для кранча просто добавляем заказ в UI
            orderSheet.AddOrder(null, order);
        }
    }

    private void EndTutorial()
    {
        if (tutorialVisitor != null)
            Destroy(tutorialVisitor.gameObject);

        Destroy(gameObject);
    }
}