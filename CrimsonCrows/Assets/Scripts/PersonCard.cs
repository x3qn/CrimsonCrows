using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PersonCard : MonoBehaviour
{
    public PersonDatabase database;
    public int solutionIndex; //which person in the database is the correct answer

    public Image pictureImage;
    public GameObject questionMark;
    public SearchableDropdown firstNameDropdown;
    public SearchableDropdown lastNameDropdown;
    public SearchableDropdown professionDropdown;
    public SearchableDropdown statusDropdown;

    List<Sprite> pictures = new List<Sprite>(); //all pictures from the database
    int pictureIndex = -1;                      //-1 = ? picture

    void Start()
    {
        List<string> firstNames = new List<string>();
        List<string> lastNames = new List<string>();
        List<string> professions = new List<string>();

        foreach (Person p in database.people)
        {
            firstNames.Add(p.firstName);
            lastNames.Add(p.lastName);
            professions.Add(p.profession);
            if (p.picture != null && !pictures.Contains(p.picture)) pictures.Add(p.picture);
        }

        firstNameDropdown.SetOptions(firstNames);
        lastNameDropdown.SetOptions(lastNames);
        professionDropdown.SetOptions(professions);
        statusDropdown.SetOptions(new List<string> { "Alive", "Deceased" });
        ShowPicture();
    }

    //">" button
    public void NextPicture()
    {
        pictureIndex++;
        if (pictureIndex >= pictures.Count) pictureIndex = -1;
        ShowPicture();
    }

    //"<" button
    public void PreviousPicture()
    {
        pictureIndex--;
        if (pictureIndex < -1) pictureIndex = pictures.Count - 1;
        ShowPicture();
    }

    void ShowPicture()
    {
        bool unknown = pictureIndex == -1;
        questionMark.SetActive(unknown);
        pictureImage.sprite = unknown ? null : pictures[pictureIndex];
        pictureImage.color = unknown ? new Color(0.86f, 0.97f, 1f) : Color.white;
    }

    //true if picture and all four fields match the solution person
    public bool IsCorrect()
    {
        Person p = database.people[solutionIndex];
        Sprite chosenPicture = pictureIndex == -1 ? null : pictures[pictureIndex];

        return chosenPicture == p.picture
            && firstNameDropdown.Value == p.firstName
            && lastNameDropdown.Value == p.lastName
            && professionDropdown.Value == p.profession
            && statusDropdown.Value == p.status.ToString();
    }
}
