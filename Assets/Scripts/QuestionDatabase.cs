using System.Collections.Generic;
using UnityEngine;

public class QuestionDatabase : MonoBehaviour
{
    
    public List<Question> questions;
    public int questionNumber;

    private Question currentQuestion;

    public int QuestionNumber
    {
        get => questionNumber; set
        {
            questionNumber = value;
            currentQuestion = questions[questionNumber];
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public Response NextStep ()
    {
        if (StepsComplete()) return null;
        if (currentQuestion.answer == Question.AnswerType.NO)
        {
            if (currentQuestion.negativeResponseIndex < currentQuestion.negativeResponses.Length - 1)
            {
                currentQuestion.negativeResponseIndex++;
                Save();
                return currentQuestion.negativeResponses[currentQuestion.negativeResponseIndex];
            }
            else
            {
                QuestionNumber = questionNumber + 1;
                return NextStep();
            }
        }
        else if (currentQuestion.answer == Question.AnswerType.IDK)
        {
            if (currentQuestion.idkResponseIndex < currentQuestion.idkResponses.Length - 1)
            {
                currentQuestion.idkResponseIndex++;
                Save();
                return currentQuestion.idkResponses[currentQuestion.idkResponseIndex];
            }
            else
            {
                QuestionNumber = questionNumber + 1;
                return NextStep();
            }
        }
        else
        {
            QuestionNumber = questionNumber + 1;
            return NextStep();
        }
    }

    public bool StepsComplete ()
    {
        if (questions[questions.Count - 1].answer == Question.AnswerType.NO &&
            questions[questions.Count - 1].negativeResponseIndex >= questions[questions.Count - 1].negativeResponses.Length - 1)
        {
            return true;
        }
        else if (questions[questions.Count - 1].answer == Question.AnswerType.IDK &&
            questions[questions.Count - 1].idkResponseIndex >= questions[questions.Count - 1].idkResponses.Length - 1)
        {
            return true;
        }
        else return false;
    }

    public void SubmitResponse (Question.AnswerType answer)
    {
        currentQuestion.answer = answer;
        Save();
    }

    public string NextQuestion ()
    {
        QuestionNumber++;
        currentQuestion = questions[QuestionNumber];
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
        QuestionNumber = data.questionNumber;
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
