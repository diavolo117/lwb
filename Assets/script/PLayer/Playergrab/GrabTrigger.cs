using UnityEngine;

public class GrabTrigger : MonoBehaviour
{
    private InteractionController _controller;

    public void Init(InteractionController controller)
    {
        _controller = controller;
    }

    private void OnTriggerEnter(Collider other)
    {
        
        _controller.TryRegisterCandidate(other);
        
    }
}