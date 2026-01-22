using UnityEngine;
using UnityEngine.InputSystem; // for Keyboard.current
using TMPro;
using System.Collections;

[RequireComponent(typeof(Collider))]
public class KeypadDoor : MonoBehaviour
{
    [SerializeField] FirstPersonController playerController;

    [Header("Code Settings")]
    [SerializeField] string correctCode = "1234";
    [SerializeField] int maxAttempts = 3;
    [SerializeField] float lockoutDuration = 30f;
    [SerializeField] Transform interactionPoint;

    [Header("Door References")]
    [SerializeField] Animator doorAnimator;
    [SerializeField] string openTrigger = "DoorOpen";
    [SerializeField] Collider solidDoorCollider;

    [Header("Keypad UI")]
    [SerializeField] GameObject keypadUIRoot; // panel/canvas to show/hide
    [SerializeField] KeypadDoorUI keypadUI;    // script handling the buttons

    [Header("UI")]
    [SerializeField] TMP_Text interactText; // Text to give instructions.

    [Header("Audio (SoundManager IDs)")]
    [SerializeField] string correctSfxId = "KeyPadCorrect";
    [SerializeField] string incorrectSfxId = "KeyPadWrong";


    int remainingAttempts;
    bool isLockedOut = false;
    float lockoutEndTime = 0f;
    bool isOpen = false;
    bool isInteracting = false; // UI currently open?
    bool playerInRange = false;

    Coroutine hintRoutine;

    void Reset()
    {
        var col = GetComponent<Collider>();
        if (col != null)
            col.isTrigger = true;
    }

    void Awake()
    {
        remainingAttempts = maxAttempts;

        if (interactText == null)
        {
            interactText = GetComponentInChildren<TMP_Text>(true);
        }

        if (interactText != null)
        {
            interactText.enabled = false;
        }


        if (keypadUIRoot != null)
            keypadUIRoot.SetActive(false);

        if (keypadUI == null && keypadUIRoot != null)
            keypadUI = keypadUIRoot.GetComponentInChildren<KeypadDoorUI>();

        if (keypadUI != null)
            keypadUI.SetDoor(this);

        if (playerController == null) 
        {
            playerController = Object.FindAnyObjectByType<FirstPersonController>();
        }

        if (keypadUIRoot != null)
            keypadUIRoot.SetActive(false);

        if (keypadUI == null && keypadUIRoot != null)
            keypadUI = keypadUIRoot.GetComponentInChildren<KeypadDoorUI>();

        if (keypadUI != null)
            keypadUI.SetDoor(this);
    }

    void Update()
    {
        // Clear lockout after time has passed
        if (isLockedOut && Time.time >= lockoutEndTime)
        {
            isLockedOut = false;
            remainingAttempts = maxAttempts;
            Debug.Log("Keypad lockout expired, player can try again.");
        }

        if (playerInRange)
        {
            if (isLockedOut)
            {
                float remaining = Mathf.Max(0f, lockoutEndTime - Time.time);
                if (interactText != null)
                {
                    interactText.enabled = true;
                    interactText.text = $"Keypad locked. Try again in {remaining:F1} seconds";
                }
            }
            else if (!isInteracting)
            {
                //Only show prompt when not
                if (interactText != null)
                {
                    interactText.enabled = true;
                    interactText.text = "Door locked. Press E to interact";
                }        
            }
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInRange = true;

        if (!isLockedOut)
            ShowHint("Door Locked. Press E to interact.");
    }
    void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            TryStartInteraction();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInRange = false;
        HideHint();


        if (isInteracting)
        {
            CloseKeypadUI();
        }
    }

    void TryStartInteraction()
    {
        if (isInteracting)
            return;

        if (isLockedOut)
        {
            float remaining = Mathf.Max(0f, lockoutEndTime - Time.time);
            ShowHint($"Keypad locked. Try again in {remaining:F1} seconds.");
            Debug.Log($"Keypad locked. Try again in {remaining:F1} seconds.");
            return;
        }

        //Snap the player into clean pos before opening UI
        MovePlayerToInteractionPoint();
        OpenKeypadUI();
    }

