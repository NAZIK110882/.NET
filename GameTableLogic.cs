using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameTableLogic : MonoBehaviour
{
    public GameObject cardPrefab;
    public Transform playerCardPoint;
    public Transform dealerCardPoint;
    public TableInteraction table;
    public LayerMask buttonLayer;
    public Transform deckPos;
    public float flySpeed = 5f;

    [Header("Cameras & Animation")]
    public GameObject tableCamera;
    public GameObject chopCamera;
    public Animator playerAnimator;

    [Header("Joker Cards on Table (Physic Objects)")]
    public GameObject tableHealCard;
    public GameObject tableExtraCard;
    public GameObject tablePeekCard;
    
    [Header("Player Monitor")]
    public TMP_Text playerSumText;
    public Image[] playerHearts;

    [Header("Dealer Monitor")]
    public TMP_Text dealerSumText;
    public Image[] dealerHearts;
    
    [Header("Final Win Settings")]          
    public CanvasGroup winPanelCanvasGroup;
    public AudioSource finalWinAudioSource;
    public AudioClip winSound;

    [Header("Game Over Settings")]
    public CanvasGroup losePanelCanvasGroup; 
    public AudioSource loseAudioSource;
    public AudioClip loseSound;

    public int playerSum = 0;
    public int dealerSum = 0;

    private int playerCardsCount = 0;
    private int dealerCardsCount = 0;
    private bool isDealerTurn = false;
    public GameObject[] fingers;
    private int lostFingersCount = 0;
    public GameObject bloodPrefab;
    public Transform peekShowPoint;
    private bool jokersChecked = false;
    private int nextCardValue = -1;
    private string nextCardSuit = "";
    public GameObject gameOverPanel;
    public GameObject winPanel;
    private int dealerLostPoints = 0;

    private List<GameObject> spawnedCards = new List<GameObject>();

    void Awake()
    {
        if (tableCamera != null) tableCamera.SetActive(true);
        if (chopCamera != null) chopCamera.SetActive(false);
        ActivateJokers();
    }

    public void ActivateJokers()
    {
        if (JokerCard.inventory.Contains("Heal") && tableHealCard != null)
            tableHealCard.SetActive(true);

        if (JokerCard.inventory.Contains("ExtraCard") && tableExtraCard != null)
            tableExtraCard.SetActive(true);

        if (JokerCard.inventory.Contains("Peek") && tablePeekCard != null)
            tablePeekCard.SetActive(true);
    }

    void Update()
    {
        if (table != null && table.isPlayerSitting)
        {
            if (!jokersChecked)
            {
                ActivateJokers();
                jokersChecked = true;
            }

            if (!isDealerTurn && Input.GetMouseButtonDown(0)) HandleClick();
        }
    }

    void HandleClick()
    {
        if (tableCamera == null) return;

        Camera cam = tableCamera.GetComponent<Camera>();
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 10f, buttonLayer))
        {
            Debug.Log("Ми влучили в: " + hit.collider.name);

            if (hit.collider.name == "HitButton")
            {
                TakeCard();
            }
            else if (hit.collider.name == "StandButton")
            {
                StartCoroutine(DealerRoutine());
            }

            else if (hit.collider.name == "tableHealCard")
            {
                UseHeal();
            }
            else if (hit.collider.name == "tableExtraCard")
            {
                UseExtraCard();
            }
            else if (hit.collider.name == "tablePeekCard")
            {
                UsePeek();
            }
        }
    }


    void UseHeal()
    {
        if (lostFingersCount > 0)
        {
            lostFingersCount--;
            fingers[lostFingersCount].transform.localScale = Vector3.one;

            UpdateMonitorUI();

            tableHealCard.SetActive(false);
            JokerCard.inventory.Remove("Heal");
        }
         
    }

    void UseExtraCard()
    {
        Debug.Log("Джокер: Безпечна карта!");
        int cardValue = Random.Range(2, 12);
        string suit = suits[Random.Range(0, suits.Length)];

        if (playerSum + cardValue > 21)
        {
            Debug.Log("Джокер врятував від перебору!");
        }
        else
        {
            playerSum += cardValue;
            SpawnCard(playerCardPoint, cardValue, playerCardsCount, suit);
            playerCardsCount++;
        }
        tableExtraCard.SetActive(false);
        JokerCard.inventory.Remove("ExtraCard");
    }

    void UsePeek()
    {
        if (nextCardValue == -1)
        {
            StartCoroutine(PeekRoutine());
        }
    }

    IEnumerator PeekRoutine()
    {
        Debug.Log("Підглядаємо наступну карту...");
        nextCardValue = Random.Range(2, 12);
        nextCardSuit = suits[Random.Range(0, suits.Length)];


        GameObject peekCard = Instantiate(cardPrefab, deckPos.position, deckPos.rotation);
        Card cardScript = peekCard.GetComponent<Card>();
        if (cardScript != null) cardScript.Init(nextCardValue, nextCardSuit);
        yield return StartCoroutine(MoveToTarget(peekCard.transform, peekShowPoint.position, peekShowPoint.rotation));
        yield return new WaitForSeconds(5f);
        yield return StartCoroutine(MoveToTarget(peekCard.transform, deckPos.position, deckPos.rotation));
        Destroy(peekCard);

        if (tablePeekCard != null) tablePeekCard.SetActive(false); 
        JokerCard.inventory.Remove("Peek");

        Debug.Log("Карта майбутнього зафіксована: " + nextCardValue + " " + nextCardSuit);
    }


    void TakeCard()
    {
        int cardValue;
        string suit;

        if (nextCardValue != -1)
        {
            cardValue = nextCardValue;
            suit = nextCardSuit;
            nextCardValue = -1;
            nextCardSuit = "";
        }
        else
        {
            cardValue = Random.Range(2, 12);
            suit = suits[Random.Range(0, suits.Length)];
        }

        playerSum += cardValue;
        UpdateMonitorUI();
        SpawnCard(playerCardPoint, cardValue, playerCardsCount, suit);
        playerCardsCount++;

        if (playerSum > 21)
        {
            StartCoroutine(ChopFingerRoutine());
        }
    }

    IEnumerator DealerRoutine()
    {
        isDealerTurn = true;
        UpdateMonitorUI();
        while (dealerSum < 17)
        {
            yield return new WaitForSeconds(0.8f);
            int cardValue = Random.Range(2, 12);
            string dealerSuit = suits[Random.Range(0, suits.Length)];

            dealerSum += cardValue;
            UpdateMonitorUI();
            SpawnCard(dealerCardPoint, cardValue, dealerCardsCount, dealerSuit);
            dealerCardsCount++;
        }

        CheckWinner();
    }

    private string[] suits = { "♠", "♣", "♥", "♦" };

    void SpawnCard(Transform targetPoint, int value, int count, string suit)
    {
        GameObject newCard = Instantiate(cardPrefab, deckPos.position, deckPos.rotation);
        spawnedCards.Add(newCard);

        Card cardScript = newCard.GetComponent<Card>();
        if (cardScript != null) cardScript.Init(value, suit);

        Vector3 finalPosition = targetPoint.position + (targetPoint.right * (count * 0.15f));
        StartCoroutine(MoveToTarget(newCard.transform, finalPosition, targetPoint.rotation));
    }

    IEnumerator MoveToTarget(Transform card, Vector3 targetPos, Quaternion targetRot)
    {
        float time = 0, duration = 0.5f;
        Vector3 startPos = card.position;
        Quaternion startRot = card.rotation;
        while (time < duration)
        {
            card.position = Vector3.Lerp(startPos, targetPos, time / duration);
            card.rotation = Quaternion.Lerp(startRot, targetRot, time / duration);
            time += Time.deltaTime;
            yield return null;
        }
        card.position = targetPos;
        card.rotation = targetRot;
    }

    void CheckWinner()
    {
        if (dealerSum > 21 || playerSum > dealerSum)
        {
            dealerLostPoints++;
            UpdateMonitorUI();
            Debug.Log("Дилер програв! Бали: " + dealerLostPoints);

            if (dealerLostPoints >= 5)
            {
                StartCoroutine(WinGameRoutine());
            }
            else
            {
                StartCoroutine(ResetGameAfterDelay(3f));
            }
        }
        else if (dealerSum > playerSum || playerSum > 21)
        {
            StartCoroutine(ChopFingerRoutine());
        }
        else 
        {
            StartCoroutine(ResetGameAfterDelay(3f));
        }
    }

    IEnumerator WinGameRoutine()
    {
        yield return new WaitForSeconds(2.0f);

        if (finalWinAudioSource != null && winSound != null)
        {
            finalWinAudioSource.PlayOneShot(winSound);
        }

        if (winPanel != null)
        {
            winPanel.SetActive(true);
            CanvasGroup cg = winPanel.GetComponent<CanvasGroup>();
            if (cg != null)
            {
                cg.alpha = 0;
                float duration = 1.5f;
                float currentTime = 0;

                while (currentTime < duration)
                {
                    currentTime += Time.deltaTime;
                    cg.alpha = Mathf.Lerp(0, 1, currentTime / duration);
                    yield return null;
                }
                cg.alpha = 1;
            }
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void GameOver(string reason)
    {
        Debug.Log("Гра закінчена: " + reason);
        isDealerTurn = true;
        StartCoroutine(LoseRoutine());
    }

    IEnumerator LoseRoutine()
    {
        yield return new WaitForSeconds(1.0f);

        if (loseAudioSource != null && loseSound != null)
        {
            loseAudioSource.PlayOneShot(loseSound);
        }

        if (losePanelCanvasGroup != null)
        {
            losePanelCanvasGroup.gameObject.SetActive(true);
            losePanelCanvasGroup.alpha = 0;

            float duration = 1.5f;
            float currentTime = 0;
            while (currentTime < duration)
            {
                currentTime += Time.deltaTime;
                losePanelCanvasGroup.alpha = Mathf.Lerp(0, 1, currentTime / duration);
                yield return null;
            }
            losePanelCanvasGroup.alpha = 1;
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void ClearTableNow()
    {
        foreach (GameObject card in spawnedCards) if (card != null) Destroy(card);
        spawnedCards.Clear();
        playerSum = dealerSum = playerCardsCount = dealerCardsCount = 0;
        isDealerTurn = false;
    }

    IEnumerator ResetGameAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        ClearTableNow();
    }

    IEnumerator ChopFingerRoutine()
    {
        ClearTableNow();
        tableCamera.SetActive(false);
        chopCamera.SetActive(true);

        if (playerAnimator != null) playerAnimator.SetTrigger("ChopTrigger");

        yield return new WaitForSeconds(6f);

        if (fingers != null && lostFingersCount < fingers.Length)
        {
            Transform fingerTransform = fingers[lostFingersCount].transform;
            if (bloodPrefab != null)
            {
                GameObject blood = Instantiate(bloodPrefab, fingerTransform.position, Quaternion.identity);
                Destroy(blood, 3f);
            }

            fingerTransform.localScale = Vector3.zero;
            lostFingersCount++;
            UpdateMonitorUI();
        }

        yield return new WaitForSeconds(2.2f);

        if (lostFingersCount >= fingers.Length)
        {
            GameOver("No more fingers");
        }
        else
        {
            chopCamera.SetActive(false);
            tableCamera.SetActive(true);
        }
    }
    public void ReplayGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        JokerCard.inventory.Clear();
    }

    public void GoToMainMenu()
    {

        SceneManager.LoadScene("Menu");
    }

    void UpdateMonitorUI()
    {
        if (playerSumText != null) playerSumText.text = playerSum.ToString();
        for (int i = 0; i < playerHearts.Length; i++)
        {
            playerHearts[i].enabled = (i >= lostFingersCount);
        }

        if (dealerSumText != null) dealerSumText.text = dealerSum.ToString();
        for (int i = 0; i < dealerHearts.Length; i++)
        {
            dealerHearts[i].enabled = (i >= dealerLostPoints);
        }
    }
}