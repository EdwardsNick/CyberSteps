using System;
using UnityEngine;
using static Question;

[Serializable]
public class QuestionData
{
    [SerializeField]
    public AnswerType answer;
    [SerializeField]
    public int negativeResponseIndex;
    [SerializeField]
    public int idkResponseIndex;


    public QuestionData(Question q)
    {
        answer = q.answer;
        negativeResponseIndex = q.negativeResponseIndex;
        idkResponseIndex = q.idkResponseIndex;
    }
}
