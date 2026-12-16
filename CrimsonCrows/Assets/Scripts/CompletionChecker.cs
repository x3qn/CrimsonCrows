using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

//opens a window when enough cards are correct and locks those cards
public class CompletionChecker : MonoBehaviour
{
    public int neededCorrect = 3; //how many correct cards open the window
    public GameObject panel;      //the window
    public Text messageText;      //shows "3 of 10 completed"

    PersonCard[] cards;

    void Start()
    {
        cards = FindObjectsByType<PersonCard>(FindObjectsSortMode.None);
        panel.SetActive(false);
    }

    void Update()
    {
        if (panel.activeSelf) return; //wait until the window is closed

        //all cards that are correct but not locked yet
        List<PersonCard> correct = new List<PersonCard>();
        foreach (PersonCard card in cards)
        {
            if (!card.IsLocked && card.IsCorrect()) correct.Add(card);
        }

        if (correct.Count >= neededCorrect)
        {
            foreach (PersonCard card in correct) card.Lock();
            ShowWindow();
        }
    }

    void ShowWindow()
    {
        int locked = 0;
        foreach (PersonCard card in cards)
        {
            if (card.IsLocked) locked++;
        }

        messageText.text = locked + " of " + cards.Length + " completed";
        panel.SetActive(true);
    }

    //hook to the "Continue" button
    public void Close()
    {
        panel.SetActive(false);
    }
}
