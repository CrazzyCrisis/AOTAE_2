using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Bonker : MonoBehaviour
{

    private bool player_detection = false;
    private InputAction interact;
    private TextMeshProUGUI interactPrompt;
    private TextMeshProUGUI tempPrompt;
    private bool playerHasBonker = false;
    private GameObject player;
    private float cooldownTime; // for use between interactions

    public bool DoesPlayerHaveOtherObjects()
    {
        Thermometer thermoObject = GameObject.FindAnyObjectByType<Thermometer>();

        if (thermoObject.DoesPlayerHaveThermo()) return true;

        return false;
    }

    public bool DoesPlayerHaveBonker()
    {
        return playerHasBonker;
    }

    public void ToggleVisablity()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>();

        foreach (Renderer r in renderers)
        {
            r.enabled = !r.enabled;
        }
    }

    public void MakeVisable()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>();

        foreach (Renderer r in renderers)
        {
            r.enabled = true;
        }
    }

    public void MakeInvisable()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>();

        foreach (Renderer r in renderers)
        {
            r.enabled = false;
        }
    }

    public void Start()
    {
        GameObject messageObject = GameObject.FindWithTag("PlayerMessage");
        GameObject TempObject = GameObject.FindWithTag("TempMessage");
        player = GameObject.FindWithTag("Player");
        interact = player.GetComponent<PlayerInput>().actions.FindAction("Interact");

        if (interact == null)
        {
            Debug.LogError("Thermometer: No 'Interact' action found in PlayerInput.");
        }
        if (messageObject != null) interactPrompt = messageObject.GetComponent<TextMeshProUGUI>();
        if (TempObject != null) tempPrompt = TempObject.GetComponent<TextMeshProUGUI>();
        //tempPrompt.gameObject.SetActive(false);
    }

    private void FixedUpdate()
    {
        if (cooldownTime > 0)
        {
            cooldownTime -= Time.fixedDeltaTime;
            return;
        }
        if (interact.IsPressed()) OnInteract();
        if (playerHasBonker)
        {
            MakeInvisable();
        }
        if (!playerHasBonker && !DoesPlayerHaveOtherObjects())
        {
            //tempPrompt.gameObject.SetActive(false);
            MakeVisable();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (cooldownTime > 0) return;
        if (other.CompareTag("Player"))
        {
            player_detection = true;
            if (interactPrompt == null)
            {
                Debug.LogError("Bonker: No interact prompt found.");
                return;
            }
            interactPrompt.text = playerHasBonker ? "Press F to return BONKER" : "Press F to pickup BONKER";

        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            player_detection = false;
            if (interactPrompt != null)
            {
                interactPrompt.text = "";
            }

        }
    }

    private void OnInteract()
    {
        if (!player_detection) return;
        
        if (DoesPlayerHaveOtherObjects())
        {
            interactPrompt.text = "You can't pick up the BONKER while holding another object!";
            return;
        }
        Clock.instance.AdvanceTime();
        tempPrompt.text = "Select person to BONK";
        playerHasBonker = !playerHasBonker;
        interactPrompt.text = "BONK only infected passengers";
        cooldownTime = 1.0f;
        AudioManger.instance.Pickup();
    }
}
