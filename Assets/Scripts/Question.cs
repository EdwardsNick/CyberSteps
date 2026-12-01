using UnityEngine;

public class Question : MonoBehaviour
{
    public enum AnswerType
    {
        YES, NO, IDK, NA
    };

    public string questionText;
    public AnswerType answer;
    public Response[] negativeResponses;
    public Response[] idkResponses;
    public int negativeResponseIndex;
    public int idkResponseIndex;

    public bool HasMoreResponses()
    {
        switch (answer)
        {
            case AnswerType.NO:
                if (negativeResponseIndex < negativeResponses.Length - 1) return true;
                else return false;
            case AnswerType.IDK:
                if (idkResponseIndex < idkResponses.Length - 1) return true;
                else return false;
            default: return false;
        }
    }

    public Response nextResponse()
    {
        if (!HasMoreResponses()) return null;

        switch (answer)
        {
            case AnswerType.NO:
                negativeResponseIndex++;
                return negativeResponses[negativeResponseIndex];
            case AnswerType.IDK:
                idkResponseIndex++;
                return idkResponses[idkResponseIndex];
            default: return null;
        }
    }
}
