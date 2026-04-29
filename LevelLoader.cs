using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class LevelLoader : MonoBehaviour
{
    public GameObject loadingScreen;
    public Image backgroundImage;
    public Sprite[] backgrounds;
    public Image loadingBarFill;
    public float timeToLoad = 14f;
    public float fadeDuration = 1f;

    [Header("Панелі")]
    public GameObject authPanel;
    public GameObject mainMenu; // Твоя головна панель

    public void LoadLevel(int sceneIndex)
    {
        StartCoroutine(LoadProcess(sceneIndex));
    }

    IEnumerator LoadProcess(int sceneIndex)
    {
        // 1. ПОВНЕ ОБНУЛЕННЯ ТА ВИМКНЕННЯ МЕНЮ
        if (authPanel != null) authPanel.SetActive(false);
        if (mainMenu != null) mainMenu.SetActive(false);

        // 2. ВМИКАЄМО ЕКРАН ЗАВАНТАЖЕННЯ ТА ЙОГО ЕЛЕМЕНТИ
        if (loadingScreen != null)
        {
            loadingScreen.SetActive(true);
            // Виводимо на передній план, щоб ніяка невидима фігня не перекривала
            loadingScreen.transform.SetAsLastSibling();
        }

        if (loadingBarFill != null)
        {
            loadingBarFill.gameObject.SetActive(true); // Примусово вмикаємо бар
            loadingBarFill.fillAmount = 0f;
        }

        if (backgroundImage != null)
        {
            backgroundImage.gameObject.SetActive(true); // Примусово вмикаємо фон
            backgroundImage.color = new Color(1, 1, 1, 0); // Починаємо з прозорого
        }

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneIndex);
        operation.allowSceneActivation = false;

        float timer = 0;

        // Перевірка на всякий випадок, щоб не було ділення на 0
        float timePerImage = (backgrounds.Length > 0) ? timeToLoad / backgrounds.Length : timeToLoad;

        for (int i = 0; i < backgrounds.Length; i++)
        {
            if (backgroundImage != null) backgroundImage.sprite = backgrounds[i];

            // FADE IN
            float fadeTimer = 0;
            while (fadeTimer < fadeDuration)
            {
                fadeTimer += Time.deltaTime;
                timer += Time.deltaTime;
                if (backgroundImage != null)
                    backgroundImage.color = new Color(1, 1, 1, Mathf.Clamp01(fadeTimer / fadeDuration));
                UpdateUI(timer);
                yield return null;
            }

            // WAIT
            float waitTime = timePerImage - (fadeDuration * 2);
            float waitTimer = 0;
            while (waitTimer < waitTime)
            {
                waitTimer += Time.deltaTime;
                timer += Time.deltaTime;
                UpdateUI(timer);
                yield return null;
            }

            // FADE OUT
            fadeTimer = 0;
            while (fadeTimer < fadeDuration)
            {
                fadeTimer += Time.deltaTime;
                timer += Time.deltaTime;
                if (backgroundImage != null)
                    backgroundImage.color = new Color(1, 1, 1, Mathf.Clamp01(1 - (fadeTimer / fadeDuration)));
                UpdateUI(timer);
                yield return null;
            }
        }

        // Довантажуємо хвіст часу, якщо картинки скінчилися раніше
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

    public void LoadAsGuest(int sceneIndex)
    {
        PlayerPrefs.SetString("Username", "Гість");
        PlayerPrefs.SetInt("IsGuest", 1);
        PlayerPrefs.Save();
        StartCoroutine(LoadProcess(sceneIndex));
    }

    public void LoadAsPlayer(int sceneIndex)
    {
        PlayerPrefs.SetString("Username", "Гравець");
        PlayerPrefs.SetInt("IsGuest", 0);
        PlayerPrefs.Save();
        StartCoroutine(LoadProcess(sceneIndex));
    }
}