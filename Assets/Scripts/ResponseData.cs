using System;
using UnityEngine;

[Serializable]
public class ResponseData 
{
    [SerializeField]
    public string text;
    [SerializeField]
    public string pageTitles;
    [SerializeField]
    public string urls;

    public ResponseData (Response r)
    {
        text= r.text;
        pageTitles = r.pageTitles;
        urls= r.urls;
    }

}
