using UnityEngine;

/// <summary>
/// Swaps pre-made directional walk sprites without controlling movement or physics.
/// Requires 16 Sprite assets in Assets/Resources/Walking named:
/// Inmate_Down_Walk_00.png ... Inmate_Up_Walk_03.png
/// or Officer_Down_Walk_00.png ... Officer_Up_Walk_03.png
/// </summary>
[DisallowMultipleComponent]
public class LastChanceWalkAnimator : MonoBehaviour
{
    [Header("Sprite file prefix (Inmate or Officer)")]
    [SerializeField] private string character = "Inmate";

    [Header("Walk cycle")]
    [SerializeField, Range(1f, 16f)] private float framesPerSecond = 7f;
    [SerializeField, Min(0.001f)] private float minimumMovementSpeed = 0.05f;

    private SpriteRenderer spriteRenderer;
    private Rigidbody2D body;
    private readonly Sprite[][] frames = new Sprite[4][];
    // The direction order is Down=0, Left=1, Right=2, Up=3.
    private readonly string[] directions = { "Down", "Left", "Right", "Up" };
    private Vector3 previousPosition;
    private int facing = 0;
    private int frameIndex = 0;
    private float animationClock = 0f;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            Debug.LogError("LastChanceWalkAnimator requires a SpriteRenderer on the same GameObject.", this);
            enabled = false;
            return;
        }

        body = GetComponent<Rigidbody2D>();
        character = character.Trim();
        bool allLoaded = true;

        for (int direction = 0; direction < 4; direction++)
        {
            frames[direction] = new Sprite[4];
            for (int index = 0; index < 4; index++)
            {
                string path = $"Walking/{character}_{directions[direction]}_Walk_{index:00}";
                frames[direction][index] = Resources.Load<Sprite>(path);
                if (frames[direction][index] == null)
                {
                    Debug.LogError($"Walking sprite missing: Assets/Resources/{path}.png. " +
                                   "Verify Sprite (2D and UI) import and file names.", this);
                    allLoaded = false;
                }
            }
        }

        if (!allLoaded)
        {
            enabled = false;
            return;
        }

        previousPosition = transform.position;
        spriteRenderer.sprite = frames[facing][0];
    }

    private void LateUpdate()
    {
        // Detect the movement already performed by another movement or AI script.
        // This script never changes Transform, Rigidbody2D, collisions or movement speed.
        Vector3 position = transform.position;
        float elapsed = Mathf.Max(Time.deltaTime, 0.0001f);
        Vector2 movement = new Vector2(position.x - previousPosition.x,
                                       position.y - previousPosition.y) / elapsed;
        previousPosition = position;

        // Rigidbody-driven movement may report velocity before transform displacement.
        if (body != null && body.linearVelocity.sqrMagnitude > minimumMovementSpeed * minimumMovementSpeed)
            movement = body.linearVelocity;

        bool moving = movement.sqrMagnitude > minimumMovementSpeed * minimumMovementSpeed;
        if (moving)
        {
            int newFacing;
            if (Mathf.Abs(movement.x) >= Mathf.Abs(movement.y))
                newFacing = movement.x < 0f ? 1 : 2;
            else
                newFacing = movement.y < 0f ? 0 : 3;

            if (newFacing != facing)
            {
                facing = newFacing;
                animationClock = 0f;
                frameIndex = 0;
            }

            animationClock += Time.deltaTime;
            frameIndex = Mathf.FloorToInt(animationClock * framesPerSecond) % 4;
        }
        else
        {
            // Hold the character's current facing direction while standing still.
            animationClock = 0f;
            frameIndex = 0;
        }

        spriteRenderer.sprite = frames[facing][frameIndex];
    }
}
