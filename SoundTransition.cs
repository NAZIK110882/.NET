using UnityEngine;

public class SoundTransition : MonoBehaviour
{
    public AudioSource[] speakerSources;
    public AudioLowPassFilter[] lowPassFilters;
    public float transitionSpeed = 3f;

    // Зменшуємо значення тут (наприклад, 0.05 для туалету і 0.1 для залу)
    [Range(0, 1)] public float volumeInToilet = 0.05f;
    [Range(0, 1)] public float volumeInHall = 0.1f;

    private bool isInHall = false;

    void Start()
    {
        // Примусово оновлюємо значення при старті
        foreach (var source in speakerSources) source.volume = volumeInToilet;
    }

    void Update()
    {
        // Визначаємо цілі
        float targetFreq = isInHall ? 22000f : 400f;
        float targetVol = isInHall ? volumeInHall : volumeInToilet;

        for (int i = 0; i < speakerSources.Length; i++)
        {
            if (lowPassFilters[i] != null)
                lowPassFilters[i].cutoffFrequency = Mathf.Lerp(lowPassFilters[i].cutoffFrequency, targetFreq, Time.deltaTime * transitionSpeed);

            if (speakerSources[i] != null)
                speakerSources[i].volume = Mathf.Lerp(speakerSources[i].volume, targetVol, Time.deltaTime * transitionSpeed);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) isInHall = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) isInHall = false;
    }
}