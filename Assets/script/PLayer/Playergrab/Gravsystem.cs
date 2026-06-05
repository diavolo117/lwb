using System;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Grabbable : MonoBehaviour
{
    public event Action<int> OnGrab;
    public event Action<int> OnRelease;
    public event Action OnForceReleased;

    public Rigidbody Rb { get; private set; }

    private int? _ownerId;

    private void Awake()
    {
        Rb = GetComponent<Rigidbody>();
        if (Rb == null) Rb = GetComponentInParent<Rigidbody>();
    }

    public bool TryGrab(int playerId)
    {
        if (_ownerId != null) return false;
        _ownerId = playerId;
        // Физику при захвате настраивает InteractionController через SetupHeldPhysics —
        // Grabbable не трогает rb напрямую чтобы не конфликтовать с joint-системой
        OnGrab?.Invoke(playerId);
        return true;
    }

    public void Release(int playerId)
    {
        if (_ownerId != playerId) return;
        _ownerId = null;
        OnRelease?.Invoke(playerId);
    }

    public void ForceRelease()
    {
        gameObject.layer = LayerMask.NameToLayer("Default");

        if (_ownerId != null)
        {
            int owner = _ownerId.Value;
            _ownerId = null;
            OnRelease?.Invoke(owner);
        }

        // InteractionController слушает это событие и сам чистит Joint + RestorePhysics.
        // Grabbable не трогает rb — иначе будет конфликт с RestorePhysics в контроллере.
        OnForceReleased?.Invoke();
    }

    public void DisableGrabbing()
    {
        ForceRelease();
        enabled = false;
    }
}