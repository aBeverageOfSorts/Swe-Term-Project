using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(BoxCollider2D))]
public class ItemPickup : MonoBehaviour
{
    [Header("Item")]
    [Tooltip("1 pistol, 2 hammer, 3 keycard, 4 spare.")]
    [Range(1, 4)]
    [SerializeField] int slot = 1;

    void Awake()
    {
        var sr = GetComponent<SpriteRenderer>();

        if (sr != null)
            sr.sortingOrder = 1;

        var box = GetComponent<BoxCollider2D>();

        if (box != null)
        {
            box.isTrigger = true;
            box.size = Vector2.one;
            box.offset = Vector2.zero;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        var inv = other.GetComponentInParent<PlayerInventory>();

        if (inv == null) return;

        inv.Give(slot - 1);
        Destroy(gameObject);
    }
}
