using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using Yarn;
using Yarn.Unity;

[RequireComponent(typeof(NPCSystem))]
public class Interactable : MonoBehaviour
{
    private bool inRangeToInteract = false;
    private bool player_detection = false;
    private InputAction interact;
    private TextMeshProUGUI interactPrompt;
    public string[] dialogues;
    [SerializeField] private int dialogueState = 0;
    DialogueRunner dialogueRunner;
    NPCSystem npcSystem;

    public GameObject james;

    public void Start()
    {
        gameObject.name = NameGenerator.instance.GetRandomName();
        npcSystem = GetComponent<NPCSystem>();
        GameObject messageObject = GameObject.FindWithTag("PlayerMessage");
        GameObject player = GameObject.FindWithTag("Player");
        interact = player.GetComponent<PlayerInput>().actions.FindAction("Interact");

        //DialogueRunner dialogueRunner = FindAnyObjectByType<DialogueRunner>();

        if (messageObject != null) interactPrompt = messageObject.GetComponent<TextMeshProUGUI>();
        if (gameObject.name == "James")
        {
            GameObject newChild = Instantiate(james, transform.position, Quaternion.identity);
            newChild.transform.SetParent(gameObject.transform);
            newChild.transform.localRotation = Quaternion.identity;
            newChild.transform.localRotation = Quaternion.Euler(90, 0, -105);
            newChild.transform.localScale = new Vector3(3f, 3f, 1.5f);
            newChild.transform.localPosition = new Vector3(0f, -1.07f, 0f);

            gameObject.GetComponent<MeshRenderer>().enabled = false;
        }

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            player_detection = true;
            inRangeToInteract = true;
            if (interactPrompt != null)
            {
                Bonker bonkerObject = GameObject.FindAnyObjectByType<Bonker>();
                Thermometer thermoObject = GameObject.FindAnyObjectByType<Thermometer>();

                if (bonkerObject.DoesPlayerHaveBonker())
                {
                    interactPrompt.text = $"Press F to BONK {gameObject.name}";
                }
                else if (thermoObject.DoesPlayerHaveThermo())
                {
                    interactPrompt.text = $"Press F to check {gameObject.name}'s temperature";
                }
                else
                {
                    interactPrompt.text = $"Press F to talk to {gameObject.name}";
                }
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            player_detection = false;
            inRangeToInteract = false;
            if (interactPrompt != null)
            {
                interactPrompt.text = "";
            }
        }
    }

    private void Update()
    {
        if (player_detection && interact.WasPerformedThisFrame()) OnInteract();
    }

    private bool DoesPlayerHaveBonker()
    {
        Bonker bonkerObject = GameObject.FindAnyObjectByType<Bonker>();
        if (bonkerObject.DoesPlayerHaveBonker()) return true;

        return false;
    }

    private void OnInteract()
    {
        if (!inRangeToInteract) return;
        if (DoesPlayerHaveBonker()) return;

        Thermometer thermo = FindAnyObjectByType<Thermometer>();
        if (thermo.DoesPlayerHaveThermo())
        {
            thermo.SetTemperature(npcSystem.Temperature);
            Clock.instance.AdvanceTime();
            AudioManger.instance.TakeTemp();
            return;
        }


        if (dialogueRunner == null)
        {
            dialogueRunner = FindAnyObjectByType<DialogueRunner>();
            dialogueRunner.Stop();
            if (dialogueRunner == null)
            {
                return;
            }
        }

        if (dialogueRunner.IsDialogueRunning)
        {
            return;
        }

        Clock.instance.AdvanceTime();
        var storage = dialogueRunner.VariableStorage;
        storage.SetValue("$NPC", gameObject.name);
        storage.SetValue("$Chance", Random.Range(0, 20));
        dialogueRunner.RunDialogue("Intro");
    }
}