using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class AccountSystem : MonoBehaviour
{
    [Header("Контейнери (Твої пусті об'єкти)")]
    public GameObject mainMenuContainer;
    public GameObject authContainer;

    [Header("UI Елементи")]
    public TMP_InputField loginField;
    public TMP_InputField passwordField;
    public TextMeshProUGUI headerText;

    [Header("Кнопки")]
    public Button startGameButton;

    private string currentUser = "";
    private bool isLoginMode = true;

    void Start()
    {
        if (mainMenuContainer != null && authContainer != null)
        {
            mainMenuContainer.SetActive(true);
            authContainer.SetActive(false);
        }
        if (startGameButton != null) startGameButton.interactable = true;
    }

    public void PlayAsGuest()
    {
        currentUser = "Guest";
        authContainer.SetActive(false);
        mainMenuContainer.SetActive(true);
        Debug.Log("Граємо як гість");
    }

    // --- МЕТОДИ ПЕРЕКЛЮЧЕННЯ ПАНЕЛЕЙ ---

    public void OpenLoginPanel()
    {
        isLoginMode = true;
        if (headerText != null) headerText.text = "LOGIN";
        mainMenuContainer.SetActive(false);
        authContainer.SetActive(true);     

        Debug.Log("Меню сховано, панель авторизації відкрито");
    }

    public void OpenRegisterPanel()
    {
        isLoginMode = false;
        if (headerText != null) headerText.text = "REGISTER";
        mainMenuContainer.SetActive(false);
        authContainer.SetActive(true);
    }

    // НОВИЙ МЕТОД ДЛЯ КНОПКИ НАЗАД
    public void CloseAuthPanel()
    {
        authContainer.SetActive(false);     // Ховаємо панель вводу
        mainMenuContainer.SetActive(true);  // Показуємо головне меню

        // Очищуємо поля, щоб дані не залишалися при наступному відкритті
        if (loginField != null) loginField.text = "";
        if (passwordField.text != null) passwordField.text = "";

        Debug.Log("Повернення в головне меню");
    }

    // --- ЛОГІКА ВХОДУ ТА РЕЄСТРАЦІЇ ---

    public void OnClickEnter()
    {
        string u = loginField.text.Trim();
        string p = passwordField.text.Trim();
        if (string.IsNullOrEmpty(u) || string.IsNullOrEmpty(p)) return;

        if (isLoginMode) StartCoroutine(LoginRequest(u, p));
        else StartCoroutine(RegisterRequest(u, p));
    }

    IEnumerator RegisterRequest(string user, string pass)
    {
        WWWForm form = new WWWForm();
        form.AddField("login", user);
        form.AddField("password", pass);
        using (UnityWebRequest www = UnityWebRequest.Post("http://localhost/dirty21/register.php", form))
        {
            yield return www.SendWebRequest();
            if (www.downloadHandler.text.Trim() == "Success") StartCoroutine(LoginRequest(user, pass));
        }
    }

    IEnumerator LoginRequest(string user, string pass)
    {
        WWWForm form = new WWWForm();
        form.AddField("login", user);
        form.AddField("password", pass);
        using (UnityWebRequest www = UnityWebRequest.Post("http://localhost/dirty21/login.php", form))
        {
            yield return www.SendWebRequest();
            string response = www.downloadHandler.text.Trim();

            if (response != "Wrong Password" && response != "User Not Found")
            {
                currentUser = user;
                authContainer.SetActive(false);
                mainMenuContainer.SetActive(true);
                if (startGameButton != null) startGameButton.interactable = true;
            }
        }
    }
}