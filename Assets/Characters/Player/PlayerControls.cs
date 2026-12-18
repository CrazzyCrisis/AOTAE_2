using TMPro;
using Unity.Cinemachine;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;
using Yarn.Unity;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInput))]
public class PlayerControls : MonoBehaviour
{
    public static PlayerControls instance;
    private bool gameover = false;

    [SerializeField] private Camera playerCamera;
    private CinemachineInputAxisController inputAxisController;
    private CharacterController characterController;
    private InputAction moveInput;

    [Header("Movement")]
    [SerializeField] private float WalkSpeed = 5.5f;
    [SerializeField] private float LookSensitivity = 0.1f;
    [SerializeField] private float LookAngleLimit = 0.0f;
    private float currentMoveSpeed = 0.0f;
    private Vector3 moveDirection = Vector3.zero;
    private Vector2 moveVector = Vector2.zero;
    private GameObject currentTarget;

    DialogueRunner dialogueRunner;

    public int infectedBonkCount;
    public int innocentBonkCount;

    public int totalInfected;
    private int infectedLeft;

    private TextMeshProUGUI infectedMessage;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void DontDeletePlayer()
    {
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        infectedBonkCount = 0;
        inputAxisController = FindAnyObjectByType<CinemachineInputAxisController>();
        dialogueRunner = FindAnyObjectByType<DialogueRunner>();
        moveInput = GetComponent<PlayerInput>().actions.FindAction("Move");
        characterController = GetComponent<CharacterController>();
        infectedMessage = GameObject.FindWithTag("InfMessage").GetComponent<TextMeshProUGUI>();

        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }

        if (playerCamera == null)
        {
            Debug.LogError("PlayerControls: No camera assigned and no main camera found in scene!");
            return;
        }

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Confined;
        currentMoveSpeed = WalkSpeed;
    }

    bool CheckForDialogue()
    {
        return dialogueRunner.IsDialogueRunning;
    }

    void DisablePlayerActions()
    {
        inputAxisController.enabled = false;
        moveInput.Disable();
        Cursor.visible = true;
    }

    void EnablePlayerActions()
    {
        inputAxisController.enabled = true;
        moveInput.Enable();
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (gameover) return;
        if (infectedBonkCount + innocentBonkCount >= totalInfected)
        {
            DontDeletePlayer();
            Clock.instance.DontDeleteClock();
            gameover = true;
            SceneManager.LoadScene("GameOver");
            return;
        }
        if (playerCamera == null) return;

        if (CheckForDialogue()) 
             DisablePlayerActions();
        else EnablePlayerActions();

        HandleMovement();
        Raycast();
        infectedMessage.text = $"Total Infected {totalInfected}\nTotal Bonked {infectedBonkCount + innocentBonkCount}";
    }

    void OnMove()
    {
        moveVector = moveInput.ReadValue<Vector2>();
    }

    void OnInteract()
    {
        print("trying to interact");
        
        Raycast();
        BonkNPC();
    }

    void Raycast()
    {
        float maxDistance = 5f;
        LayerMask targetLayers = LayerMask.GetMask("Interactable");

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);

        Debug.DrawRay(ray.origin, ray.direction * maxDistance, Color.green);
        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, targetLayers))
        {
            print("RayCast hit");
            currentTarget = hit.collider.gameObject;
            Debug.Log($"Current target set to: {currentTarget.name}");
        } else { currentTarget = null; }
    }

    public void SetCurrentTarget(GameObject target)
    {
        currentTarget = target;
    }

    public GameObject GetCurrentTarget()
    {
        return currentTarget;
    }

    public void BonkNPC()
    {
        Bonker bonker = FindAnyObjectByType<Bonker>();
        GameObject tempPrompt = GameObject.FindWithTag("TempMessage");
        GameObject messageObject = GameObject.FindWithTag("PlayerMessage");

        if (currentTarget == null) return;
        if (!(bonker.DoesPlayerHaveBonker())) return;

        NPCSystem currentTargetStats = currentTarget.GetComponent<NPCSystem>();

        if (currentTargetStats.IsInfected()) infectedBonkCount++;
        else innocentBonkCount++;

        print($"You've bonked {infectedBonkCount} infected and {innocentBonkCount} innocents");

        print("BONKED " + currentTarget.name);
        tempPrompt.GetComponent<TextMeshProUGUI>().text = "You BONKED " + currentTarget.name + "!";
        messageObject.GetComponent<TextMeshProUGUI>().text = "";
        currentTarget.SetActive(false);
        Clock.instance.AdvanceTime();
        AudioManger.instance.Bonk();
    }


    private void HandleMovement()
    {
        Vector3 forward = playerCamera.transform.forward;
        Vector3 right = playerCamera.transform.right;

        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        float oldY = moveDirection.y;

        Vector2 newSpeed = new Vector2(moveVector.y * currentMoveSpeed, moveVector.x * currentMoveSpeed);
        moveDirection = (forward * newSpeed.x) + (right * newSpeed.y);
        moveDirection.y = oldY;

        characterController.Move(moveDirection * Time.deltaTime);
    }
}

