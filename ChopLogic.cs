using UnityEngine;

public class ChopLogic : MonoBehaviour
{
    // Сюди в інспекторі перетягни свою ChopCamera
    public AudioSource chopAudio;

    // Ця функція з'явиться в списку івентів
    public void PlayScream()
    {
        if (chopAudio != null)
        {
            chopAudio.Play();
            Debug.Log("Звук крику відтворено!");
        }
        else
        {
            Debug.LogError("Помилка: Не призначено AudioSource у ChopLogic!");
        }
    }
}