    void OpenKeypadUI()
    {
        if (keypadUIRoot == null)
        {
            Debug.LogWarning("Keypad UI Root not assigned on " + name);
            return;
        }

        keypadUIRoot.SetActive(true);
        isInteracting = true;
        Debug.Log("Keypad UI opened.");

        if (playerController != null) 
        {
            playerController.SetInputEnabled(false); // Unlock mouse
        }
    }

    public void CloseKeypadUI()
    {
        if (keypadUIRoot != null)
        {
            keypadUIRoot.SetActive(false);
        }

        isInteracting = false;
        Debug.Log("Keypad UI closed.");

        if (playerController != null)
        {
            playerController.SetInputEnabled(true); // Re-lock mouse
        }
    }

    // Called by KeypadDoorUI when player presses "Enter"
    public void SubmitCode(string enteredCode)
    {
        if (isLockedOut)
        {
            float remaining = lockoutEndTime - Time.time;
            ShowHint($"Keypad locked. Try again in {remaining:F1} seconds.");
            Debug.Log($"Keypad locked. Try again in {remaining:F1} seconds.");
            return;
        }

        Debug.Log("Keypad submitted code: " + enteredCode);

        if (enteredCode == correctCode)
        {
            // SUCCESS
            Debug.Log("Correct code entered. Opening door.");
            PlaySfx(correctSfxId);
            OpenDoor();
            CloseKeypadUI();
            HideHint();
        }
        else
        {
            // FAILURE
            remainingAttempts--;

            //Clear keypad
            if (keypadUI != null)
                keypadUI.Clear();

            ShowHint($"Incorrect code. Remaining attempts: {remainingAttempts}");
            Debug.Log($"Incorrect code. Remaining attempts: {remainingAttempts}");


            PlaySfx(incorrectSfxId);

            if (remainingAttempts <= 0)
            {
                isLockedOut = true;
                lockoutEndTime = Time.time + lockoutDuration;
                ShowHint($"Too many failed attempts. Keypad locked for {lockoutDuration} seconds.");
                CloseKeypadUI();
                Debug.Log($"Too many failed attempts. Keypad locked for {lockoutDuration} seconds.");
                remainingAttempts = maxAttempts; // reset for after lockout
            }
        }
    }

    void OpenDoor()
    {
        if (isOpen)
            return;

        isOpen = true;

        if (doorAnimator != null)
        {
            doorAnimator.SetTrigger(openTrigger);
        }

        if (solidDoorCollider != null)
        {
            solidDoorCollider.enabled = false; // let the player through
        }
    }

    void PlaySfx(string id)
    {
        if (SoundManager.Instance != null && !string.IsNullOrEmpty(id))
        {
            SoundManager.Instance.PlaySFX(id);
        }
    }

    void ShowHint(string message)
    {
        if (interactText == null)
            return;

        interactText.text = message;
        interactText.enabled = true;

        //Restart timer
        if (hintRoutine != null)
            StopCoroutine(hintRoutine);

        hintRoutine = StartCoroutine(CloseTextAfterDelay(5f));
    }

    void HideHint()
    {
        if (interactText == null)
            return;

        if (hintRoutine != null)
            StopCoroutine(hintRoutine);

        interactText.enabled = false;
    }

    IEnumerator CloseTextAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (interactText != null && !isLockedOut)
            interactText.enabled = false;
    }

    void MovePlayerToInteractionPoint()
    {
        if (playerController == null || interactionPoint == null)
            return;

        var cc = playerController.GetComponent<CharacterController>();
        if (cc == null)
            return;

        //Temp disable CC to set pos
        cc.enabled = false;
        playerController.transform.position = interactionPoint.position;
        playerController.transform.rotation = interactionPoint.rotation;
        cc.enabled = true;
    }
}
