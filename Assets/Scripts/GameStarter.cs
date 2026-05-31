using UnityEngine;
using UnityEngine.Rendering;

public class GameStarter : MonoBehaviour
{
    // Drag here in Inspector: Skybox1...Skybox10 in ordine
    public Material[] skyboxMaterials;

    void Start()
    {
        int skyboxIdx = PlayerPrefs.GetInt("SelectedSkybox", 0);

        if (skyboxMaterials != null && skyboxIdx < skyboxMaterials.Length && skyboxMaterials[skyboxIdx] != null)
        {
            RenderSettings.skybox = skyboxMaterials[skyboxIdx];
            DynamicGI.UpdateEnvironment();
        }
    }
}