using UnityEngine;
using TMPro; 

public class CardPicker : MonoBehaviour
{
    public float range = 3f;          
    public GameObject cardPromptUI;

    void Update()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.forward, out hit, range))
        {
            JokerCard card = hit.collider.GetComponent<JokerCard>();

            if (card != null)
            {
                cardPromptUI.SetActive(true);

                if (Input.GetKeyDown(KeyCode.E))
                {
                    card.Collect();
                    cardPromptUI.SetActive(false);
                }
            }
            else
            {
                cardPromptUI.SetActive(false);
            }
        }
        else
        {
            cardPromptUI.SetActive(false);
        }
    }
}