using System;
using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    public event Action<Vector2> OnMove;
    public event Action<Vector2> OnLook;
    public event Action OnJump;

    private void Update()
    {
        OnMove?.Invoke(new Vector2(
            Input.GetAxis("Horizontal"),
            Input.GetAxis("Vertical")
        ));

        OnLook?.Invoke(new Vector2(
            Input.GetAxis("Mouse X"),
            Input.GetAxis("Mouse Y")
        ));

        if (Input.GetKeyDown(KeyCode.Space))
            OnJump?.Invoke();
    }
}