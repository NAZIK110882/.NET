using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections; // Додав для роботи корутин

public class MenuControl : MonoBehaviour
{
    [Header("Панелі Меню")]
    public GameObject mainMenu;
    public GameObject settingsMenu;

    [Header("Налаштування Завантаження")]
    public GameObject loadingScreen;
    public Image backgroundImage;
    public Sprite[] backgrounds;
    public Image loadingBarFill;
    public float timeToLoad = 5f;
    public float fadeDuration = 1f;

    // --- МЕТОДИ КНОПОК ---

    public void Play()
    {
        // Тепер Старт робить те саме, що і Гість
        StartCoroutine(LoadProcess(1));
    }

    public void PlayAsGuest()
    {
        PlayerPrefs.SetString("Username", "Гість");
        PlayerPrefs.SetInt("IsGuest", 1);
        PlayerPrefs.Save();
        StartCoroutine(LoadProcess(1));
    }

    // --- ЛОГІКА ЗАВАНТАЖЕННЯ (твоя ідеальна версія) ---

    IEnumerator LoadProcess(int sceneIndex)
    {
        if (mainMenu != null) mainMenu.SetActive(false);
        if (loadingScreen != null) loadingScreen.SetActive(true);
        if (loadingBarFill != null) loadingBarFill.fillAmount = 0f;

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneIndex);
        operation.allowSceneActivation = false;

        float timer = 0;
        float timePerImage = timeToLoad / backgrounds.Length;

        for (int i = 0; i < backgrounds.Length; i++)
        {
            if (backgroundImage != null) backgroundImage.sprite = backgrounds[i];

            // Fade In
            float fadeTimer = 0;
            while (fadeTimer < fadeDuration)
            {
                fadeTimer += Time.deltaTime;
                timer += Time.deltaTime;
                if (backgroundImage != null)
                    backgroundImage.color = new Color(1, 1, 1, fadeTimer / fadeDuration);
                UpdateUI(timer);
                yield return null;
            }

            // Wait
            float waitTime = timePerImage - (fadeDuration * 2);
            float waitTimer = 0;
            while (waitTimer < waitTime)
            {
                waitTimer += Time.deltaTime;
                timer += Time.deltaTime;
                UpdateUI(timer);
                yield return null;
            }

            // Fade Out
            fadeTimer = 0;
            while (fadeTimer < fadeDuration)
            {
                fadeTimer += Time.deltaTime;
                timer += Time.deltaTime;
                if (backgroundImage != null)
                    backgroundImage.color = new Color(1, 1, 1, 1 - (fadeTimer / fadeDuration));
                UpdateUI(timer);
                yield return null;
            }
        }

        while (timer < timeToLoad)
        {
            timer += Time.deltaTime;
            UpdateUI(timer);
            yield return null;
        }

        operation.allowSceneActivation = true;
    }

    void UpdateUI(float currentTimer)
    {
        if (loadingBarFill != null)
        {
            loadingBarFill.fillAmount = Mathf.Clamp01(currentTimer / timeToLoad);
        }
    }

    // --- ІНШІ МЕТОДИ ---

    public void ShowSettings()
    {
        mainMenu.SetActive(false);
        settingsMenu.SetActive(true);
    }

    public void ShowMainMenu()
    {
        settingsMenu.SetActive(false);
        mainMenu.SetActive(true);
    }

    public void Exit()
    {
        Debug.Log("Вихід...");
        Application.Quit();
    }

    public void SetVolume(float volume)
    {
        AudioListener.volume = volume;
    }

    public void SetQuality(int qualityIndex)
    {
        QualitySettings.SetQualityLevel(qualityIndex);
    }
}   