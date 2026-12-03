using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


//This is the main game controller object handling all UI elements, game states, and initializations
public class MainController : MonoBehaviour
{
    #region Enums
    //Stores the current gamestate
    public enum GAMESTATE
    {
        BEGIN, QUESTIONS, STEPS, END
    }

    #endregion

    #region Public_Properties
    //The main questions storage object which we pull questions and answers from
    public QuestionDatabase questionDatabase;

    //The various UI canvases for controlling what is active
    public CanvasGroup[] titleCanvases;
    public CanvasGroup questionCanvas;
    public CanvasGroup stepsCanvas;
    public CanvasGroup endCanvas;
    public CanvasGroup transitionCanvas;

    //The individual text elements that will be updated
    public TextMeshProUGUI titleButtonText;
    public TextMeshProUGUI questionText;
    public TextMeshProUGUI stepText;
    public TextMeshProUGUI stepLabel;

    //Gameobject for the reset button so we can hide it at the splash screen. 
    public GameObject resetButton;
    
    //Two UI elements that we will need to manipulate to control the user's actions
    public Image ProgressBar;
    public Button nextStepButton;

    //The time for each canvas transition
    public float transitionDuration;

    #endregion

    #region Private_Properties

    //The current title canvas we are on
    private int titleCanvasIndex;

    //The currently active canvas
    private CanvasGroup activeCanvas;

    //The current url string to use
    private string currentStepURL;

    //The current GameState we are in
    private GAMESTATE gameState;

    #endregion

    #region Unity_Methods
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

    #endregion

    #region GameState

    //Loads the save data into the question database
    private void LoadQuestionDatabase()
    {
        ProgressData progress = JsonUtility.FromJson<ProgressData>(PlayerPrefs.GetString("SaveState"));
        questionDatabase.Load(progress);
    }

    //Pulls the next questions, or if no next question exists transitions states
    public void LoadNextQuestion()
    {
        if (questionDatabase.QuestionsComplete() == true)
        {
            SetGameState(GAMESTATE.STEPS);
        }
        else
            StartCoroutine(FadeTextArea(questionText, questionDatabase.NextQuestion(), transitionDuration));
    }

    //Pulls the next step, or if no next step exists transitions states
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

    //Sets the next game state to move to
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

    //Determines if there is save data, and if so, what state to set the game to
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

    //Opens the digital literacy URL if the user clicked on the button
    public void OnDigitalLiteracy()
    {
        Application.OpenURL("https://pressbooks.library.torontomu.ca/digcit/front-matter/introduction/");
    }

    //Transitions the title canvases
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

    //Submit the response to the question database and get the next question
    public void OnYes()
    {
        questionDatabase.SubmitResponse(Question.AnswerType.YES);
        LoadNextQuestion();
    }

    //Submit the response to the question database and get the next question
    public void OnNo()
    {
        questionDatabase.SubmitResponse(Question.AnswerType.NO);
        LoadNextQuestion();
    }

    //Submit the response to the question database and get the next question
    public void OnIDK()
    {
        questionDatabase.SubmitResponse(Question.AnswerType.IDK);
        LoadNextQuestion();
    }

    //Opens the step url and re-enables the next step button
    public void OnOpenURL()
    {
        Application.OpenURL(currentStepURL);
        nextStepButton.interactable = true;
    }

    //Disables the next step button, and gets the next step 
    public void OnNextStep()
    {
        nextStepButton.interactable = false;
        
        LoadNextStep();
    }

    //Reloads the scene, deletes the save data
    public void onReset()
    {
        PlayerPrefs.DeleteAll();
        SceneManager.LoadScene("CyberSteps");
    }

    #endregion

    #region Coroutines

    //Disables interactive objects, then fades from one canvas to another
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

    //Disables interactive objects, then fades out, then in, the next question text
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

    //Disables interactive objects, then fades out, then in, the next step texts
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

    //Performs the animation and transition for the interlude between questions and steps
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
