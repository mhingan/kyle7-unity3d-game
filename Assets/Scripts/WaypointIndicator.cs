using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WaypointIndicator : MonoBehaviour
{
    private Camera cam;
    private Canvas canvas;
    private GameManager gameManager;

    private Transform npc_S4, npc_S2, npc_S3;
    private RectTransform ind_S4, ind_S2, ind_S3;

    private Transform bottle_E1, bottle_H1, bottle_M1, cloud1;
    private RectTransform ind_E1, ind_H1, ind_M1, ind_Cloud1;

    private Transform npc_Snowman, npc_Menhir;
    private RectTransform ind_Snowman, ind_Menhir;

    private Transform bottle_M2, bottle_E2, cloud2;
    private RectTransform ind_M2, ind_E2, ind_Cloud2;

    private Transform npc_Rock, shuttle;
    private RectTransform ind_Rock, ind_Shuttle;

    void Start()
    {
        cam = Camera.main;
        gameManager = Object.FindFirstObjectByType<GameManager>();

        GameObject canvasObj = new GameObject("IndicatorCanvas");
        canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;
        canvasObj.AddComponent<CanvasScaler>();
        canvasObj.AddComponent<GraphicRaycaster>();

        npc_S4     = FindTarget("S4");
        npc_S2     = FindTarget("S2");
        npc_S3     = FindTarget("S3");
        npc_Snowman = FindTarget("Snowman_02");
        npc_Menhir  = FindTarget("PT_Menhir_Rock_02-2");
        npc_Rock    = FindTarget("PA_RockSet3_Pile1");
        shuttle     = FindTarget("SpaceShuttle_v2");

        bottle_E1 = FindTarget("Bottle_Endurance-1");
        bottle_H1 = FindTarget("Bottle_Health-1");
        bottle_M1 = FindTarget("Bottle_Mana-1");
        cloud1    = FindTarget("Thundercloud_Prewarm-1");
        bottle_M2 = FindTarget("Bottle_Mana-2");
        bottle_E2 = FindTarget("Bottle_Endurance-2");
        cloud2    = FindTarget("Thundercloud_Prewarm-2");

        ind_S4      = CreateIndicator(canvasObj.transform, "S4",          new Color(1f, 0.5f, 0f));
        ind_H1      = CreateIndicator(canvasObj.transform, "Health",       new Color(1f, 0.2f, 0.2f));
        ind_S2      = CreateIndicator(canvasObj.transform, "S2",          new Color(1f, 0.5f, 0f));
        ind_E1      = CreateIndicator(canvasObj.transform, "Endurance",    new Color(0.2f, 1f, 0.2f));
        ind_S3      = CreateIndicator(canvasObj.transform, "S3",          new Color(1f, 0.5f, 0f));
        ind_M1      = CreateIndicator(canvasObj.transform, "Mana",         new Color(0.2f, 0.4f, 1f));
        ind_Cloud1  = CreateIndicator(canvasObj.transform, "Portal",       new Color(1f, 0.9f, 0f));

        ind_Snowman = CreateIndicator(canvasObj.transform, "Snowman",      new Color(1f, 0.5f, 0f));
        ind_M2      = CreateIndicator(canvasObj.transform, "Mana 2",       new Color(0f, 1f, 1f));
        ind_Menhir  = CreateIndicator(canvasObj.transform, "Menhir",       new Color(1f, 0.5f, 0f));
        ind_E2      = CreateIndicator(canvasObj.transform, "Endurance 2",  new Color(0.2f, 1f, 0.2f));
        ind_Cloud2  = CreateIndicator(canvasObj.transform, "Portal 2",     new Color(1f, 0.9f, 0f));

        ind_Rock    = CreateIndicator(canvasObj.transform, "Altar",        new Color(1f, 0.5f, 0f));
        ind_Shuttle = CreateIndicator(canvasObj.transform, "Nava!",        new Color(1f, 0f, 0.5f));

        HideAll();
    }

    void HideAll()
    {
        ind_S4.gameObject.SetActive(false);
        ind_S2.gameObject.SetActive(false);
        ind_S3.gameObject.SetActive(false);
        ind_Snowman.gameObject.SetActive(false);
        ind_Menhir.gameObject.SetActive(false);
        ind_Rock.gameObject.SetActive(false);
        ind_Shuttle.gameObject.SetActive(false);
        ind_E1.gameObject.SetActive(false);
        ind_H1.gameObject.SetActive(false);
        ind_M1.gameObject.SetActive(false);
        ind_Cloud1.gameObject.SetActive(false);
        ind_M2.gameObject.SetActive(false);
        ind_E2.gameObject.SetActive(false);
        ind_Cloud2.gameObject.SetActive(false);
    }

    Transform FindTarget(string name)
    {
        GameObject obj = GameObject.Find(name);
        return obj != null ? obj.transform : null;
    }

    RectTransform CreateIndicator(Transform parent, string label, Color color)
    {
        GameObject dot = new GameObject("Indicator_" + label);
        dot.transform.SetParent(parent, false);

        Image img = dot.AddComponent<Image>();
        img.color = color;
        img.sprite = CreateCircleSprite();

        RectTransform rect = dot.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(22f, 22f);

        GameObject outline = new GameObject("Outline");
        outline.transform.SetParent(dot.transform, false);
        Image outlineImg = outline.AddComponent<Image>();
        outlineImg.color = new Color(1f, 1f, 1f, 0.5f);
        outlineImg.sprite = CreateCircleSprite();
        RectTransform outlineRect = outline.GetComponent<RectTransform>();
        outlineRect.sizeDelta = new Vector2(28f, 28f);
        outlineRect.anchoredPosition = Vector2.zero;
        outline.transform.SetAsFirstSibling();

        GameObject textObj = new GameObject("Label");
        textObj.transform.SetParent(dot.transform, false);
        TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
        tmp.text = label;
        tmp.fontSize = 11f;
        tmp.color = Color.white;
        tmp.fontStyle = TMPro.FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        RectTransform labelRect = textObj.GetComponent<RectTransform>();
        labelRect.sizeDelta = new Vector2(80f, 18f);
        labelRect.anchoredPosition = new Vector2(0f, 22f);

        return rect;
    }

    Sprite CreateCircleSprite()
    {
        int size = 64;
        Texture2D tex = new Texture2D(size, size);
        float center = size / 2f;
        float radius = size / 2f - 1f;

        for (int x = 0; x < size; x++)
            for (int y = 0; y < size; y++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                float alpha = Mathf.Clamp01(1f - (dist - radius + 1.5f));
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }

    void Update()
    {
        bool level1Complete = gameManager.IsLevel1Complete();
        bool level2Complete = gameManager.IsLevel2Complete();
        bool rockDone       = gameManager.IsLevel3RockDone();

        HideAll();

        // ── NIVEL 1 ──────────────────────────────────────────────
        // S4 -> Health -> S2 -> Endurance -> S3 -> Mana -> Portal
        if (!level1Complete)
        {
            if (!gameManager.HasTalkedS4())
                UpdateIndicator(ind_S4, npc_S4);
            else if (!gameManager.HasHealth1())
                UpdateIndicator(ind_H1, bottle_H1, false);
            else if (!gameManager.HasTalkedS2())
                UpdateIndicator(ind_S2, npc_S2);
            else if (!gameManager.HasEndurance1())
                UpdateIndicator(ind_E1, bottle_E1, false);
            else if (!gameManager.HasTalkedS3())
                UpdateIndicator(ind_S3, npc_S3);
            else if (!gameManager.HasMana1())
                UpdateIndicator(ind_M1, bottle_M1, false);
            else
                UpdateIndicator(ind_Cloud1, cloud1);
        }
        // ── NIVEL 2 ──────────────────────────────────────────────
        // Snowman -> Mana2 -> Menhir -> Endurance2 -> Portal2
        else if (!level2Complete)
        {
            if (!gameManager.HasTalkedSnowman())
                UpdateIndicator(ind_Snowman, npc_Snowman);
            else if (!gameManager.HasMana2())
                UpdateIndicator(ind_M2, bottle_M2, false);
            else if (!gameManager.HasTalkedMenhir())
                UpdateIndicator(ind_Menhir, npc_Menhir);
            else if (!gameManager.HasEndurance2())
                UpdateIndicator(ind_E2, bottle_E2, false);
            else
                UpdateIndicator(ind_Cloud2, cloud2);
        }
        // ── NIVEL 3 ──────────────────────────────────────────────
        // Altar -> Nava
        else
        {
            if (!rockDone)
                UpdateIndicator(ind_Rock, npc_Rock);
            else
                UpdateIndicator(ind_Shuttle, shuttle);
        }
    }

    void UpdateIndicator(RectTransform indicator, Transform target)
    {
        UpdateIndicator(indicator, target, true);
    }

    void UpdateIndicator(RectTransform indicator, Transform target, bool checkActive)
    {
        if (indicator == null) return;

        if (target == null || (checkActive && !target.gameObject.activeSelf))
        {
            indicator.gameObject.SetActive(false);
            return;
        }

        indicator.gameObject.SetActive(true);
        float margin = 50f;
        Vector3 screenPos = cam.WorldToScreenPoint(target.position);
        bool isBehind = screenPos.z < 0;

        if (!isBehind && screenPos.x > margin && screenPos.x < Screen.width - margin
            && screenPos.y > margin && screenPos.y < Screen.height - margin)
        {
            indicator.position = screenPos;
        }
        else
        {
            if (isBehind) screenPos *= -1;
            screenPos -= new Vector3(Screen.width / 2, Screen.height / 2, 0);
            float angle = Mathf.Atan2(screenPos.y, screenPos.x);
            float cos = Mathf.Cos(angle);
            float sin = Mathf.Sin(angle);

            if (Mathf.Abs(cos) > Mathf.Abs(sin))
                screenPos = new Vector3(
                    Mathf.Sign(cos) * (Screen.width / 2 - margin),
                    sin / Mathf.Abs(cos) * (Screen.width / 2 - margin), 0);
            else
                screenPos = new Vector3(
                    cos / Mathf.Abs(sin) * (Screen.height / 2 - margin),
                    Mathf.Sign(sin) * (Screen.height / 2 - margin), 0);

            screenPos += new Vector3(Screen.width / 2, Screen.height / 2, 0);
            indicator.position = screenPos;
        }
    }
}