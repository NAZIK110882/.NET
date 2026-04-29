using UnityEngine;

public class DiscoLightColor : MonoBehaviour
{
    private Light lightSource;
    public float speed = 1.0f;

    void Start()
    {
        lightSource = GetComponent<Light>();
    }

    void Update()
    {       
        lightSource.color = Color.HSVToRGB(Mathf.PingPong(Time.time * speed, 1f), 1f, 1f);
    }
}