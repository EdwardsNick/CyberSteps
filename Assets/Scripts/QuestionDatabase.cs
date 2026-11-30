using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class QuestionDatabase : MonoBehaviour
{
    
    [SerializeField]
    public List<Question> questions;
    [SerializeField]
    public int questionNumber;

    private Question currentQuestion;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public bool nextQuestion()
    {
        questionNumber++;
        if (questionNumber == questions.Count)
        {
            questionNumber--;
            return false;
        }
        else
        {
            return true;
        }
    }

    public void SubmitResponse (Question.AnswerType answer)
    {
        currentQuestion.answer = answer;
        Save();
    }

    public string NextQuestion ()
    {
        questionNumber++;
        currentQuestion = questions[questionNumber];
        return currentQuestion.questionText;
    }

    private void Save()
    {
        PlayerPrefs.SetString("SaveState", JsonUtility.ToJson(this));
        PlayerPrefs.Save();
    }

    public bool QuestionsComplete()
    {
        if (questions[questions.Count - 1].answer != Question.AnswerType.NA)
        {
            return true;
        }
        else return false;
    }
}
