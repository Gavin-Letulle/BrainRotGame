using UnityEngine;

public class FootstepSounds : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public AudioClip[] footstepClips;
    private float stepInterval = 0.4f;
    private AudioSource audioSource;
    private PlayerController player;
    private float stepTimer;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        player = GetComponent<PlayerController>();
    }

    void Update()
    {
        if (player.GetMovementVector().magnitude > 0.01f) //ChatGPT gave me this method to check if the player is moving
        {
            stepTimer -= Time.deltaTime;
            if (stepTimer <= 0f)
            {
                audioSource.clip = footstepClips[Random.Range(0, footstepClips.Length)];
                audioSource.Play();
                stepTimer = stepInterval;
            }
        }
        else
        {
            stepTimer = 0f;
        }
    }
}
