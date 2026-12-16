using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

//window where you pick a picture for a card, shows all pictures from the database
public class PicturePicker : MonoBehaviour
{
    public PersonDatabase database;
    public List<PersonCard> cards = new List<PersonCard>(); //all cards in the scene
    public GameObject panel;        //the window
    public Transform gridContainer; //parent for all picture buttons
    public Button pictureTemplate;  //inactive button with an Image child, gets copied for every picture

    PersonCard activeCard;

    void Awake()
    {
        panel.SetActive(false);
    }

    //called by a card when its picture is clicked
    public void Open(PersonCard card)
    {
        activeCard = card;
        ShowPictures();
        panel.SetActive(true);
    }

    //hook to the "Close" button
    public void Close()
    {
        panel.SetActive(false);
    }

    //hook to the "Clear" button, sets the card back to "?"
    public void ClearPicture()
    {
        if (activeCard != null) activeCard.SetPicture(null);
        Close();
    }

    //one button for every picture in the database (no duplicates)
    void ShowPictures()
    {
        foreach (Transform child in gridContainer)
        {
            Destroy(child.gameObject);
        }

        List<Sprite> shown = new List<Sprite>();
        foreach (Person p in database.people)
        {
            if (p.picture == null || shown.Contains(p.picture)) continue;
            shown.Add(p.picture);

            Sprite sprite = p.picture;
            Button button = Instantiate(pictureTemplate, gridContainer);
            button.gameObject.SetActive(true);
            Image thumbnail = button.transform.GetChild(0).GetComponent<Image>();
            thumbnail.sprite = sprite;
            button.onClick.AddListener(() => Select(sprite));

            //grey out pictures that are already used on a card
            if (IsUsed(sprite))
            {
                button.image.color = new Color(0.5f, 0.5f, 0.5f);
                thumbnail.color = new Color(0.5f, 0.5f, 0.5f);
            }
        }
    }

    //true if any card already has this picture
    bool IsUsed(Sprite sprite)
    {
        foreach (PersonCard card in cards)
        {
            if (card.SelectedPicture == sprite) return true;
        }
        return false;
    }

    void Select(Sprite sprite)
    {
        //a picture can only be on one card, so remove it from the other card
        foreach (PersonCard card in cards)
        {
            if (card != activeCard && card.SelectedPicture == sprite) card.SetPicture(null);
        }

        if (activeCard != null) activeCard.SetPicture(sprite);
        Close();
    }
}
