using UnityEngine;

public class InteractionController : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] private Transform holdPoint;
    [SerializeField] private GameObject handRoot;
    [SerializeField] private LayerMask grabbableLayer;

    [Header("Interact")]
    [SerializeField] private Collider interactZone;
    [SerializeField] private LayerMask interactableLayer;

    private Grabbable _current;
    private Rigidbody _currentRb;

    private int _playerId;
    private PlayerOrderSheet _orderSheet;

    // original rb state
    private bool _origUseGravity;
    private RigidbodyConstraints _origConstraints;
    private RigidbodyInterpolation _origInterpolation;
    private CollisionDetectionMode _origCollisionMode;

    private void Awake()
    {
        _playerId = GetInstanceID();

        _orderSheet = GetComponentInChildren<PlayerOrderSheet>(true);
        handRoot.GetComponentInChildren<GrabTrigger>(true).Init(this);


        handRoot.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && !ShopScreen.IsActive)
            ActivateHand();

        if (Input.GetMouseButtonUp(0))
            DeactivateHand();

        // E не работает пока открыт диалог или активен экран магазина
        if (Input.GetKeyDown(KeyCode.E) && !DialoguePanel.IsOpen && !ShopScreen.IsActive)
            TryInteract();
    }

    // ─────────────────────────────────────────────────────────────
    // Grab
    // ─────────────────────────────────────────────────────────────

    private void ActivateHand()
    {
        handRoot.SetActive(true);
    }

    private void DeactivateHand()
    {
        handRoot.SetActive(false);

        if (_current != null)
            Release();
    }

    public void TryRegisterCandidate(Collider col)
    {
        if (_current != null)
            return;

        if (((1 << col.gameObject.layer) & grabbableLayer) == 0)
            return;

        var grab = col.GetComponentInParent<Grabbable>();

        if (grab == null)
            return;

        if (!grab.TryGrab(_playerId))
            return;

        Rigidbody rb = grab.Rb;

        if (rb == null)
            return;

        _current = grab;
        _currentRb = rb;

        SetupHeldPhysics(rb);

        // сохраняем rotation объекта
        Quaternion worldRot = grab.transform.rotation;

        // attach к руке
        grab.transform.SetParent(holdPoint);

        // ставим в руку
        grab.transform.position = holdPoint.position;

        // возвращаем rotation объекта
        grab.transform.rotation = worldRot;

        _current.OnForceReleased += HandleExternalRelease;
    }

    private void SetupHeldPhysics(Rigidbody rb)
    {
        _origUseGravity = rb.useGravity;
        _origConstraints = rb.constraints;
        _origInterpolation = rb.interpolation;
        _origCollisionMode = rb.collisionDetectionMode;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.isKinematic = true;
        rb.useGravity = false;
    }

    private void RestorePhysics(Rigidbody rb)
    {
        if (rb == null)
            return;

        rb.isKinematic = false;

        rb.useGravity = _origUseGravity;
        rb.constraints = _origConstraints;
        rb.interpolation = _origInterpolation;
        rb.collisionDetectionMode = _origCollisionMode;
    }

    private void Release()
    {
        if (_current == null)
            return;

        // detach от руки
        _current.transform.SetParent(null);

        RestorePhysics(_currentRb);

        _current.OnForceReleased -= HandleExternalRelease;

        _current.Release(_playerId);

        _current = null;
        _currentRb = null;
    }

    private void HandleExternalRelease()
    {
        if (_current == null)
            return;

        // detach от руки
        _current.transform.SetParent(null);

        RestorePhysics(_currentRb);

        _current.OnForceReleased -= HandleExternalRelease;

        _current = null;
        _currentRb = null;
    }

    // ─────────────────────────────────────────────────────────────
    // Interact
    // ─────────────────────────────────────────────────────────────

    private void TryInteract()
    {
        if (interactZone == null)
        {
            Debug.LogWarning("[InteractionController] interactZone не назначен");
            return;
        }

        Bounds zone = interactZone.bounds;

        var hits = Physics.OverlapBox(
            zone.center,
            zone.extents,
            interactZone.transform.rotation,
            interactableLayer);

        IInteractable closest = null;

        float bestDist = float.MaxValue;

        foreach (var col in hits)
        {
            var ia = col.GetComponent<IInteractable>();

            if (ia == null)
                ia = col.GetComponentInParent<IInteractable>();

            if (ia == null)
                continue;

            float dist = Vector3.Distance(
                transform.position,
                col.transform.position);

            if (dist < bestDist)
            {
                bestDist = dist;
                closest = ia;
            }
        }

        closest?.Interact(_orderSheet);
    }

    // ─────────────────────────────────────────────────────────────
    // Gizmos
    // ─────────────────────────────────────────────────────────────

    private void OnDrawGizmosSelected()
    {
        if (interactZone != null)
        {
            Gizmos.color = Color.yellow;

            Gizmos.matrix = Matrix4x4.TRS(
                interactZone.bounds.center,
                interactZone.transform.rotation,
                Vector3.one);

            Gizmos.DrawWireCube(
                Vector3.zero,
                interactZone.bounds.size);

            Gizmos.matrix = Matrix4x4.identity;
        }

        if (holdPoint != null)
        {
            Gizmos.color = Color.green;

            Gizmos.DrawSphere(
                holdPoint.position,
                0.08f);
        }
    }
}