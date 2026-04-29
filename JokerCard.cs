using UnityEngine;
using System.Collections.Generic; // Треба для списків

public class JokerCard : MonoBehaviour
{
    public string jokerName;
    // Статичний список, який зберігає всі підібрані карти між сценами або об'єктами
    public static List<string> inventory = new List<string>();

    public void Collect()
    {
        inventory.Add(jokerName); // Додаємо назву в "кишеню"
        Debug.Log("В інвентарі тепер: " + string.Join(", ", inventory));

        Destroy(gameObject);
    }
}