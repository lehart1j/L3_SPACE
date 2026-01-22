using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Door : MonoBehaviour
{
    [Header("Key Requirement")]
    [SerializeField] string requiredKeyId = "";   // Empty = no key required

    [Header("Door Behaviour")]
    [SerializeField] bool openOnce = false;       // If true, door will only open once

    [Header("Door References")]
    [SerializeField] Animator doorAnimator;       // Animator on the door mesh
    [SerializeField] string openTrigger;
    [SerializeField] string closeTrigger;
    [SerializeField] Collider solidDoorCollider;  // Collider that physically blocks the player

    [Header("Audio")]
    [SerializeField] string openSfxId = "OpenDoor";
    [SerializeField] string closeSfxId = "CloseDoor";
    [SerializeField] string doorLockedSfxId = "LockedDoor";

    bool isOpen = false;
    bool openedOnce = false;

    void Reset()
    {
        // This collider is the trigger volume around the door
        var col = GetComponent<Collider>();
        if (col != null)
        {
            col.isTrigger = true;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        Debug.Log("Player has entered the door trigger: " + name);

        // If this door can only open once and it's already done that, bail out
        if (openOnce && openedOnce)
        {
            Debug.Log("Door " + name + " can only be opened once and has already been used.");
            return;
        }

        KeyInventory inventory = other.GetComponent<KeyInventory>();
        if (inventory == null)
        {
            Debug.LogWarning("Player entered door trigger but has no KeyInventory.");
            return;
        }

        if (isOpen)
        {
            Debug.Log("Door already open: " + name);
            return;
        }

        // Explicitly compute whether player can open this door
        bool hasRequiredKey = string.IsNullOrEmpty(requiredKeyId) || inventory.HasKey(requiredKeyId);

        if (hasRequiredKey)
        {
            Debug.Log("Opening door " + name + ". Required key satisfied: '" + requiredKeyId + "'");
            OpenDoor();
        }
        else
        {
            Debug.Log("Door " + name + " locked. Requires key: '" + requiredKeyId + "'");
            SoundManager.Instance.PlaySFX(doorLockedSfxId);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (!isOpen)
            return;

        Debug.Log("Closing door after player left: " + name);
        CloseDoor();
    }

    void OpenDoor()
    {
        isOpen = true;

        if (doorAnimator != null)
        {
            doorAnimator.ResetTrigger(closeTrigger);
            doorAnimator.SetTrigger(openTrigger);
        }
        else
        {
            Debug.LogWarning("Door " + name + " has no Animator assigned.");
        }

        if(!string.IsNullOrEmpty(openSfxId))
            SoundManager.Instance.PlaySFX(openSfxId);

        if (solidDoorCollider != null)
        {
            solidDoorCollider.enabled = false; // Let the player pass through
        }
        else
        {
            Debug.LogWarning("Door " + name + " has no solidDoorCollider assigned.");
        }
    }

    void CloseDoor()
    {
        isOpen = false;

        if (doorAnimator != null)
        {
            doorAnimator.ResetTrigger(openTrigger);
            doorAnimator.SetTrigger(closeTrigger);
        }
        
        if(!string.IsNullOrEmpty(openSfxId))
            SoundManager.Instance.PlaySFX(closeSfxId);

        if (solidDoorCollider != null)
        {
            solidDoorCollider.enabled = true; // Block again once closed
        }

        // If this door should only ever open once, mark it as used now
        if (openOnce)
        {
            openedOnce = true;
            Debug.Log("Door " + name + " marked as opened once; it will not open again.");
        }
    }
}
