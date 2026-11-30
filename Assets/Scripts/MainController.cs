using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainController : MonoBehaviour
{
    public enum GAMESTATE
    {
        BEGIN, QUESTIONS, STEPS, END
    }

    public CanvasGroup[] titleCanvases;
    public TextMeshProUGUI titleButtonText;
    public CanvasGroup questionCanvas;
    public CanvasGroup stepsCanvas;
    public CanvasGroup endCanvas;
    public QuestionDatabase questionDatabase;
    public TextMeshProUGUI questionText;
    public float transitionDuration;

    private int titleCanvasIndex;
    private CanvasGroup activeCanvas;
    private GAMESTATE gameState;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        titleCanvasIndex = 0;
        activeCanvas = titleCanvases[titleCanvasIndex];
        if (PlayerPrefs.HasKey("SaveState"))
        {
            titleButtonText.text = "Resume";
            LoadQuestionDatabase();
        }
    }

    // Update is called once per frame
    void Update()
    {
        switch (gameState)
        {
            case GAMESTATE.BEGIN:
                return;
            case GAMESTATE.QUESTIONS:
                return;
            case GAMESTATE.STEPS:
                return;
        }
    }

    private void LoadQuestionDatabase()
    {
        ProgressData progress = JsonUtility.FromJson<ProgressData>(PlayerPrefs.GetString("SaveState"));
        questionDatabase.Load(progress);
    }

    public void LoadNextQuestion()
    {
        if (questionDatabase.QuestionsComplete() == true)
        {
            SetGameState(GAMESTATE.STEPS);
        }
        else
            StartCoroutine(FadeTextArea(questionText, questionDatabase.NextQuestion(), transitionDuration));
    }

    public void Quit()
    {
#if UNITY_STANDALONE
        Application.Quit();
#endif
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void onStart ()
    {
        if (PlayerPrefs.HasKey("SaveState"))
        {
            if (questionDatabase.QuestionsComplete())
            {
                SetGameState(GAMESTATE.STEPS);
            }
            else
            {
                SetGameState(GAMESTATE.QUESTIONS);
            }
        }
        else
        {
            onTitleChange();
        }
    }

    public void onTitleChange()
    {

        if (titleCanvasIndex < titleCanvases.Length - 1)
        {
            titleCanvasIndex++;
            StartCoroutine(FadeCanvasGroups(activeCanvas, titleCanvases[titleCanvasIndex], transitionDuration));
        }
        else
        {
            SetGameState(GAMESTATE.QUESTIONS);
        }

    }

    public void OnYes()
    {
        questionDatabase.SubmitResponse(Question.AnswerType.YES);
        LoadNextQuestion();
    }

    public void OnNo()
    {
        questionDatabase.SubmitResponse(Question.AnswerType.NO);
        LoadNextQuestion();
    }

    public void OnIDK()
    {
        questionDatabase.SubmitResponse(Question.AnswerType.IDK);
        LoadNextQuestion();
    }

    public void onReset()
    {
        PlayerPrefs.DeleteAll();
        SceneManager.LoadScene("CyberSteps");
    }

    public void SetGameState(GAMESTATE newState)
    {
        switch (newState)
        {
            case GAMESTATE.BEGIN:
                return;
            case GAMESTATE.QUESTIONS:
                StartCoroutine(FadeCanvasGroups(activeCanvas, questionCanvas, transitionDuration));
                LoadNextQuestion();
                return;
            case GAMESTATE.STEPS:
                StartCoroutine(FadeCanvasGroups(activeCanvas, stepsCanvas, transitionDuration));
                //LoadNextStep();
                return;
            case GAMESTATE.END:
                StartCoroutine(FadeCanvasGroups(activeCanvas, endCanvas, transitionDuration));
                return;
        }
    }

    public void OnDigitalLiteracy()
    {
        Application.OpenURL("https://pressbooks.library.torontomu.ca/digcit/front-matter/introduction/");
    }

    private IEnumerator FadeCanvasGroups(CanvasGroup from, CanvasGroup to, float duration)
    {
        float elapsedTime = 0f;
        to.gameObject.SetActive(true);

        Button[] buttons = GameObject.FindObjectsByType<Button>(FindObjectsSortMode.None);
        foreach (Button button in buttons)
        {
            button.enabled = false;
        }

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float alpha = elapsedTime / duration;

            if (from)
                from.alpha = Mathf.Lerp(1, 0, alpha);

            if (to)
                to.alpha = Mathf.Lerp(0, 1, alpha);

            yield return null;
        }

        from.gameObject.SetActive(false);
        activeCanvas = to;
        foreach (Button button in buttons)
        {
            button.enabled = true;
        }

    }

    private IEnumerator FadeTextArea(TextMeshProUGUI text, string newText, float duration)
    {
        float elapsedTime = 0f;

        Button[] buttons = GameObject.FindObjectsByType<Button>(FindObjectsSortMode.None);
        foreach (Button button in buttons)
        {
            button.enabled = false;
        }

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float alpha = elapsedTime / duration;

            text.alpha = Mathf.Lerp(1, 0, alpha);

            yield return null;
        }

        text.text = newText;
        elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float alpha = elapsedTime / duration;

            text.alpha = Mathf.Lerp(0, 1, alpha);

            yield return null;
        }

        foreach (Button button in buttons)
        {
            button.enabled = true;
        }

    }
}
