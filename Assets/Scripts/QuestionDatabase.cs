using System.Collections.Generic;
using UnityEngine;

//This class is the data storage a management object for the list of questions, answers, and responses. 
public class QuestionDatabase : MonoBehaviour
{

    #region Properties

    //The list of question objects
    public List<Question> questions;
    
    //The current questions number
    public int questionNumber;

    //The current question, based on the questionNumber
    private Question currentQuestion;

    public int QuestionNumber
    {
        get => questionNumber; set
        {
            questionNumber = value;
            if (value < questions.Count) {
                currentQuestion = questions[questionNumber];
            } else
            {
                currentQuestion = null;
            }

        }
    }

    #endregion

    #region Questions

    //Returns the text of the next question in the sequence
    public string NextQuestion()
    {
        QuestionNumber++;
        currentQuestion = questions[QuestionNumber];
        return currentQuestion.questionText;
    }

    //Submits a answer into the question database
    public void SubmitResponse(Question.AnswerType answer)
    {
        currentQuestion.answer = answer;
        Save();
    }

    //returns whether there are any questions left to complete. 
    public bool QuestionsComplete()
    {
        if (questions[questions.Count - 1].answer != Question.AnswerType.NA)
        {
            return true;
        }
        else return false;
    }

    #endregion

    #region Steps

    //Recursively determines the next reponse step in the sequence and returns it. If there are none left, returns null
    public Response NextStep()
    {
        if (StepsComplete())
        {
            Save();
            return null;
        }
        else if (currentQuestion.answer == Question.AnswerType.NO)
        {
            if (currentQuestion.negativeResponseIndex < currentQuestion.negativeResponses.Length - 1)
            {
                Save();
                currentQuestion.negativeResponseIndex++;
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
                Save();
                currentQuestion.idkResponseIndex++;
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

    //Returns whether there are any response steps left to complete
    public bool StepsComplete()
    {
        if (currentQuestion == null) return true;
        else if (questions[questions.Count - 1].answer == Question.AnswerType.NO &&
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

    #endregion

    #region Save_Load

    //Saves the current state of the question database as a JSON string
    private void Save()
    {
        PlayerPrefs.SetString("SaveState", JsonUtility.ToJson(new ProgressData(this)));
        PlayerPrefs.Save();
    }

    //Loads the question progess data from the serializable data object ProgressData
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

    #endregion

}
