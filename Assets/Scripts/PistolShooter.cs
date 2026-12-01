using UnityEngine;

//goes on the player, space shoots when the pistol is equipped
//shoots the way youre facing (up down left right like the walk animation)
public class PistolShooter : MonoBehaviour, IUsableItem
{
    [Header("Pistol")]
    [Tooltip("Seconds between shots.")]
    [SerializeField] float cooldown = 0.4f;
    [Tooltip("Bullet speed in units per second.")]
    [SerializeField] float bulletSpeed = 14f;
    [Tooltip("How far in front of the player the bullet spawns.")]
    [SerializeField] float muzzleOffset = 0.4f;

    Rigidbody2D rb;
    Vector2 facing = Vector2.down; //walk animation starts facing down too
    float nextShot;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        var inv = GetComponent<PlayerInventory>();
        if (inv != null) inv.Register(0, this);
        else Debug.LogWarning("[Pistol] put PlayerInventory on the player too");
    }

    void Update()
    {
        //remember the last way we walked
        Vector2 v = rb != null ? rb.linearVelocity : Vector2.zero;
        if (v.sqrMagnitude > 0.01f)
        {
            if (Mathf.Abs(v.x) >= Mathf.Abs(v.y)) facing = v.x < 0f ? Vector2.left : Vector2.right;
            else facing = v.y < 0f ? Vector2.down : Vector2.up;
        }
    }

    public void Use()
    {
        if (Time.time < nextShot) return;
        nextShot = Time.time + cooldown;

        Vector2 start = (Vector2)transform.position + facing * muzzleOffset;
        Bullet.Spawn(start, facing, bulletSpeed, transform);
    }
}
