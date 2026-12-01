using UnityEngine;
using UnityEngine.UI;

//hotbar at the bottom middle of the screen, built in code so theres nothing to set up
//white boxes like the timer, number in the corner, rectangle once you own it, yellow = equipped
public class HotbarUI : MonoBehaviour
{
    const float BoxSize = 100f;
    const float Gap = 12f;
    const float BottomMargin = 20f;

    static readonly Color BoxColor = Color.white;
    static readonly Color EquippedColor = new Color(1f, 0.85f, 0.25f);

    PlayerInventory inv;
    Font font;
    readonly Image[] boxes = new Image[PlayerInventory.SlotCount];
    readonly Image[] icons = new Image[PlayerInventory.SlotCount];
    readonly Text[] labels = new Text[PlayerInventory.SlotCount];

    public void Bind(PlayerInventory inventory)
    {
        inv = inventory;
        Build();
        inv.Changed += Refresh;
        Refresh();
    }

    void OnDestroy()
    {
        if (inv != null) inv.Changed -= Refresh;
    }

    void Build()
    {
        var canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 5;
        var scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        int n = PlayerInventory.SlotCount;
        float total = n * BoxSize + (n - 1) * Gap;

        for (int i = 0; i < n; i++)
        {
            //the white box
            var box = NewImage("Slot" + (i + 1), transform, BoxColor);
            var rt = box.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.sizeDelta = new Vector2(BoxSize, BoxSize);
            rt.anchoredPosition = new Vector2(-total / 2f + BoxSize / 2f + i * (BoxSize + Gap), BottomMargin);
            var outline = box.gameObject.AddComponent<Outline>();
            outline.effectColor = Color.black;
            outline.effectDistance = new Vector2(2f, -2f);
            boxes[i] = box;

            //key number in the top left
            var num = NewText("Key", box.transform, (i + 1).ToString(), 22, TextAnchor.UpperLeft);
            Stretch(num.rectTransform, 8f, 4f);

            //item rectangle in the middle
            var icon = NewImage("Icon", box.transform, PlayerInventory.SlotColors[i]);
            icon.rectTransform.sizeDelta = new Vector2(60f, 30f);
            icon.rectTransform.anchoredPosition = new Vector2(0f, 6f);
            icons[i] = icon;

            //item name along the bottom
            var label = NewText("Name", box.transform, "", 16, TextAnchor.LowerCenter);
            Stretch(label.rectTransform, 4f, 6f);
            labels[i] = label;
        }
    }

    void Refresh()
    {
        for (int i = 0; i < PlayerInventory.SlotCount; i++)
        {
            bool owned = inv.Has(i);
            icons[i].enabled = owned;
            labels[i].text = owned ? PlayerInventory.SlotNames[i] : "";
            boxes[i].color = i == inv.Equipped ? EquippedColor : BoxColor;
        }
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

    Text NewText(string name, Transform parent, string text, int size, TextAnchor align)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        var t = go.GetComponent<Text>();
        t.font = font;
        t.text = text;
        t.fontSize = size;
        t.alignment = align;
        t.color = Color.black;
        t.raycastTarget = false;
        return t;
    }

    //fill the parent with a little padding
    static void Stretch(RectTransform rt, float padX, float padY)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(padX, padY);
        rt.offsetMax = new Vector2(-padX, -padY);
    }
}
