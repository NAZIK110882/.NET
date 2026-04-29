using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class AuthManager : MonoBehaviour
{
    string url = "http://localhost/dirty21/register.php";

    public void RegisterUser(string login, string pass)
    {
        StartCoroutine(PostRegister(login, pass));
    }

    IEnumerator PostRegister(string login, string pass)
    {
        WWWForm form = new WWWForm();
        form.AddField("login", login);
        form.AddField("password", pass);

        using (UnityWebRequest www = UnityWebRequest.Post(url, form))
        {
            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("Відповідь: " + www.downloadHandler.text);
            }
            else
            {
                Debug.Log("Помилка: " + www.error);
            }
        }
    }
}