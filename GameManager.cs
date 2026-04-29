using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Налаштування гравця")]
    [SerializeField] private int fingers = 5;
    [SerializeField] private int currentScore = 0; 

    [Header("Ефекти")]
    [SerializeField] private GameObject bloodPrefab;
    [SerializeField] private Transform spawnPoint;

    [Header("UI (Інтерфейс)")]
    [SerializeField] private TextMeshProUGUI scoreText; 

    void Start()
    {
        UpdateUI(); 
    }

    void Update()
    {

        if (Input.GetKeyDown(KeyCode.E))
        {
            TakeCard();
        }


        if (Input.GetKeyDown(KeyCode.Space))
        {
            LoseFinger();
        }
    }

    public void TakeCard()
    {
        if (fingers <= 0)
        {
            Debug.Log("Ти вже труп, карти тобі не допоможуть!");
            return;
        }

        int cardValue = Random.Range(2, 12);
        currentScore += cardValue;

        Debug.Log("Випала карта: " + cardValue + " | Всього очок: " + currentScore);

        if (currentScore > 21)
        {
            LoseFinger();
            currentScore = 0;
        }
        else if (currentScore == 21)
        {
            Debug.Log("БЛЕКДЖЕК!");
            currentScore = 0;
        }

        UpdateUI();
    }

    public void LoseFinger()
    {
        if (fingers > 0)
        {
            fingers--;
            Debug.Log("КРОВ! Пальців залишилось: " + fingers);

            GameObject blood = Instantiate(bloodPrefab, spawnPoint.position, Quaternion.identity);

      
            if (blood.GetComponent<ParticleSystem>() != null)
                blood.GetComponent<ParticleSystem>().Play();

            Destroy(blood, 2f);
            UpdateUI();
        }

        if (fingers <= 0)
        {
            Debug.Log("GAME OVER: Руки закінчилися!");
        }
    }

    void UpdateUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"ОЧКИ: {currentScore}\nПАЛЬЦІ: {fingers}";
        }
    }

}