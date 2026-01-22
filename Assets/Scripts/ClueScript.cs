using UnityEngine;


public class ClueScript : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] UIManager uiManager;
    [SerializeField] string clueText;

    private void Awake()
    {
        uiManager = Object.FindAnyObjectByType<UIManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Debug.Log("Player Entered Clue");
            uiManager.ClueText(clueText);
        }
    }




}
