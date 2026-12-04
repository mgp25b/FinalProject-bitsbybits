
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class WinScript : MonoBehaviour
{
    private bool hasWon = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!CompareTag("Checkpoint") || hasWon)
            return;

        hasWon = true;
        StartCoroutine(PlayWinAnnouncement());
    }

    private IEnumerator PlayWinAnnouncement()
    {
        AnnouncerAudio announcer =
            FindFirstObjectByType<AnnouncerAudio>();

        if (announcer != null)
        {
            float clipDuration = announcer.PlayWin();

            if (clipDuration > 0f)
                yield return new WaitForSecondsRealtime(clipDuration);
        }

        SceneManager.LoadScene("WinScene");
    }
}
