using UnityEngine;

[RequireComponent(typeof(Collider))]
public class KeyPickup : MonoBehaviour
{
    [SerializeField] string keyId = "RedKey";

    [Header("Audio")]
    [SerializeField] string keySfx = "KeyPickup";

    [SerializeField] UIManager uiManager;

    private void Reset()
    {
        var col = GetComponent<Collider>();
        if (col != null)
        {
            col.isTrigger = true;
        }
    }

    private void Awake()
    {
        if (uiManager == null)
        {
            uiManager = Object.FindAnyObjectByType<UIManager>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Check it's the player
        if (!other.CompareTag("Player"))
        {
            Debug.Log("Trigger entered by non-player: " + other.name);
            return;
        }

        KeyInventory inventory = other.GetComponent<KeyInventory>();
        
        if (inventory == null)
        {
            Debug.LogWarning("Player entered key trigger but has no KeyInventory.");
            return;
        }

        inventory.AddKey(keyId);
        Debug.Log("Key " + keyId + " picked up. Destroying key object.");

        if (uiManager != null)
        {
            uiManager.KeyPickedup(keyId);
        }

        uiManager.KeyPickedup(keyId);
        Destroy(gameObject);

        if (!string.IsNullOrEmpty(keySfx))
            SoundManager.Instance.PlaySFX(keySfx);


    }
}
