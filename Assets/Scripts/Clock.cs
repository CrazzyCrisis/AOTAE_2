using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Clock : MonoBehaviour
{
    public static Clock instance;

    // Time is in Minutes between 0 - 1439
    public int currentTime = 500;
    public int allotedTime = 60;
    public int timeLimit;
    public int Hour { get; private set; }
    public int Minute { get; private set; }
    public int LimitHour { get; private set; }
    public int LimitMinute { get; private set; }
    public bool TimeIsUp = false;

    private TextMeshProUGUI clockDisplay;

    private void Awake()
    {
        instance = this;
        

    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }

    void Start()
    {
        timeLimit = currentTime + allotedTime;
        UpdateClock();
    }

    public void DontDeleteClock()
    {
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        if (TimeIsUp) return;
        if (currentTime >= timeLimit)
        {
            DontDeleteClock();
            PlayerControls.instance.DontDeletePlayer();
            TimeIsUp = true;
            SceneManager.LoadScene("GameOver");
        }
    }

    private void UpdateClock()
    {
        ClampTime();
        SetHourMin();
        clockDisplay = GetComponent<TextMeshProUGUI>();
        clockDisplay.text = $"{Hour.ToString("00")}:{Minute.ToString("00")}\n{LimitHour.ToString("00")}:{LimitMinute.ToString("00")}";
    }

    private void ClampTime()
    {
        if (currentTime >= 1440) { currentTime = 0; }
        if (currentTime < 0) { currentTime = 0; }
        if (timeLimit >= 1440) { timeLimit = 1440; }
        if (timeLimit < 0) { timeLimit = 0; }
    }

    private void SetHour()
    {
        float temp;
        temp = currentTime / 60;
        Hour = Mathf.FloorToInt(temp);
        temp = timeLimit / 60;
        LimitHour = Mathf.FloorToInt(temp);
    }

    private void SetMin()
    {
        float temp;
        temp = currentTime;
        while (temp > 60) { temp -= 60; }
        if (temp >= 60) { temp = 0; }
        Minute = (int)temp;

        temp = timeLimit;
        while (temp > 60) { temp -= 60; }
        if (temp >= 60) { temp = 0; }
        LimitMinute = (int)temp;
    }

    private void SetHourMin()
    {
        SetHour();
        SetMin();
    }

    public void AdvanceTime()
    {
        currentTime += 1;
        UpdateClock();
    }
}
