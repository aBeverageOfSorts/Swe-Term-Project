using UnityEngine;

//item on the map, walk into it to pick it up
//no art yet so its just a colored rectangle
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(BoxCollider2D))]
public class ItemPickup : MonoBehaviour
{
    [Header("Item")]
    [Tooltip("Which slot it goes in. 1 pistol, 2 hammer, 3 keycard, 4 spare.")]
    [Range(1, 4)] [SerializeField] int slot = 1;
    [Tooltip("Size of the rectangle in world units.")]
    [SerializeField] Vector2 size = new Vector2(0.6f, 0.3f);

    static Sprite square;

    void Awake()
    {
        //1x1 white square we can color and stretch
        if (square == null)
        {
            var tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            square = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
        }

        var sr = GetComponent<SpriteRenderer>();
        sr.sprite = square;
        sr.color = PlayerInventory.SlotColors[slot - 1];
        sr.sortingOrder = 1;

        transform.localScale = new Vector3(size.x, size.y, 1f);

        var box = GetComponent<BoxCollider2D>();
        box.isTrigger = true;
        box.size = Vector2.one;
        box.offset = Vector2.zero;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        var inv = other.GetComponentInParent<PlayerInventory>();
        if (inv == null) return;
        inv.Give(slot - 1);
        Destroy(gameObject);
    }

    //shows it in scene view before you hit play
    void OnDrawGizmos()
    {
        Gizmos.color = PlayerInventory.SlotColors[Mathf.Clamp(slot, 1, 4) - 1];
        Gizmos.DrawCube(transform.position, new Vector3(size.x, size.y, 0.01f));
    }
}
