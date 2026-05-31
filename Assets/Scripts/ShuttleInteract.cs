using UnityEngine;
using System.Collections;
using TMPro;

public class ShuttleInteract : MonoBehaviour
{
    public float interactDistance = 5f;
    public float takeoffDuration = 6f;
    public float riseHeight = 3f;
    public float launchDistance = 300f;

    private Transform player;
    private GameManager gameManager;
    private bool activated = false;
    private TextMeshProUGUI fadeText;
    private Camera mainCamera;

    void Start()
    {
        player = GameObject.Find("RobotKyle")?.transform;
        gameManager = Object.FindFirstObjectByType<GameManager>();
        mainCamera = Camera.main;
    }

    void Update()
    {
        if (player == null || activated) return;
        // if (!gameManager.IsLevel2Complete()) return;
        // if (!gameManager.IsLevel3RockDone()) return;

        float dist = Vector3.Distance(transform.position, player.position);
        if (dist <= interactDistance)
        {
            var keyboard = UnityEngine.InputSystem.Keyboard.current;
            if (keyboard != null && keyboard.eKey.wasPressedThisFrame)
            {
                activated = true;
                gameManager.SetLevel3Complete();
                StartCoroutine(PlayCutscene());
            }
        }
    }

    IEnumerator PlayCutscene()
    {
        // ascunde playerul
        GameObject robotKyle = GameObject.Find("RobotKyle");
        if (robotKyle != null) robotKyle.SetActive(false);

        // dezactiveaza ThirdPersonCamera script
        ThirdPersonCamera tpc = mainCamera.GetComponent<ThirdPersonCamera>();
        if (tpc != null) tpc.enabled = false;

        // --- FAZA 1: nava se ridica incet 3 metri ---
        float elapsed = 0f;
        float riseDuration = 2f;
        Vector3 startPos = transform.position;
        Vector3 risePos = startPos + Vector3.up * riseHeight;

        while (elapsed < riseDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / riseDuration);
            transform.position = Vector3.Lerp(startPos, risePos, t);

            // camera urmareste nava
            mainCamera.transform.position = Vector3.Lerp(
                mainCamera.transform.position,
                transform.position + new Vector3(0f, 2f, -10f),
                Time.deltaTime * 2f
            );
            mainCamera.transform.LookAt(transform.position);

            yield return null;
        }

        // --- FAZA 2: nava pleaca diagonal (x si y) ca o racheta ---
        elapsed = 0f;
        Vector3 launchDir = (transform.forward + Vector3.up * 2f).normalized;        Vector3 launchTarget = risePos + launchDir * launchDistance;
        Vector3 cameraStopPos = mainCamera.transform.position;
        bool cameraStopped = false;
        float cameraFollowTime = 2f;

        while (elapsed < takeoffDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / takeoffDuration;
            float smooth = Mathf.SmoothStep(0f, 1f, t);

            transform.position = Vector3.Lerp(risePos, launchTarget, smooth);

            // camera urmareste primele 2 secunde apoi se opreste
            if (elapsed < cameraFollowTime)
            {
                mainCamera.transform.position = Vector3.Lerp(
                    mainCamera.transform.position,
                    transform.position + new Vector3(-5f, 3f, -12f),
                    Time.deltaTime * 1.5f
                );
                mainCamera.transform.LookAt(transform.position);
                cameraStopPos = mainCamera.transform.position;
            }
            else
            {
                // camera sta pe loc, doar priveste nava
                if (!cameraStopped)
                {
                    cameraStopped = true;
                }
                mainCamera.transform.LookAt(transform.position);
            }

            yield return null;
        }

        // --- FAZA 3: creaza canvas ---
        GameObject canvasObj = new GameObject("CutsceneCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 99;
        canvasObj.AddComponent<UnityEngine.UI.CanvasScaler>();
        canvasObj.AddComponent<UnityEngine.UI.GraphicRaycaster>();

        GameObject bg = new GameObject("Background");
        bg.transform.SetParent(canvasObj.transform, false);
        UnityEngine.UI.Image bgImg = bg.AddComponent<UnityEngine.UI.Image>();
        bgImg.color = new Color(0f, 0f, 0f, 0f);
        RectTransform bgRect = bg.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;

        GameObject textObj = new GameObject("EndText");
        textObj.transform.SetParent(canvasObj.transform, false);
        fadeText = textObj.AddComponent<TextMeshProUGUI>();
        fadeText.text = "KYLE-7 a părăsit planeta Arvoles.\nMisiune completă.\n\nArvoles continuă să aștepte următorul vizitator.\nMisiune completă. \nArvoles continuă să aștepte următorul vizitator.";
        fadeText.fontSize = 48;
        fadeText.color = new Color(1f, 1f, 1f, 0f);
        fadeText.alignment = TextAlignmentOptions.Center;
        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0.1f, 0.4f);
        textRect.anchorMax = new Vector2(0.9f, 0.6f);
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        // --- FAZA 4: fade to black ---
        float fadeDuration = 2f;
        elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            bgImg.color = new Color(0f, 0f, 0f, elapsed / fadeDuration);
            yield return null;
        }

        // --- FAZA 5: arata textul ---
        elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            fadeText.color = new Color(1f, 1f, 1f, elapsed / fadeDuration);
            yield return null;
        }

        yield return new WaitForSeconds(3f);
        Application.Quit();
    }
}