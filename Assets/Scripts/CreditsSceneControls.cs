using UnityEngine;
using UnityEngine.SceneManagement;

// Used by the generated Credits scene. Press R to restart the gameplay.
public class CreditsSceneControls : MonoBehaviour
{
    private void Start() { Time.timeScale = 1f; }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            if (Application.CanStreamedLevelBeLoaded("PrisonLevel"))
                SceneManager.LoadScene("PrisonLevel");
            else
                Debug.LogWarning("PrisonLevel must be in File > Build Profiles > Scene List to restart.");
        }
    }
}
