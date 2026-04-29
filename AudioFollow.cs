using UnityEngine;

public class AudioFollow : MonoBehaviour
{
    void Update()
    {
        Camera activeCam = Camera.main;

        if (activeCam != null)
        {
            transform.position = activeCam.transform.position;
            transform.rotation = activeCam.transform.rotation;
        }
    }
}