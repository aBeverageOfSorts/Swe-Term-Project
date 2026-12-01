using UnityEngine;

// Attach this to the key object, which has a trigger Collider2D.
public class EscapeKeyPickup : MonoBehaviour
{
    public bool HasKey { get; private set; }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // We check the existing PlayerMovement component rather than requiring a new tag.
        if (HasKey || other.GetComponentInParent<PlayerMovement>() == null)
            return;

        HasKey = true;
        Debug.Log("Prison key collected! Head to the main exit.");
        gameObject.SetActive(false); // Hide the key; this component still remembers HasKey.
    }
}
