using UnityEngine;

public class Flicker : MonoBehaviour
{
    Light testLight;
    public float minTime = 0.05f; 
    public float maxTime = 0.5f;  

    float timer;

    void Start()
    {
        testLight = GetComponent<Light>();
        timer = Random.Range(minTime, maxTime);
    }

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            testLight.enabled = !testLight.enabled; 
            timer = Random.Range(minTime, maxTime); 
        }
    }
}