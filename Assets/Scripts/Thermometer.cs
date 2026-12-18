using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using Yarn.Unity;

public class Thermometer : MonoBehaviour
{
    private bool player_detection = false;
    private InputAction interact;
    private TextMeshProUGUI interactPrompt;
    private TextMeshProUGUI tempPrompt;
    private bool playerHasThermo = false; 
    public float Temperature = 0.0f;
    private float cooldownTime; // for use between interactions


    public bool DoesPlayerHaveOtherObjects()
    {
        Bonker bonker = GameObject.FindAnyObjectByType<Bonker>();

        if (bonker.DoesPlayerHaveBonker()) return true;

        return false;
    }

    public bool DoesPlayerHaveThermo()
    {
        return playerHasThermo;
    }

    public void SetTemperature(float temp)
    {
        Temperature = temp;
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
        GameObject player = GameObject.FindWithTag("Player");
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
        if (playerHasThermo)
        {
            //tempPrompt.gameObject.SetActive(true);
            tempPrompt.text = "Temperature: " + Temperature.ToString("F1") + "°F";
            MakeInvisable();
        }
        if (!playerHasThermo && !DoesPlayerHaveOtherObjects())
        {
            //tempPrompt.gameObject.SetActive(false);
            tempPrompt.text = "";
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
                Debug.LogError("Thermometer: No interact prompt found.");
                return;
            }
            interactPrompt.text = playerHasThermo ? "Infected passengers have a temperature at or above 101.0 °F. \nPress F to return thermometer" : "Press F to pickup thermometer";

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
            interactPrompt.text = "You can't pick up the thermometer while holding another object!";
            return;
        }
        Clock.instance.AdvanceTime();
        playerHasThermo = !playerHasThermo;
        interactPrompt.text = "Infected passengers have a temperature at or above 101.0 °F.";
        cooldownTime = 1.0f;
        AudioManger.instance.Pickup();
    }
}
