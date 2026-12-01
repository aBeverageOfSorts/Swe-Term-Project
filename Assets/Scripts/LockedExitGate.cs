using UnityEngine;

// Attach ONLY to a new empty LockedExitGate object with a solid BoxCollider2D.
// It blocks the main door until the existing EscapeKeyPickup says the key was found.
[RequireComponent(typeof(BoxCollider2D))]
public class LockedExitGate : MonoBehaviour
{
    [SerializeField] private EscapeKeyPickup prisonKey;
    [SerializeField] private BoxCollider2D blockingCollider;

    private void Awake()
    {
        if (blockingCollider == null)
            blockingCollider = GetComponent<BoxCollider2D>();

        // IMPORTANT: A solid collider, not a trigger, actually stops the player.
        if (blockingCollider != null)
            blockingCollider.isTrigger = false;
    }

    private void Update()
    {
        if (prisonKey != null && prisonKey.HasKey && blockingCollider != null && blockingCollider.enabled)
        {
            blockingCollider.enabled = false;
            Debug.Log("Prison exit gate unlocked. You can now pass through.");
        }
    }
}
