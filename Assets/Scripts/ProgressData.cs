using System;
using UnityEngine;

//Serializable class for storing persistant data on the question database
[Serializable]
public class ProgressData
{
    [SerializeField]
    public QuestionData[] questions; //The list of question data
    [SerializeField]
    public int questionNumber; //The current question
    [SerializeField]
    public bool stepsComplete;

    //Create this object given the current state of the question database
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
