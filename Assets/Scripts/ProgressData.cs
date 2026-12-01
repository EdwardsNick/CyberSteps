using System;
using UnityEngine;

[Serializable]
public class ProgressData
{
    [SerializeField]
    public QuestionData[] questions;
    [SerializeField]
    public int questionNumber;

    public ProgressData (QuestionDatabase database)
    {
        questions = new QuestionData[database.questions.Count];
        for(int i = 0; i < questions.Length; i++)
        {
                questions[i] = new QuestionData(database.questions[i]);
        }
        questionNumber = database.QuestionNumber;
    }
}
