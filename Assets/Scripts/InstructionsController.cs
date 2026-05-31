using UnityEngine;

using UnityEngine.SceneManagement; // Obligatoriu pentru schimbarea scenelor

public class InstructionsController : MonoBehaviour

{

    [Header("Numele Scenei de Meniu")]

    public string mainMenuSceneName = "MainMenuScene"; // Pune aici numele exact al scenei tale de meniu

    // Funcția pentru butonul GO BACK

    public void GoBackToMainMenu()

    {

        // Încarcă scena meniului principal

        SceneManager.LoadScene(mainMenuSceneName);

    }

}
 