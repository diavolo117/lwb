using UnityEngine;

public class Grill : MonoBehaviour
{
    public float cookSpeed = 15f;

    private void OnTriggerStay(Collider other)
    {
        var food = other.GetComponent<FoodComponentState>();
        if (food == null) food = other.GetComponentInParent<FoodComponentState>();
        if (food != null)
            food.AddCookProgress(cookSpeed * Time.deltaTime);

    }
}
