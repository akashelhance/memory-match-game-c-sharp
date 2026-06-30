using UnityEngine;

public class BellSound : MonoBehaviour
{
    public AudioSource audioSource;

    public void PlayBell()
    {
        // Slight random pitch for natural sound
        audioSource.pitch = Random.Range(0.95f, 1.05f);

        // Play bell sound
        audioSource.Play();
    }
}