using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

//dropdown with a search bar
public class SearchableDropdown : MonoBehaviour
{
    public Button openButton;      
    public Text captionText;       
    public GameObject panel;       
    public InputField searchField;
    public Transform listContainer;
    public Button optionTemplate;  

    public string unknownLabel = "UNKNOWN";
    public string Value { get; private set; }

    List<string> options = new List<string>();

    void Awake()
    {
        openButton.onClick.AddListener(TogglePanel);
        searchField.onValueChanged.AddListener(ShowList);
        panel.SetActive(false);
    }

    //sets available options
    public void SetOptions(List<string> values)
    {
        List<string> sorted = new List<string>();
        foreach (string value in values)
        {
            if (!sorted.Contains(value)) sorted.Add(value);
        }
        sorted.Sort(); //a-z

        options.Clear();
        options.Add(unknownLabel);
        options.AddRange(sorted);
        Select(unknownLabel);
    }

    //no more changes possible (used when the card is completed)
    public void Lock()
    {
        openButton.interactable = false;
        panel.SetActive(false);
    }

    void TogglePanel()
    {
        bool open = !panel.activeSelf;
        panel.SetActive(open);

        if (open)
        {
            searchField.text = "";
            ShowList("");
            searchField.ActivateInputField();
        }
    }

    //shows all options that contain search text
    void ShowList(string filter)
    {
        foreach (Transform child in listContainer)
        {
            Destroy(child.gameObject);
        }

        foreach (string option in options)
        {
            if (!option.ToLower().Contains(filter.ToLower())) continue;

            string selected = option;
            Button button = Instantiate(optionTemplate, listContainer);
            button.gameObject.SetActive(true);
            button.GetComponentInChildren<Text>().text = option;
            button.onClick.AddListener(() => Select(selected));
        }
    }

    void Select(string value)
    {
        Value = value;
        captionText.text = value;
        panel.SetActive(false);
    }
}
