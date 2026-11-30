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

    public void Load(ProgressData data)
    {
        for (int i = 0; i < questions.Count; i++)
        {
            questions[i].answer = data.questions[i].answer;
            questions[i].negativeResponseIndex = data.questions[i].negativeResponseIndex;
            questions[i].idkResponseIndex = data.questions[i].idkResponseIndex;
        }
        questionNumber = data.questionNumber;
    }

    private void Save()
    {
        PlayerPrefs.SetString("SaveState", JsonUtility.ToJson(new ProgressData(this)));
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
