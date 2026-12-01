using System;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

//escaped or caught screen with your time, goes on the GameManagerScript object
//on escape it saves the time and shows personal best + top 8
public class EndScreenUI : MonoBehaviour
{
    [Header("Flow")]
    [Tooltip("Scene to go back to when you log out.")]
    [SerializeField] string loginScene = "Login";

    GameManagerScript gm;
    Timer timer;
    Font font;
    bool shown;

    GameObject root;
    Text title;
    Text timeText;
    Text info;
    Text board;
    RectTransform boxRect;
    RectTransform playRect;
    RectTransform logoutRect;

    void Start()
    {
        gm = FindAnyObjectByType<GameManagerScript>();
        timer = FindAnyObjectByType<Timer>();
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        Build();
        root.SetActive(false);
    }

    void Update()
    {
        if (shown || gm == null) return;
        //2 = won, 3 = caught (set by GameManagerScript)
        if (gm.gameState == 2) Show(true);
        else if (gm.gameState == 3) Show(false);
    }

    void Show(bool escaped)
    {
        shown = true;
        float t = timer != null ? timer.GetTime() : Time.timeSinceLevelLoad;
        string time = Timer.FormatTime(t);

        title.text = escaped ? "ESCAPED!" : "CAUGHT!";
        title.color = escaped ? new Color(0.1f, 0.55f, 0.15f) : new Color(0.8f, 0.1f, 0.1f);
        timeText.text = escaped ? "Your time: " + time : "You lasted " + time;
        info.text = escaped ? "Saving your time..." : "";
        board.text = "";
        board.gameObject.SetActive(escaped);
        Layout(escaped);
        root.SetActive(true);

        //only escapes go on the leaderboard
        if (escaped) SaveAndShowBoard(t);
    }

    async void SaveAndShowBoard(float seconds)
    {
        SubmitResult r = await RunSubmitter.SubmitAsync(seconds);
        if (this == null) return; //left the scene while saving

        if (!r.Saved)
        {
            info.text = "Couldnt save your time\n(not logged in or database offline)";
            board.text = "";
            return;
        }

        try
        {
            var top = await DatabaseManager.Instance.GetLeaderboardAsync();
            if (this == null) return;

            string me = GameSession.IsLoggedIn ? GameSession.Current.Value.Username : "";
            int rank = -1;
            for (int i = 0; i < top.Count; i++)
                if (top[i].Username == me && top[i].FinishTimeMs == r.TimeMs) { rank = i + 1; break; }

            if (rank == 1) info.text = "NEW HIGH SCORE!\nYou are #1 on the leaderboard";
            else if (rank > 0) info.text = (r.IsPersonalBest ? "New personal best!\n" : "") + "You placed #" + rank + " on the leaderboard";
            else info.text = r.IsPersonalBest ? "New personal best!" : "Time saved";

            //top 8, your row in bold
            var sb = new StringBuilder("<b>TOP 8</b>\n");
            for (int i = 0; i < 8; i++)
            {
                if (i < top.Count)
                {
                    string line = (i + 1) + ".  " + top[i].Username + "   " + Timer.FormatTime(top[i].FinishTimeMs / 1000f);
                    sb.AppendLine(i + 1 == rank ? "<b>" + line + "  (you)</b>" : line);
                }
                else sb.AppendLine((i + 1) + ".  ---");
            }
            board.text = sb.ToString();
        }
        catch (Exception e)
        {
            Debug.LogError("[EndScreen] " + e);
            if (this != null) board.text = "Leaderboard unavailable";
        }
    }

    //escaped needs a taller box for the leaderboard
    void Layout(bool escaped)
    {
        float h = escaped ? 820f : 460f;
        boxRect.sizeDelta = new Vector2(640f, h);
        float top = h / 2f;
        title.rectTransform.anchoredPosition = new Vector2(0f, top - 80f);
        timeText.rectTransform.anchoredPosition = new Vector2(0f, top - 170f);
        info.rectTransform.anchoredPosition = new Vector2(0f, top - 260f);
        board.rectTransform.anchoredPosition = new Vector2(0f, top - 490f);
        playRect.anchoredPosition = new Vector2(-140f, -top + 70f);
        logoutRect.anchoredPosition = new Vector2(140f, -top + 70f);
    }

    //sets the line under the time
    public void SetInfo(string text)
    {
        if (info != null) info.text = text;
    }

    void PlayAgain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void LogOut()
    {
        GameSession.SignOut();
        Time.timeScale = 1f;
        SceneManager.LoadScene(loginScene);
    }

    void Build()
    {
        root = new GameObject("[EndScreen]");
        var canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;
        var scaler = root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        root.AddComponent<GraphicRaycaster>();

        //dark see through layer over the game
        var dim = NewImage("Dim", root.transform, new Color(0f, 0f, 0f, 0.6f));
        Stretch(dim.rectTransform);
        dim.raycastTarget = true;

        //white box in the middle
        var box = NewImage("Box", root.transform, Color.white);
        box.rectTransform.sizeDelta = new Vector2(640f, 460f);
        boxRect = box.rectTransform;
        var outline = box.gameObject.AddComponent<Outline>();
        outline.effectColor = Color.black;
        outline.effectDistance = new Vector2(3f, -3f);

        title = NewText("Title", box.transform, "", 72, FontStyle.Bold);
        Place(title.rectTransform, new Vector2(0f, 150f), new Vector2(600f, 100f));

        timeText = NewText("Time", box.transform, "", 40, FontStyle.Normal);
        Place(timeText.rectTransform, new Vector2(0f, 60f), new Vector2(600f, 60f));

        info = NewText("Info", box.transform, "", 28, FontStyle.Normal);
        Place(info.rectTransform, new Vector2(0f, -30f), new Vector2(600f, 110f));

        board = NewText("Leaderboard", box.transform, "", 28, FontStyle.Normal);
        Place(board.rectTransform, new Vector2(0f, -60f), new Vector2(600f, 330f));
        board.alignment = TextAnchor.UpperCenter;
        board.lineSpacing = 1.05f;

        playRect = NewButton("PlayAgain", box.transform, "Play again", new Vector2(-140f, -170f), PlayAgain);
        logoutRect = NewButton("LogOut", box.transform, "Log out", new Vector2(140f, -170f), LogOut);
    }

    RectTransform NewButton(string name, Transform parent, string label, Vector2 pos, UnityEngine.Events.UnityAction onClick)
    {
        var img = NewImage(name, parent, Color.white);
        img.raycastTarget = true;
        Place(img.rectTransform, pos, new Vector2(240f, 70f));
        var outline = img.gameObject.AddComponent<Outline>();
        outline.effectColor = Color.black;
        outline.effectDistance = new Vector2(2f, -2f);

        var btn = img.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;
        var colors = btn.colors;
        colors.highlightedColor = new Color(1f, 0.85f, 0.25f);
        colors.pressedColor = new Color(0.9f, 0.7f, 0.1f);
        btn.colors = colors;
        btn.onClick.AddListener(onClick);

        var text = NewText("Label", img.transform, label, 30, FontStyle.Normal);
        Stretch(text.rectTransform);
        return img.rectTransform;
    }

    Image NewImage(string name, Transform parent, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var img = go.GetComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        return img;
    }

    Text NewText(string name, Transform parent, string text, int size, FontStyle style)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        var t = go.GetComponent<Text>();
        t.font = font;
        t.text = text;
        t.fontSize = size;
        t.fontStyle = style;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = Color.black;
        t.raycastTarget = false;
        return t;
    }

    static void Place(RectTransform rt, Vector2 pos, Vector2 size)
    {
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }
}
