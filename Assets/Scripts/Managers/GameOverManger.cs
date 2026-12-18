using TMPro;
using UnityEngine;

public class GameOverManger : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        TextMeshProUGUI message = gameObject.GetComponent<TextMeshProUGUI>();
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        if (Clock.instance.TimeIsUp)
        {
            message.text = "You ran out of time!\n";
        }
        else
        {
            message.text = $"You had {Clock.instance.timeLimit - Clock.instance.currentTime} minutes left.\n";
        }

        if (PlayerControls.instance.innocentBonkCount > 0)
        {
            message.text += $"You bonked {PlayerControls.instance.innocentBonkCount} innocents passengers!\n";
        }

        if (PlayerControls.instance.infectedBonkCount == PlayerControls.instance.totalInfected)
        {
            message.text += $"You bonked all infected passengers!";
        }
        else
        {
            message.text += $"You bonked {PlayerControls.instance.infectedBonkCount} infected passengers, " +
                $"leaving {PlayerControls.instance.totalInfected - PlayerControls.instance.infectedBonkCount} left";
        }

        if (PlayerControls.instance.infectedBonkCount == PlayerControls.instance.totalInfected && PlayerControls.instance.innocentBonkCount == 0)
        {
            message.text += $" YOU WIN!";
        }
    }
}
