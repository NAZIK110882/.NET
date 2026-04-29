using UnityEngine;

public class TableManager : MonoBehaviour
{
    [Header("Фізичні карти на столі")]
    public GameObject tableHealCard;
    public GameObject tableExtraCard;
    public GameObject tablePeekCard;

    // Викликай це, коли камера перемикається на стіл
    public void PrepareGame()
    {
        // Перевіряємо наш список підібраних карт
        if (JokerCard.inventory.Contains("Heal"))
        {
            tableHealCard.SetActive(true);
            Debug.Log("Карта Heal з'явилася на столі");
        }

        if (JokerCard.inventory.Contains("ExtraCard"))
        {
            tableExtraCard.SetActive(true);
        }

        if (JokerCard.inventory.Contains("Peek"))
        {
            tablePeekCard.SetActive(true);
        }
    }
}