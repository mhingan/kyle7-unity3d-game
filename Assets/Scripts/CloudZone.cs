using UnityEngine;

public class CloudZone : MonoBehaviour
{
    public int cloudIndex;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            Object.FindFirstObjectByType<GameManager>().SetInCloud(cloudIndex, true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            Object.FindFirstObjectByType<GameManager>().SetInCloud(cloudIndex, false);
    }
}