using UnityEngine;
using UnityEngine.UI; // Обов'язково для роботи з картинками

public class CrosshairController : MonoBehaviour
{
    [Header("Налаштування прицілу")]
    public Image crosshairImage;    
    public Sprite dotSprite;        
    public Sprite handSprite;       

    [Header("Параметри")]
    public float rayDistance = 3f;  

    void Update()
    {
        
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        
        if (Physics.Raycast(ray, out hit, rayDistance))
        {
            
            if (hit.collider.CompareTag("Door"))
            {
                SetHand(); 
            }
            else
            {
                SetDot();  
            }
        }
        else
        {
            SetDot(); 
        }
    }

    void SetHand()
    {
        crosshairImage.sprite = handSprite;
        crosshairImage.rectTransform.sizeDelta = new Vector2(40, 40); 
    }

    void SetDot()
    {
        crosshairImage.sprite = dotSprite;
        crosshairImage.rectTransform.sizeDelta = new Vector2(10, 10); 
    }
}