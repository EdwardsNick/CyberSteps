using System;
using UnityEngine;
using static Question;

//Serializable object for storing individual question and response data
[Serializable]
public class QuestionData
{
    [SerializeField]
    public AnswerType answer; //The answer type
    [SerializeField]
    public int negativeResponseIndex; //The current reponse index
    [SerializeField]
    public int idkResponseIndex; //The current response index

    //Creates this object given a Question game object
    public QuestionData(Question q)
    {
        answer = q.answer;
        negativeResponseIndex = q.negativeResponseIndex;
        idkResponseIndex = q.idkResponseIndex;
    }
}
