using UnityEngine;

public class TableCameraLook : MonoBehaviour
{
    public float sensitivity = 2f; // Чутливість
    public float limitX = 15f;    // Ліміт повороту вліво/вправо
    public float limitY = 10f;    // Ліміт повороту вгору/вниз

    private Quaternion startRotation;

    void Start()
    {
        // Запам'ятовуємо початковий поворот камери після анімації
        startRotation = transform.localRotation;
    }

    void Update()
    {
        // Отримуємо координати мишки на екрані (від -1 до 1)
        float mouseX = (Input.mousePosition.x / Screen.width) - 0.5f;
        float mouseY = (Input.mousePosition.y / Screen.height) - 0.5f;

        // Вираховуємо цільовий поворот
        Quaternion targetRotation = startRotation * Quaternion.Euler(-mouseY * limitY, mouseX * limitX, 0);

        // Плавно повертаємо камеру до цілі
        transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRotation, Time.deltaTime * sensitivity);
    }


}