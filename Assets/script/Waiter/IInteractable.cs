// Интерфейс для всего с чем можно взаимодействовать кнопкой E.
// Visitor реализует его чтобы игрок мог взять заказ.
// В будущем сюда же можно добавить ящики, кассу, и т.д.
using System.Diagnostics;

public interface IInteractable
{
    /// <summary>
    /// Вызывается InteractionController когда игрок нажимает E рядом с объектом.
    /// sheet — лист заказов конкретного игрока, который взаимодействует.
    /// </summary>
    
    void Interact(PlayerOrderSheet sheet);
}
