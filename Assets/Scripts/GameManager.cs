using UnityEngine;
using System.Collections;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Sounds")]
    public AudioClip portalBreakSound;

    private GameObject b1, b2;
    private GameObject cloud1Obj, cloud2Obj;
    private TextMeshProUGUI unlockText;

    private bool hasEndurance1, hasHealth1, hasMana1;
    private bool hasMana2, hasEndurance2;
    private bool level3RockDone;
    private bool level1Complete, level2Complete, level3Complete;
    private bool inCloud1, inCloud2;
    private float cloudTimer1, cloudTimer2;

    private bool talkedS4, talkedS2, talkedS3;
    private bool talkedSnowman, talkedMenhir, talkedRock;

    void Start()
    {
        b1 = GameObject.Find("b1");
        b2 = GameObject.Find("b2");
        cloud1Obj = GameObject.Find("Thundercloud_Prewarm-1");
        cloud2Obj = GameObject.Find("Thundercloud_Prewarm-2");

        GameObject e2 = GameObject.Find("Bottle_Endurance-2");
        if (e2 != null) e2.SetActive(false);

        GameObject canvasObj = new GameObject("GameCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObj.AddComponent<UnityEngine.UI.CanvasScaler>();
        canvasObj.AddComponent<UnityEngine.UI.GraphicRaycaster>();

        GameObject textObj = new GameObject("UnlockText");
        textObj.transform.SetParent(canvasObj.transform, false);
        unlockText = textObj.AddComponent<TextMeshProUGUI>();
        unlockText.text = "";
        unlockText.fontSize = 48;
        unlockText.alignment = TextAlignmentOptions.Center;
        unlockText.color = Color.yellow;

        RectTransform rect = textObj.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.8f);
        rect.anchorMax = new Vector2(0.5f, 0.8f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(800, 100);

        unlockText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (!level1Complete && hasEndurance1 && hasHealth1 && hasMana1 && inCloud1)
        {
            cloudTimer1 += Time.deltaTime;
            if (cloudTimer1 >= 5f)
            {
                level1Complete = true;
                if (b1 != null) b1.SetActive(false);
                if (cloud1Obj != null) cloud1Obj.SetActive(false);
                if (portalBreakSound != null)
                    AudioSource.PlayClipAtPoint(portalBreakSound, Camera.main.transform.position);
                ShowText("Level 2 Unlocked!");
                StartCoroutine(HideTextAfter(3f));
            }
        }
        else if (!inCloud1)
        {
            cloudTimer1 = 0f;
        }

        if (level1Complete && !level2Complete && hasMana2 && hasEndurance2 && inCloud2)
        {
            cloudTimer2 += Time.deltaTime;
            if (cloudTimer2 >= 5f)
            {
                level2Complete = true;
                if (b2 != null) b2.SetActive(false);
                if (cloud2Obj != null) cloud2Obj.SetActive(false);
                if (portalBreakSound != null)
                    AudioSource.PlayClipAtPoint(portalBreakSound, Camera.main.transform.position);
                ShowText("Level 3 Unlocked!");
                StartCoroutine(HideTextAfter(3f));
            }
        }
        else if (!inCloud2)
        {
            cloudTimer2 = 0f;
        }
    }

    public void CollectItem(string itemName)
    {
        if (itemName == "Bottle_Endurance-1") hasEndurance1 = true;
        if (itemName == "Bottle_Health-1") hasHealth1 = true;
        if (itemName == "Bottle_Mana-1") hasMana1 = true;
        if (itemName == "Bottle_Mana-2") hasMana2 = true;
        if (itemName == "Bottle_Endurance-2") hasEndurance2 = true;
    }

    public void SetInCloud(int cloudIndex, bool isInside)
    {
        if (cloudIndex == 1) inCloud1 = isInside;
        if (cloudIndex == 2) inCloud2 = isInside;
    }

    public void CompleteRockInteraction()
    {
        level3RockDone = true;
        ShowText("Mergi la naveta!");
        StartCoroutine(HideTextAfter(4f));
    }

    public void SetTalked(string npcName)
    {
        if (npcName == "S4") talkedS4 = true;
        if (npcName == "S2") talkedS2 = true;
        if (npcName == "S3") talkedS3 = true;
        if (npcName == "Snowman_02") talkedSnowman = true;
        if (npcName == "PT_Menhir_Rock_02-2") talkedMenhir = true;
        if (npcName == "PA_RockSet3_Pile1") talkedRock = true;
    }

    void ShowText(string message)
    {
        if (unlockText == null) return;
        unlockText.text = message;
        unlockText.gameObject.SetActive(true);
    }

    IEnumerator HideTextAfter(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        unlockText.gameObject.SetActive(false);
    }

    public bool IsLevel1Complete() => level1Complete;
    public bool IsLevel2Complete() => level2Complete;
    public bool IsLevel3Complete() => level3Complete;
    public bool IsLevel3RockDone() => level3RockDone;
    public bool HasAllLevel1Bottles() => hasEndurance1 && hasHealth1 && hasMana1;
    public bool HasAllLevel2Bottles() => hasMana2 && hasEndurance2;
    public bool HasMana2() => hasMana2;
    public bool HasHealth1() => hasHealth1;
    public bool HasEndurance1() => hasEndurance1;
    public bool HasMana1() => hasMana1;
    public bool HasEndurance2() => hasEndurance2;
    public bool HasTalkedS4() => talkedS4;
    public bool HasTalkedS2() => talkedS2;
    public bool HasTalkedS3() => talkedS3;
    public bool HasTalkedSnowman() => talkedSnowman;
    public bool HasTalkedMenhir() => talkedMenhir;
    public bool HasTalkedRock() => talkedRock;
    public void SetLevel3Complete() { level3Complete = true; }
}