using System.Collections.Generic;
using UnityEngine;

public class KeyInventory : MonoBehaviour
{
    [SerializeField] HashSet<string> keys = new HashSet<string>();

    public void AddKey(string keyId)
    {
        if (string.IsNullOrEmpty(keyId))
        {
            Debug.LogWarning("Tried to add a key with an empty ID.");
            return;
        }

        if (keys.Add(keyId))
        {
            Debug.Log("Picked up key: " + keyId);
        }
        else
        {
            Debug.Log("Already have key: " + keyId);
        }
    }

    public bool HasKey(string keyId)
    {
        if (string.IsNullOrEmpty(keyId)) return false;
        return keys.Contains(keyId);
    }
}
