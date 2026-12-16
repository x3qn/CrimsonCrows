using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

//card where you pick picture, first name, last name, job and status
public class PersonCard : MonoBehaviour
{
    public PersonDatabase database;
    public PicturePicker picturePicker;
    public int solutionIndex; //which person in the database is the correct answer

    public Image pictureImage;
    public GameObject questionMark;
    public SearchableDropdown firstNameDropdown;
    public SearchableDropdown lastNameDropdown;
    public SearchableDropdown professionDropdown;
    public SearchableDropdown statusDropdown;

    Sprite selectedPicture; //null = unknown ("?")
    public Sprite SelectedPicture => selectedPicture; //picture that is set on this card
    public bool IsLocked { get; private set; }       //locked cards cannot be changed anymore

    void Start()
    {
        //tell the picture window that this card exists (needed for greying out used pictures)
        if (!picturePicker.cards.Contains(this)) picturePicker.cards.Add(this);

        List<string> firstNames = new List<string>();
        List<string> lastNames = new List<string>();
        List<string> professions = new List<string>();

        foreach (Person p in database.people)
        {
            firstNames.Add(p.firstName);
            lastNames.Add(p.lastName);
            professions.Add(p.profession);
        }

        firstNameDropdown.SetOptions(firstNames);
        lastNameDropdown.SetOptions(lastNames);
        professionDropdown.SetOptions(professions);
        statusDropdown.SetOptions(new List<string> { "Alive", "Deceased" });
        ShowPicture();
    }

    //called when the picture is clicked
    public void OpenPicturePicker()
    {
        picturePicker.Open(this);
    }

    //called by the picture window
    public void SetPicture(Sprite sprite)
    {
        selectedPicture = sprite;
        ShowPicture();
    }

    void ShowPicture()
    {
        bool unknown = selectedPicture == null;
        questionMark.SetActive(unknown);
        pictureImage.sprite = selectedPicture;
        pictureImage.color = unknown ? new Color(0.86f, 0.97f, 1f) : Color.white;
    }

    //called when the card is completed, nothing can be changed anymore
    public void Lock()
    {
        IsLocked = true;
        firstNameDropdown.Lock();
        lastNameDropdown.Lock();
        professionDropdown.Lock();
        statusDropdown.Lock();

        Button pictureButton = pictureImage.GetComponent<Button>();
        if (pictureButton != null) pictureButton.interactable = false;
    }

    //true if picture and all four fields match the solution person
    public bool IsCorrect()
    {
        if (solutionIndex < 0 || solutionIndex >= database.people.Count) return false;
        Person p = database.people[solutionIndex];

        return selectedPicture == p.picture
            && firstNameDropdown.Value == p.firstName
            && lastNameDropdown.Value == p.lastName
            && professionDropdown.Value == p.profession
            && statusDropdown.Value == p.status.ToString();
    }
}
