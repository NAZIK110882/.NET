using UnityEngine;

public class GameStarter : MonoBehaviour
{
    public GameObject playerRoot;
    public GameObject cutsceneHolder;
    private float startTime;

    void Start()
    {
        startTime = Time.time;
    }

    public void SwitchToGame()
    {
        if (Time.time - startTime < 0.5f) return;

        if (playerRoot != null) playerRoot.SetActive(true);
        if (cutsceneHolder != null)
        {
            cutsceneHolder.SetActive(false);
        }
        Debug.Log("ÃÐÀ ÏÎ×ÀËÀÑß!");
    }
}