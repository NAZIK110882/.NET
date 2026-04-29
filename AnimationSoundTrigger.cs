using UnityEngine;

public class AnimationSoundTrigger : MonoBehaviour
{
    private AudioSource audioSource;

    void Start()
    {
        // Скрипт сам знайде звук на цьому ж об'єкті
        audioSource = GetComponent<AudioSource>();
    }

    // Цю функцію ми зараз прив'яжемо до моменту удару
    public void PlayScream()
    {
        if (audioSource != null)
        {
            audioSource.Play();
            Debug.Log("КРИК ВІДТВОРЕНО!");
        }
    }
}