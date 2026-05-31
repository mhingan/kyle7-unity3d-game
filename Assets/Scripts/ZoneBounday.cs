using UnityEngine;

using System.Collections;

using UnityEngine.SceneManagement; // Necesar pentru restart scene

public class ZoneBoundary : MonoBehaviour

{

    [Header("Configurare Timp")]

    public float timeAllowedInFog = 10f; // Secundele până moare jucătorul

    private Coroutine deathCoroutine;

    // Se declanșează când playerul intră în barieră

    private void OnTriggerEnter(Collider other)

    {

        if (other.CompareTag("Player"))

        {

            Debug.Log("Ai intrat în ceața toxică! Ieși în " + timeAllowedInFog + " secunde!");

            // Pornim numărătoarea inversă

            deathCoroutine = StartCoroutine(StartDeathTimer());

        }

    }

    // Se declanșează când playerul iese din barieră

    private void OnTriggerExit(Collider other)

    {

        if (other.CompareTag("Player"))

        {

            Debug.Log("Ai ieșit din ceață. Ești în siguranță.");

            // Dacă a ieșit la timp, oprim numărătoarea ca să nu moară

            if (deathCoroutine != null)

            {

                StopCoroutine(deathCoroutine);

            }

        }

    }

    // Numărătoarea inversă (Coroutine)

    IEnumerator StartDeathTimer()

    {

        yield return new WaitForSeconds(timeAllowedInFog);

        // Dacă timpul a trecut și coroutine-ul nu a fost oprit, playerul moare

        DieAndReset();

    }

    void DieAndReset()

    {

        Debug.Log("Ai murit în ceață! Jocul se resetează...");

        // Încarcă din nou scena curentă de la zero

        Scene currentScene = SceneManager.GetActiveScene();

        SceneManager.LoadScene(currentScene.name);

    }

}
 