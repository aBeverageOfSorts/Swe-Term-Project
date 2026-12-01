using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// FINAL PRESENTATION ADD-ON
// Attach to the existing GameManagerScript GameObject in PrisonLevel.
// Assign the PrisonKey scene object and PrisonKey sprite in the Inspector.
// Does not replace PlayerInventory, HotbarUI, EndScreenUI, or the existing escape goal.
public class LastChanceKeyAndCreditsUI : MonoBehaviour
{
    [Header("Existing prison key object")]
    [SerializeField] private EscapeKeyPickup prisonKey;

    [Header("Key art (Assets/Art/Characters/PrisonKey)")]
    [SerializeField] private Sprite keyIcon;

    private PlayerInventory inventory;
    private GameManagerScript gameManager;
    private bool keyAdded;
    private bool iconAdded;
    private bool creditsButtonAdded;

    private void Awake()
    {
        // Third slot is reserved for a keycard in the original MVP.
        // This game's prison exit key uses that same slot.
        PlayerInventory.SlotNames[2] = "Key";
        PlayerInventory.SlotColors[2] = new Color(0.94f, 0.68f, 0.16f);
        gameManager = GetComponent<GameManagerScript>();
        if (gameManager == null)
            gameManager = FindFirstObjectByType<GameManagerScript>();
    }

    private void Update()
    {
        if (inventory == null)
            inventory = FindFirstObjectByType<PlayerInventory>();

        // EscapeKeyPickup keeps HasKey true even after the key object is hidden.
        if (!keyAdded && prisonKey != null && prisonKey.HasKey && inventory != null)
        {
            int oldEquipped = inventory.Equipped;
            inventory.Give(2); // Zero-based slot 2 = visible hotbar slot 3.
            if (oldEquipped >= 0)
                inventory.Equip(oldEquipped); // Keep pistol/hammer equipped.
            keyAdded = true;
        }

        if (keyAdded && !iconAdded)
            TrySetHotbarKeyIcon();

        // EndScreenUI creates its buttons at runtime and activates them on victory.
        // Wait until that existing screen is visible, then add the third button.
        if (!creditsButtonAdded && gameManager != null && gameManager.gameState == 2)
            TryAddCreditsButton();
    }

    private void TrySetHotbarKeyIcon()
    {
        if (keyIcon == null)
        {
            // Label and gold rectangle still work when no sprite is assigned.
            iconAdded = true;
            return;
        }

        HotbarUI hotbar = FindFirstObjectByType<HotbarUI>();
        if (hotbar == null) return;
        Transform iconTransform = hotbar.transform.Find("Slot3/Icon");
        if (iconTransform == null) return;

        Image image = iconTransform.GetComponent<Image>();
        if (image == null) return;
        image.sprite = keyIcon;
        image.color = Color.white;
        image.preserveAspect = true;
        image.rectTransform.sizeDelta = new Vector2(58f, 58f);
        image.enabled = true;
        iconAdded = true;
    }

    private void TryAddCreditsButton()
    {
        GameObject endScreen = GameObject.Find("[EndScreen]");
        if (endScreen == null) return; // Not yet shown this frame.

        Transform box = endScreen.transform.Find("Box");
        if (box == null) return;
        Transform playTransform = box.Find("PlayAgain");
        Transform logoutTransform = box.Find("LogOut");
        if (playTransform == null || logoutTransform == null) return;

        Button existingPlayButton = playTransform.GetComponent<Button>();
        if (existingPlayButton == null) return;

        // Clone the teammate's styled button, but remove its Play Again action.
        Button creditsButton = Instantiate(existingPlayButton, box, false);
        creditsButton.gameObject.name = "ViewCredits";
        creditsButton.onClick.RemoveAllListeners();
        creditsButton.onClick.AddListener(OpenCredits);

        Transform textTransform = creditsButton.transform.Find("Label");
        if (textTransform != null)
        {
            Text label = textTransform.GetComponent<Text>();
            if (label != null) label.text = "Credits";
        }

        // Three 180 px buttons fit within the existing 640 px end-screen panel.
        RectTransform play = playTransform.GetComponent<RectTransform>();
        RectTransform logout = logoutTransform.GetComponent<RectTransform>();
        RectTransform credits = creditsButton.GetComponent<RectTransform>();
        float y = play.anchoredPosition.y;
        Vector2 size = new Vector2(180f, 70f);
        play.sizeDelta = size;
        logout.sizeDelta = size;
        credits.sizeDelta = size;
        play.anchoredPosition = new Vector2(-200f, y);
        credits.anchoredPosition = new Vector2(0f, y);
        logout.anchoredPosition = new Vector2(200f, y);

        creditsButtonAdded = true;
    }

    private void OpenCredits()
    {
        if (!Application.CanStreamedLevelBeLoaded("Credits"))
        {
            Debug.LogWarning("Create Credits.unity and add it under File > Build Profiles > Scene List before using this button.");
            return;
        }

        Time.timeScale = 1f; // Restore game time after GameManager's win pause.
        SceneManager.LoadScene("Credits");
    }
}
