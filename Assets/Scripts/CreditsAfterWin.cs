using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Put this on a NEW empty object named CreditsTransition in PrisonLevel.
// It watches the EXISTING GameManagerScript.win; KeyEscapeGoal stays unchanged.
public class CreditsAfterWin : MonoBehaviour
{
    [SerializeField] private GameManagerScript gameManager;
    [SerializeField] private string creditsSceneName = "Credits";
    [SerializeField, Min(0f)] private float delaySeconds = 1.5f;
    private bool loading;

    private void Awake()
    {
        if (gameManager == null)
            gameManager = FindFirstObjectByType<GameManagerScript>();
    }

    private void Update()
    {
        if (loading || gameManager == null || !gameManager.win)
            return;

        loading = true;
        StartCoroutine(LoadCredits());
    }

    private IEnumerator LoadCredits()
    {
        // GameManagerScript sets Time.timeScale = 0 after a win.
        // Realtime waiting still finishes while the game is paused.
        yield return new WaitForSecondsRealtime(delaySeconds);

        if (!Application.CanStreamedLevelBeLoaded(creditsSceneName))
        {
            Debug.LogError("Credits scene missing from File > Build Profiles > Scene List. Add Credits there.");
            loading = false;
            yield break;
        }

        Time.timeScale = 1f; // Reset before entering credits / starting another game.
        SceneManager.LoadScene(creditsSceneName);
    }
}
