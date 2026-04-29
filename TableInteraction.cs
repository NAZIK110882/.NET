using UnityEngine;

public class TableInteraction : MonoBehaviour
{
    [Header("Камери та об'єкти")]
    public Camera mainCamera;
    public Camera tableCamera;
    public GameObject cameraHolder; // Перетягни сюди TableCameraHolder
    public GameObject player;
    public GameObject playerVisual;
    public Animator cameraAnimator;
    public GameObject crosshair;

    [Header("Налаштування")]
    public bool isPlayerSitting = false;
    private bool isGaming = false;
    public float animationDelay = 1.5f; // Час до ввімкнення озирання

    void Start()
    {
        if (tableCamera != null) tableCamera.enabled = false;
    }

    public void ToggleGameMode()
    {
        // Якщо ми вже сіли, не спрацьовувати вдруге
        if (isGaming) return;

        isGaming = true;
        isPlayerSitting = true;

        // Вмикаємо ігрову камеру
        if (tableCamera != null) tableCamera.enabled = true;
        if (mainCamera != null) mainCamera.enabled = false;

        // Ховаємо тіло гравця та вимикаємо його пересування
        if (playerVisual != null) playerVisual.SetActive(false);
        if (player != null) player.SetActive(false);
        if (crosshair != null) crosshair.SetActive(false);

        // Запускаємо анімацію на Holder
        if (cameraAnimator != null)
        {
            cameraAnimator.Play("SitDown", 0, 0f);

            // Вмикаємо скрипт озирання через затримку
            Invoke("EnableCameraLook", animationDelay);
        }

        // Визволяємо курсор
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

    }

    void EnableCameraLook()
    {
        if (tableCamera != null)
        {
            var lookScript = tableCamera.GetComponent<TableCameraLook>();
            if (lookScript != null) lookScript.enabled = true;
        }
    }
}