using UnityEngine;
using System.Collections.Generic;

public class JokerManager : MonoBehaviour
{
    public static JokerManager instance;

    // Список знайдених джокерів
    public List<string> collectedJokers = new List<string>();

    void Awake()
    {
        instance = this;
    }

    public void AddJoker(string type)
    {
        collectedJokers.Add(type);
    }

    public void ActivateJokersInGame()
    {
        foreach (string joker in collectedJokers)
        {
            Debug.Log("Активуємо в грі знайдений джокер: " + joker);
        }
    }
}