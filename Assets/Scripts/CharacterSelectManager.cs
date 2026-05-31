using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class CharacterSelectManager : MonoBehaviour
{
    private int selectedSkybox = 0;
    private Button[] skyboxButtons = new Button[10];

    private Color colorSelected = new Color(1f, 0.85f, 0f);
    private Color colorNormal   = new Color(0.15f, 0.15f, 0.2f);

    private string[] skyboxNames = {
        "Skybox1","Skybox2","Skybox3","Skybox4","Skybox5",
        "Skybox6","Skybox7","Skybox8","Skybox9","Skybox10"
    };

    void Start()
    {
        BuildUI();
    }

    void BuildUI()
    {
        if (Object.FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<UnityEngine.EventSystems.EventSystem>();
            es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        }

        GameObject canvasObj = new GameObject("SelectCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();

        // Background
        GameObject bg = new GameObject("BG");
        bg.transform.SetParent(canvasObj.transform, false);
        Image bgImg = bg.AddComponent<Image>();
        bgImg.color = new Color(0.05f, 0.05f, 0.1f, 1f);
        RectTransform bgRect = bg.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;

        // Titlu
        CreateLabel(canvasObj.transform, "ALEGE CERUL",
            new Vector2(0f, 1f), new Vector2(1f, 1f),
            new Vector2(0f, -80f), new Vector2(0f, -20f),
            42, Color.white, TextAlignmentOptions.Center);

        // Grid 5x2
        float btnW = 200f, btnH = 70f, padX = 20f, padY = 16f;
        float totalW = 5 * btnW + 4 * padX;
        float startX = (1920f - totalW) / 2f;
        float startY = -220f;

        for (int i = 0; i < 10; i++)
        {
            int col = i % 5;
            int row = i / 5;
            float x = startX + col * (btnW + padX);
            float y = startY - row * (btnH + padY);
            int idx = i;

            skyboxButtons[i] = CreateButton(canvasObj.transform,
                skyboxNames[i],
                new Vector2(0f, 1f),
                new Vector2(x, y),
                new Vector2(btnW, btnH),
                () => SelectSkybox(idx));
        }

        // Buton PLAY
        Button playBtn = CreateButton(canvasObj.transform,
            "PLAY",
            new Vector2(0.5f, 0f),
            new Vector2(-160f, 80f),
            new Vector2(320f, 75f),
            OnPlay);
        playBtn.GetComponent<Image>().color = new Color(0.1f, 0.55f, 0.15f);
        playBtn.GetComponentInChildren<TextMeshProUGUI>().fontSize = 30;

        RefreshButtons();
    }

    void SelectSkybox(int idx)
    {
        selectedSkybox = idx;
        RefreshButtons();
    }

    void RefreshButtons()
    {
        for (int i = 0; i < skyboxButtons.Length; i++)
        {
            if (skyboxButtons[i] == null) continue;
            bool sel = i == selectedSkybox;
            skyboxButtons[i].GetComponent<Image>().color = sel ? colorSelected : colorNormal;
            skyboxButtons[i].GetComponentInChildren<TextMeshProUGUI>().color = sel ? Color.black : Color.white;
        }
    }

    void OnPlay()
    {
        PlayerPrefs.SetInt("SelectedSkybox", selectedSkybox);
        PlayerPrefs.Save();
        SceneManager.LoadScene("GameScene");
    }

    Button CreateButton(Transform parent, string label,
        Vector2 anchor, Vector2 anchoredPos, Vector2 size,
        System.Action onClick)
    {
        GameObject obj = new GameObject("Btn_" + label);
        obj.transform.SetParent(parent, false);
        Image img = obj.AddComponent<Image>();
        img.color = colorNormal;
        Button btn = obj.AddComponent<Button>();
        btn.targetGraphic = img;
        ColorBlock cb = btn.colors;
        cb.normalColor = Color.white;
        cb.highlightedColor = new Color(1.3f, 1.3f, 1.3f);
        cb.pressedColor = new Color(0.6f, 0.6f, 0.6f);
        cb.selectedColor = Color.white;
        btn.colors = cb;
        btn.onClick.AddListener(() => onClick());
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = size;
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(obj.transform, false);
        TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
        tmp.text = label;
        tmp.fontSize = 20;
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.fontStyle = FontStyles.Bold;
        RectTransform tr = textObj.GetComponent<RectTransform>();
        tr.anchorMin = Vector2.zero;
        tr.anchorMax = Vector2.one;
        tr.offsetMin = Vector2.zero;
        tr.offsetMax = Vector2.zero;
        return btn;
    }

    void CreateLabel(Transform parent, string text,
        Vector2 anchorMin, Vector2 anchorMax,
        Vector2 offsetMin, Vector2 offsetMax,
        float fontSize, Color color, TextAlignmentOptions align)
    {
        GameObject obj = new GameObject("Label");
        obj.transform.SetParent(parent, false);
        TextMeshProUGUI tmp = obj.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.color = color;
        tmp.alignment = align;
        tmp.fontStyle = FontStyles.Bold;
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = offsetMin;
        rect.offsetMax = offsetMax;
    }
}