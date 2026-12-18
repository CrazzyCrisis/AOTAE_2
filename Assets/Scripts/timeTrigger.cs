using UnityEngine;

[RequireComponent(typeof(Collider))]
public class timeTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Clock.instance.AdvanceTime();
        }
    }
}
