using UnityEngine;
using TMPro;

public class Card : MonoBehaviour
{

    public TextMeshPro mainValueText;
    public TextMeshPro cornerValueText;
    public TextMeshPro mainSuitText;
    public TextMeshPro cornerSuitText;

    public void Init(int value, string suit)
    {

        string v = value.ToString();
        if (value == 11) v = "J";
        if (value == 12) v = "Q";
        if (value == 13) v = "K";
        if (value == 14) v = "A";

        mainValueText.text = v;
        cornerValueText.text = v;
        mainSuitText.text = suit;
        cornerSuitText.text = suit;

        Color c = (suit == "♥" || suit == "♦") ? Color.red : Color.black;
        mainValueText.color = c;
        cornerValueText.color = c;
        mainSuitText.color = c;
        cornerSuitText.color = c;
    }
}