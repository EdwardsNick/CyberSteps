using UnityEngine;

public class Question : MonoBehaviour
{
    //Enum representing the answer given by the user
    public enum AnswerType
    {
        YES, NO, IDK, NA
    };

    public string questionText; //The question text
    public AnswerType answer; //The answer given
    public Response[] negativeResponses; //If the user responds negatively, the list of responses
    public Response[] idkResponses; //If the user responds with IDK, the list of responses
    public int negativeResponseIndex; //The index of the current negative response
    public int idkResponseIndex; //The index of the current IDK response
}
