using UnityEngine;

public class RaycastInteraction : MonoBehaviour
{
    public float interactDistance = 3f;
    public LayerMask interactLayer;
    public GameObject promptText; // Текст "E to Play"
    public GameObject crosshair;  // Твій приціл

    void Update()
    {
        RaycastHit hit;
        // Випускаємо промінь
        if (Physics.Raycast(transform.position, transform.forward, out hit, interactDistance, interactLayer))
        {
            // Шукаємо компоненти на об'єкті, в який влучили
            TableInteraction table = hit.collider.GetComponent<TableInteraction>();
            Door door = hit.collider.GetComponent<Door>();

            // Перевірка: чи сидимо ми вже?
            bool isSitting = table != null && table.isPlayerSitting;

            // Якщо це двері АБО стіл, за яким ми ще НЕ сидимо
            if (door != null || (table != null && !isSitting))
            {
                promptText.SetActive(true);

                if (Input.GetKeyDown(KeyCode.E))
                {
                    if (table != null)
                    {
                        table.ToggleGameMode();
                        // Коли сідаємо — вимикаємо приціл і підказку
                        if (crosshair != null) crosshair.SetActive(false);
                        promptText.SetActive(false);
                    }

                    if (door != null) door.ToggleDoor();
                }
            }
            else
            {
                // Ховаємо підказку, якщо ми вже сидимо або це не інтерактивний об'єкт
                promptText.SetActive(false);
            }
        }
        else
        {
            // Ховаємо підказку, якщо промінь нікуди не влучає
            if (promptText.activeSelf) promptText.SetActive(false);
        }
    }
}