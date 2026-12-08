using System;
using System.Collections.Generic;
using UnityEngine;

public enum PersonStatus
{
    Alive,
    Deceased
}

[Serializable]
public class Person
{
    public string firstName;
    public string lastName;
    public string profession;
    public PersonStatus status;
    public Sprite picture;
}

[CreateAssetMenu(fileName = "PersonDatabase", menuName = "Database/People")]
public class PersonDatabase : ScriptableObject
{
    public List<Person> people = new List<Person>();
}
