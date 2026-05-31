using UnityEngine;

public class CollectibleItem : MonoBehaviour
{
    public string itemName;
    public AudioClip collectSound;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger atins de: " + other.name + " tag: " + other.tag);
        if (other.CompareTag("Player"))
        {
            Object.FindFirstObjectByType<GameManager>().CollectItem(itemName);
            if (collectSound != null)
                AudioSource.PlayClipAtPoint(collectSound, transform.position);
            gameObject.SetActive(false);
        }
    }
}