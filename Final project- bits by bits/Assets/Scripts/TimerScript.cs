using UnityEngine;
using TMPro;

public class TimerScript : MonoBehaviour
{
    public float timer = 0f;
    public bool isRunning = false;
    public TextMeshProUGUI timerText;

    public static float LastRunTime { get; private set; }
    public static bool HasRun { get; private set; }

    void Start()
    {
        isRunning = true;
    }

    void Update()
    {
        if (isRunning)
        {
            timer += Time.deltaTime;
            LastRunTime = timer;

            if (timer > 0f)
            {
                HasRun = true;
            }
        }

        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(timer / 60f);
            int seconds = Mathf.FloorToInt(timer % 60f);
            timerText.text = $"{minutes:00}:{seconds:00}";
        }
    }

    public void StartTimer()
    {
        isRunning = true;
    }

    public void StopTimer()
    {
        isRunning = false;
        LastRunTime = timer;
        HasRun = true;
    }

    public void ResetTimer()
    {
        timer = 0f;
        isRunning = false;
        LastRunTime = 0f;
        HasRun = false;
    }
}