
using UnityEngine;

public class AnnouncerAudio : MonoBehaviour
{
    [Header("Audio Source")]
    [SerializeField] private AudioSource audioSource;

    [Header("Announcement Clips")]
    public AudioClip countdownClip;
    public AudioClip obstacleHitClip;
    public AudioClip speedBoostClip;
    public AudioClip playerWinsClip;
    public AudioClip lowSpeedClip;
    public AudioClip nearObstacleClip;

    [Header("Low Speed Settings")]
    public float lowSpeedThreshold = 5.5f;
    public float lowSpeedDelay = 2f;
    public float rearmMargin = 1f;

    [Header("Nearby Obstacle Settings")]
    public float obstacleWarningDistance = 3f;

    private MainMovement movement;
    private bool lowSpeedAnnounced;
    private float lowSpeedTimer;
    private bool obstacleWasAhead;

    private void Awake()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        movement = GetComponent<MainMovement>();
    }

    private void Update()
    {
        if (movement == null)
            return;

        CheckLowSpeed();

        if (Time.timeScale > 0f)
            CheckNearbyObstacle();
    }

    private void PlayClip(AudioClip clip)
    {
        if (audioSource == null || clip == null)
            return;

        audioSource.PlayOneShot(clip);
    }

    public void PlayCountdown()
    {
        PlayClip(countdownClip);
    }

    public void PlayObstacleHit()
    {
        PlayClip(obstacleHitClip);
    }

    public void PlaySpeedBoost()
    {
        PlayClip(speedBoostClip);
    }

    public float PlayWin()
    {
        if (playerWinsClip == null)
            return 0f;

        PlayClip(playerWinsClip);
        return playerWinsClip.length;
    }

    private void CheckLowSpeed()
    {
        if (movement.IsSpinning)
        {
            lowSpeedTimer = 0f;
            return;
        }

        float speed = movement.CurrentMovementSpeed;

        // Rearm after the motorcycle speeds up.
        if (speed > lowSpeedThreshold + rearmMargin)
        {
            lowSpeedAnnounced = false;
            lowSpeedTimer = 0f;
            return;
        }

        // Only announce when moving, not when completely stopped.
        if (speed > 0.1f && speed <= lowSpeedThreshold)
        {
            if (!lowSpeedAnnounced)
            {
                lowSpeedTimer += Time.deltaTime;

                if (lowSpeedTimer >= lowSpeedDelay)
                {
                    PlayClip(lowSpeedClip);
                    lowSpeedAnnounced = true;
                    lowSpeedTimer = 0f;
                }
            }
        }
        else
        {
            lowSpeedTimer = 0f;
        }
    }

    private void CheckNearbyObstacle()
    {
        RaycastHit2D[] hits = Physics2D.RaycastAll(
            transform.position,
            Vector2.right,
            obstacleWarningDistance
        );

        bool obstacleFound = false;

        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider == null)
                continue;

            // Ignore the motorcycle and its child objects.
            if (hit.transform == transform ||
                hit.transform.IsChildOf(transform))
                continue;

            if (hit.collider.CompareTag("Obstacle"))
            {
                obstacleFound = true;
                break;
            }
        }

        // Play once when an obstacle first enters the detection range.
        if (obstacleFound && !obstacleWasAhead)
        {
            PlayClip(nearObstacleClip);
        }

        obstacleWasAhead = obstacleFound;
    }
}
