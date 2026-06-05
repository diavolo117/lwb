using UnityEngine;

public class PlayerView : MonoBehaviour
{
    [SerializeField] private Transform cameraPivot;
    [SerializeField] private float sensitivity = 2f;

    private float _pitch;

    public void SetLookInput(Vector2 input)
    {
        float mouseX = input.x * sensitivity;
        float mouseY = input.y * sensitivity;

        _pitch -= mouseY;
        _pitch = Mathf.Clamp(_pitch, -80f, 80f);

        cameraPivot.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }
}