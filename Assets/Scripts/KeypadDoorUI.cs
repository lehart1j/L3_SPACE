using UnityEngine;
using TMPro;

public class KeypadDoorUI : MonoBehaviour
{
    [Header("Display")]
    [SerializeField] TMP_Text pinInputText;

    [SerializeField] int maxCodeLength = 4;

    [Header("Audio Options")]
    [SerializeField] SoundManager soundManager;
    [SerializeField] string clearSfxId = "KeyPadClear";
    [SerializeField] string buttonSfxId = "KeyPadPress";

    KeypadDoor door;
    string currentInput = "";

    void Awake()
    {
        if (soundManager == null)
        {
            soundManager = Object.FindAnyObjectByType<SoundManager>();
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            door.CloseKeypadUI();
        }
    }

    public void SetDoor(KeypadDoor door)
    {
        this.door = door;
    }

    void OnEnable()
    {
        Clear();
    }

    void UpdateDisplay()
    {
        if (pinInputText != null)
            pinInputText.text = currentInput;
    }

    public void AddDigit(string digit)
    {
        if (currentInput.Length >= maxCodeLength)
            return;

        soundManager.PlaySFX(buttonSfxId);
        currentInput += digit;
        UpdateDisplay();
    }

    public void Clear()
    {
        currentInput = "";
        UpdateDisplay();
        soundManager.PlaySFX(clearSfxId);
    }

    public void Submit()
    {
        if (door == null)
        {
            Debug.LogWarning("KeypadDoorUI has no KeypadDoor assigned.");
            return;
        }

        Debug.Log($"Submitting keypad code: {currentInput}");
        door.SubmitCode(currentInput);
    }

    public void Cancel()
    {
        // Optional "Cancel" button
        if (door != null)
        {
            door.CloseKeypadUI();
        }
    }
}
