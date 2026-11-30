using System;
using UnityEngine;

[Serializable]
public class Question : MonoBehaviour
{
    public enum AnswerType
    {
        YES, NO, IDK, NA
    };

    [SerializeField]
    public string questionText;
    [SerializeField]
    public AnswerType answer;
    [SerializeField]
    public Response[] negativeResponses;
    [SerializeField]
    public Response[] idkResponses;
    [SerializeField]
    public int negativeResponseIndex;
    [SerializeField]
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
