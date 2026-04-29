using UnityEngine;

public class SyncSpeakers : MonoBehaviour
{
    public AudioSource source1;
    public AudioSource source2;

    void Start()
    {
        source2.time = source1.time;
        source1.Play();
        source2.Play();
    }
}