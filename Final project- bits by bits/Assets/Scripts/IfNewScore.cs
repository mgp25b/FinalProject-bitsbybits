using UnityEngine;
using TMPro;
using System.Globalization;

public class IfNewScore : MonoBehaviour
{
    private const string FastestTimeKey = "FastestTime";

    private void Start()
    {
        if (!TimerScript.HasRun)
        {
            Debug.LogWarning("No timer run is available to compare against the fastest time.", this);
            return;
        }

        float lastRunTime = TimerScript.LastRunTime;
        float fastestTime = PlayerPrefs.GetFloat(FastestTimeKey, float.PositiveInfinity);
        bool isNewFastestTime = !float.IsNaN(lastRunTime) &&
                                lastRunTime >= 0f &&
                                lastRunTime < fastestTime;

        if (isNewFastestTime)
        {
            PlayerPrefs.SetFloat(FastestTimeKey, lastRunTime);
            PlayerPrefs.Save();
        }

        TMP_Text resultText = GetComponent<TMP_Text>();
        if (resultText == null)
        {
            Debug.LogWarning("IfNewScore needs a TMP text component on the same GameObject to show the result.", this);
            return;
        }

        string formattedTime = lastRunTime.ToString("F2", CultureInfo.InvariantCulture);
        resultText.text = isNewFastestTime
            ? "NEW BEST! " + formattedTime + "s"
            : "YOUR TIME: " + formattedTime + "s";
    }
}
