using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.InputSystem;

public class NpcDialogue : MonoBehaviour
{
    public string npcName;
    public string[] dialogueLines;
    public GameObject bottleToReveal;
    public float interactDistance = 3f;
    public bool isRockInteraction = false;

    private Transform player;
    private bool hasInteracted = false;
    private bool isDialogueActive = false;
    private TextMeshProUGUI dialogueText;
    private GameObject dialogueCanvas;
    private GameManager gameManager;

    private InputAction interactAction;

    void Start()
    {
        player = GameObject.Find("RobotKyle")?.transform;
        gameManager = GameObject.FindWithTag("GameController")?.GetComponent<GameManager>();

        if (gameManager == null)
            Debug.LogError("GameManager NULL pe NPC: " + npcName);
        else
            Debug.Log("GameManager GASIT pe NPC: " + npcName);

        interactAction = new InputAction("Interact", binding: "<Keyboard>/e");
        interactAction.Enable();

        if (player == null)
            Debug.LogError("RobotKyle nu a fost gasit!");

        if (bottleToReveal != null)
            bottleToReveal.SetActive(false);

        dialogueCanvas = new GameObject("DialogueCanvas_" + npcName);
        Canvas canvas = dialogueCanvas.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 20;
        dialogueCanvas.AddComponent<UnityEngine.UI.CanvasScaler>();
        dialogueCanvas.AddComponent<UnityEngine.UI.GraphicRaycaster>();

        GameObject bg = new GameObject("Background");
        bg.transform.SetParent(dialogueCanvas.transform, false);
        UnityEngine.UI.Image bgImg = bg.AddComponent<UnityEngine.UI.Image>();
        bgImg.color = new Color(0f, 0f, 0f, 0.7f);
        RectTransform bgRect = bg.GetComponent<RectTransform>();
        bgRect.anchorMin = new Vector2(0.1f, 0.05f);
        bgRect.anchorMax = new Vector2(0.9f, 0.25f);
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;

        GameObject textObj = new GameObject("DialogueText");
        textObj.transform.SetParent(bg.transform, false);
        dialogueText = textObj.AddComponent<TextMeshProUGUI>();
        dialogueText.fontSize = 22;
        dialogueText.color = Color.white;
        dialogueText.alignment = TextAlignmentOptions.Center;
        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(20f, 10f);
        textRect.offsetMax = new Vector2(-20f, -10f);

        GameObject hintObj = new GameObject("HintText");
        hintObj.transform.SetParent(dialogueCanvas.transform, false);
        TextMeshProUGUI hintText = hintObj.AddComponent<TextMeshProUGUI>();
        hintText.fontSize = 16;
        hintText.color = new Color(1f, 1f, 0f, 0.8f);
        hintText.alignment = TextAlignmentOptions.Center;
        hintText.text = "Apasa [E] pentru a vorbi";
        RectTransform hintRect = hintObj.GetComponent<RectTransform>();
        hintRect.anchorMin = new Vector2(0.3f, 0.26f);
        hintRect.anchorMax = new Vector2(0.7f, 0.31f);
        hintRect.offsetMin = Vector2.zero;
        hintRect.offsetMax = Vector2.zero;

        dialogueCanvas.SetActive(false);
    }

    void OnDestroy()
    {
        interactAction?.Disable();
    }

    void Update()
    {
        if (player == null || hasInteracted) return;

        float dist = Vector3.Distance(transform.position, player.position);

        if (dist <= interactDistance)
        {
            dialogueCanvas.SetActive(true);

            bool ePressed = interactAction.WasPressedThisFrame();
            Debug.Log($"[{npcName}] dist={dist:F1} ePressed={ePressed} dialogueActive={isDialogueActive}");

            if (ePressed && !isDialogueActive)
            {
                Debug.Log($"[{npcName}] START DIALOGUE");
                StartCoroutine(PlayDialogue());
            }
        }
        else
        {
            if (!isDialogueActive)
                dialogueCanvas.SetActive(false);
        }
    }

    IEnumerator PlayDialogue()
    {
        isDialogueActive = true;

        Debug.Log("PlayDialogue pornit pe: " + npcName + " | gameManager null? " + (gameManager == null));

        if (gameManager != null)
            gameManager.SetTalked(npcName);

        foreach (string line in dialogueLines)
        {
            dialogueText.text = line;
            yield return new WaitForSeconds(4f);
        }

        if (bottleToReveal != null)
            bottleToReveal.SetActive(true);

        if (isRockInteraction && gameManager != null)
            gameManager.CompleteRockInteraction();

        hasInteracted = true;
        dialogueCanvas.SetActive(false);
        isDialogueActive = false;
    }
}