using UnityEngine;

public class DanceFloor : MonoBehaviour
{
    private Material mat;
    public float changeSpeed = 0.5f; 

    void Start()
    {
        
        mat = GetComponent<Renderer>().material;
         
        InvokeRepeating("ChangeColor", Random.Range(0f, 0.5f), changeSpeed);
    }

    void ChangeColor()
    {
        
        Color newColor = new Color(Random.value, Random.value, Random.value);
        mat.color = newColor;

        
        mat.SetColor("_EmissionColor", newColor * 0.5f);
        mat.EnableKeyword("_EMISSION");
    }
}