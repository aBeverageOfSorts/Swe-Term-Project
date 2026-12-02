#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

// In the Unity menu: Tools > Last Chance > Create Credits Scene.
// Preserves the existing scene list and prompts before overwriting a Credits scene.
public static class CreateLastChanceCredits
{
    [MenuItem("Tools/Last Chance/Create Credits Scene")]
    private static void Create()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        const string path = "Assets/Scenes/Credits.unity";
        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
        {
            EditorUtility.DisplayDialog("Missing Scenes folder", "Please create Assets/Scenes before running this tool.", "OK");
            return;
        }

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) != null &&
            !EditorUtility.DisplayDialog("Overwrite Credits?", "Credits.unity already exists. Replace it?", "Replace", "Cancel"))
            return;

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject camObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        camObject.tag = "MainCamera";
        camObject.transform.position = new Vector3(0f, 0f, -10f);
        Camera cam = camObject.GetComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.045f, 0.058f, 0.08f, 1f);
        cam.orthographic = true;

        GameObject canvasObject = new GameObject("CreditsCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        ImageBox(canvasObject.transform, "Dark Background", new Color(0.045f, 0.058f, 0.08f), 0f, 0f, 1920f, 1080f);
        ImageBox(canvasObject.transform, "Orange Divider", new Color(0.97f, 0.52f, 0.11f), 0f, 166f, 700f, 8f);

        AddText(canvasObject.transform, "Title", "LAST CHANCE", 335f, 108f, 100f, new Color(1f, 1f, 1f), FontStyles.Bold);
        AddText(canvasObject.transform, "Victory", "YOU ESCAPED!", 245f, 72f, 52f, new Color(0.98f, 0.64f, 0.25f), FontStyles.Bold);
        AddText(canvasObject.transform, "Studio", "CONTRABAND STUDIOS", 100f, 56f, 39f, Color.white, FontStyles.Bold);

        string credits =
            "Samy Katibi   |   Officer AI\n" +
            "Brian Senalle   |   Player Movement & Combat\n" +
            "Riya George Mathew   |   Items, Inventory & Level Layout\n" +
            "Matthew Barrett   |   Scrum Master, UI/UX & Visual Art";
        AddText(canvasObject.transform, "Team Credits", credits, -90f, 315f, 34f, new Color(0.83f, 0.88f, 0.95f), FontStyles.Normal);
        AddText(canvasObject.transform, "Thank You", "THANK YOU FOR PLAYING", -305f, 62f, 39f, new Color(0.98f, 0.64f, 0.25f), FontStyles.Bold);
        AddText(canvasObject.transform, "Restart Hint", "Press R to play again     •     CEN3031  |  Fall 2026", -394f, 58f, 27f, new Color(0.67f, 0.73f, 0.8f), FontStyles.Normal);

        GameObject controls = new GameObject("CreditsController", typeof(CreditsSceneControls));
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, path);

        // Append without replacing scenes already used by the team.
        var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        EnsureScene(scenes, path);
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/Scenes/PrisonLevel.unity") != null)
            EnsureScene(scenes, "Assets/Scenes/PrisonLevel.unity");
        EditorBuildSettings.scenes = scenes.ToArray();
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Credits created", "Credits.unity has been saved and added to the global Scene List. Reopen PrisonLevel and attach CreditsAfterWin to a NEW empty CreditsTransition object.", "OK");
    }

    private static void EnsureScene(List<EditorBuildSettingsScene> scenes, string path)
    {
        foreach (EditorBuildSettingsScene scene in scenes)
        {
            if (scene.path == path)
            {
                scene.enabled = true;
                return;
            }
        }
        scenes.Add(new EditorBuildSettingsScene(path, true));
    }

    private static void ImageBox(Transform parent, string name, Color color, float x, float y, float width, float height)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(x, y);
        rect.sizeDelta = new Vector2(width, height);
        Image image = go.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
    }

    private static void AddText(Transform parent, string name, string message, float y, float height, float size, Color color, FontStyles style)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0f, y);
        rect.sizeDelta = new Vector2(1600f, height);
        TextMeshProUGUI text = go.GetComponent<TextMeshProUGUI>();
        text.text = message;
        if (TMP_Settings.defaultFontAsset != null) text.font = TMP_Settings.defaultFontAsset;
        text.fontSize = size;
        text.fontStyle = style;
        text.alignment = TextAlignmentOptions.Center;
        text.color = color;
        text.enableWordWrapping = true;
        text.raycastTarget = false;
    }
}
#endif
