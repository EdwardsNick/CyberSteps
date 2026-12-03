using System;
using UnityEngine;

//A simple data class for storing the reponse data
[Serializable]
public class Response : MonoBehaviour
{
    [SerializeField]
    public string text; //The text on screen during a reponse
    [SerializeField]
    public string pageTitles; //The button text for the URL link
    [SerializeField]
    public string urls; //The url to open

}
