using UnityEngine;

// Attach to the EXISTING Goal object. Disable its original WinScript component.
// The goal collider must have Is Trigger checked.
public class KeyEscapeGoal : MonoBehaviour
{
    [SerializeField] private EscapeKeyPickup prisonKey;
    [SerializeField] private GameManagerScript gameManager;
    private bool playerNearby;

    private void Awake()
    {
        if (gameManager == null)
            gameManager = FindFirstObjectByType<GameManagerScript>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerMovement>() != null)
            playerNearby = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerMovement>() != null)
            playerNearby = false;
    }

    private void Update()
    {
        if (!playerNearby || !Input.GetKeyDown(KeyCode.E))
            return;

        if (prisonKey == null)
        {
            Debug.LogWarning("Assign PrisonKey to KeyEscapeGoal in the Inspector.");
            return;
        }

        if (!prisonKey.HasKey)
        {
            Debug.Log("The main exit is locked. Find the prison key!");
            return;
        }

        if (gameManager != null && gameManager.active && !gameManager.paused)
        {
            gameManager.win = true; // Existing GameManagerScript handles victory.
            Debug.Log("Main exit unlocked! You escaped!");
        }
    }

    private void OnGUI()
    {
        if (gameManager == null || !gameManager.active)
            return;

        string keyStatus = prisonKey != null && prisonKey.HasKey ? "KEY FOUND" : "KEY MISSING";
        GUI.Box(new Rect(Screen.width - 160, 10, 150, 32), keyStatus);

        if (playerNearby)
        {
            string hint = prisonKey != null && prisonKey.HasKey
                ? "Press E to escape"
                : "LOCKED - Find the key!";
            GUI.Box(new Rect((Screen.width - 300) / 2f, Screen.height - 54, 300, 40), hint);
        }
    }
}
