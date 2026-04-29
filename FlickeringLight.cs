using UnityEngine;

public class FlickeringLight : MonoBehaviour
{
    private Light lightSource;
    public float minIntensity = 0.8f;
    public float maxIntensity = 1.2f;
    public float speed = 0.1f;

    void Start() { lightSource = GetComponent<Light>(); }

    void Update()
    {
        // Створює м'яке тремтіння світла
        lightSource.intensity = Mathf.Lerp(lightSource.intensity, Random.Range(minIntensity, maxIntensity), speed);
    }
}