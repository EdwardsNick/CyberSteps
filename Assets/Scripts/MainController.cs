using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainController : MonoBehaviour
{
    #region Enums
    //Stores the current gamestate
    public enum GAMESTATE
    {
        BEGIN, QUESTIONS, STEPS, END
    }

    #endregion

    #region Properties

    public CanvasGroup[] titleCanvases;
    public TextMeshProUGUI titleButtonText;
    public CanvasGroup questionCanvas;
    public CanvasGroup stepsCanvas;
    public CanvasGroup endCanvas;
    public QuestionDatabase questionDatabase;
    public TextMeshProUGUI questionText;
    public Color questionOverlayColor;
    public TextMeshProUGUI stepText;
    public TextMeshProUGUI stepLabel;
    public Color stepOverlayColor;
    public Image underlay;
    public GameObject resetButton;
    public CanvasGroup transitionCanvas;
    public Image ProgressBar;
    public float transitionDuration;
    public Button nextStepButton;

    private int titleCanvasIndex;
    private CanvasGroup activeCanvas;
    private string currentStepURL;
    private GAMESTATE gameState;

    #endregion

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        titleCanvasIndex = 0;
        activeCanvas = titleCanvases[titleCanvasIndex];

        //If there is save data, load it into the questions database
        if (PlayerPrefs.HasKey("SaveState"))
        {
            titleButtonText.text = "Resume";
            LoadQuestionDatabase();
        }
    }

    #region GameState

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

    public void LoadNextStep()
    {
        Response step = questionDatabase.NextStep();
        if (step != null)
        {
            StartCoroutine(FadeStepArea(stepsCanvas, step.text, step.pageTitles, step.urls, transitionDuration));
        }
        else
        {
            SetGameState(GAMESTATE.END);
        }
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
                StartCoroutine(StepsTransition());
                questionDatabase.QuestionNumber = 0;
                LoadNextStep();
                return;
            case GAMESTATE.END:
                StartCoroutine(FadeCanvasGroups(activeCanvas, endCanvas, transitionDuration));
                return;
        }
    }

    #endregion

    #region EventListeners
    public void onStart()
    {
        if (PlayerPrefs.HasKey("SaveState"))
        {
            if (questionDatabase.QuestionsComplete())
            {
                if (questionDatabase.StepsComplete())
                {
                    SetGameState(GAMESTATE.END);
                }
                else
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
        resetButton.SetActive(true);
    }

    public void OnDigitalLiteracy()
    {
        Application.OpenURL("https://pressbooks.library.torontomu.ca/digcit/front-matter/introduction/");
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

    public void OnOpenURL()
    {
        Application.OpenURL(currentStepURL);
        nextStepButton.interactable = true;
    }

    public void OnNextStep()
    {
        nextStepButton.interactable = false;
        
        LoadNextStep();
    }

    public void onReset()
    {
        PlayerPrefs.DeleteAll();
        SceneManager.LoadScene("CyberSteps");
    }

    #endregion

    #region Coroutines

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

    private IEnumerator FadeStepArea(CanvasGroup stepArea, string newText, string buttonText, string newURL, float duration)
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

            stepArea.alpha = Mathf.Lerp(1, 0, alpha);

            yield return null;
        }

        stepText.text = newText;
        stepLabel.text = buttonText;
        currentStepURL = newURL;
        elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float alpha = elapsedTime / duration;

            stepArea.alpha = Mathf.Lerp(0, 1, alpha);

            yield return null;
        }

        foreach (Button button in buttons)
        {
            button.enabled = true;
        }

    }

    public IEnumerator FadeOverlay(Image overlayImage, Color fadeColor, float fadeTime)
    {
        float elapsedTime = 0f;
        Color origin = new Color(overlayImage.color.r, overlayImage.color.g, overlayImage.color.b);

        while (elapsedTime < fadeTime)
        {
            elapsedTime += Time.deltaTime;
            float alpha = elapsedTime / fadeTime;
            //overlayImage.color = Color.Lerp(origin, fadeColor, alpha);

            yield return null;
        }
    }

    public IEnumerator StepsTransition()
    {
        ProgressBar.fillAmount = 0;
        yield return StartCoroutine(FadeCanvasGroups(activeCanvas, transitionCanvas, transitionDuration));

        float elapsedTime = 0f;
        while (elapsedTime < 3f)
        {
            elapsedTime += Time.deltaTime;
            float fill = elapsedTime / 3f;
            ProgressBar.fillAmount = Mathf.Lerp(0, 1, fill);

            yield return null;
        }

        yield return StartCoroutine(FadeCanvasGroups(activeCanvas, stepsCanvas, transitionDuration));
    }

    #endregion
}
