using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using Yarn.Unity;
using Unity.VisualScripting;

[RequireComponent(typeof(Renderer))]
public class NPCSystem : MonoBehaviour
{
    private Renderer rend;
    public Material NotInfectedMat;
    public Material InfectedMat;
    public Material CuredMat;
    public float Temperature;

    public int InfectionLvl = 0;

    

    public enum BadTeethStates
    {
        Normal,
        Dirty,
        Missing,
        Infected,
        Demon
    }
    public BadTeethStates BadTeeth;

    void Start()
    {
        rend = GetComponent<Renderer>();
        int count = System.Enum.GetValues(typeof(BadTeethStates)).Length;
        BadTeeth = (BadTeethStates)Random.Range(0, count);
        Temperature = Random.Range(97.0f, 104.0f);
        ReassignInfection();

        if (IsInfected()) PlayerControls.instance.totalInfected++;
    }

    void ReassignInfection()
    {
        if (Temperature >= 101.0f) InfectionLvl++;
        //if (BadTeeth == BadTeethStates.Demon || BadTeeth == BadTeethStates.Infected) InfectionLvl++;
        CheckInfectionTexture();
    }

    void CheckInfectionTexture()
    {
        if (InfectionLvl >= 1) rend.material = NotInfectedMat;
        if (InfectionLvl == 0) rend.material = NotInfectedMat;
        if (InfectionLvl == -1) rend.material = NotInfectedMat;
    }

    public bool IsInfected()
    {
        if (InfectionLvl >= 1) return true;

        return false;
    }


    void FixedUpdate()
    {
        ReassignInfection();
        CheckInfectionTexture();
    }
}
