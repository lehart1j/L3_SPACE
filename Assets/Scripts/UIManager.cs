using UnityEngine;
using TMPro;
using System.Collections;

public class UIManager : MonoBehaviour
{
    [Header("Text Options")]
    [SerializeField] TMP_Text text;
    [SerializeField] float closeUIAfter = 2f;
    [SerializeField] TMP_Text clueText;

    private void Awake()
    {
        text.enabled = false;
        clueText.enabled = false;
    }
    public void DoorLocked(string key)
    {
        if (!text)
            return;

       text.text = "This door is locked, you need the " + key + " key to unlock it";
        text.enabled = true;
        StartCoroutine(ClearText());
        
    }

    public void KeyPickedup(string key)
    {
        if (!text)
            return;

        text.text = "You have picked up the " + key + " Key";
        text.enabled = true;
        StartCoroutine(ClearText());
    }

    IEnumerator ClearText()
    {
        yield return new WaitForSeconds(closeUIAfter);
        text.enabled = false;

    }

    public void ClueText(string clue)
    {
        clueText.text = clue;
        clueText.enabled = true;
        StartCoroutine(ClearClueText());
    }

    IEnumerator ClearClueText()
    {
        yield return new WaitForSeconds(5f);
        clueText.enabled = false;
    }
}
