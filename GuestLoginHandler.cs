using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class GuestLoginHandler : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "MainGame";
    [SerializeField] private GameObject loadingPanel;

    [SerializeField] private RectTransform progressBarRect;

    public void StartGameAsGuest()
    {
        PlayerPrefs.SetString("PlayerName", "Гість");
        PlayerPrefs.SetInt("IsGuestSession", 1);
        StartCoroutine(LoadSceneAsync());
    }

    IEnumerator LoadSceneAsync()
    {
        if (loadingPanel != null) loadingPanel.SetActive(true);

        AsyncOperation operation = SceneManager.LoadSceneAsync(gameSceneName);

        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / 0.9f);

            if (progressBarRect != null)
            {
                progressBarRect.localScale = new Vector3(progress, 1, 1);
            }

            yield return null;
        }
    }
}