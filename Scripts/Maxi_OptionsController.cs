using DialogueEditor;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Maxi_OptionsController : MonoBehaviour
{
    public static Maxi_OptionsController mainOptionsController;
    [SerializeField]
    private Dropdown dropdownLanguage, dropdownDifficulty;
    [SerializeField]
    private TextAsset languagesTextsFile;
    private string[] languages;
    private Maxi_Difficulty[] difficulties;
    private string[] difficultiesTexts;
    private readonly List<UnityAction> languageChangedCallbacks = new();
    [SerializeField]
    private ScoreController scoreController;
    [SerializeField]
    private Button restartButton;
    [SerializeField]
    private Christopher_Reset_Plane christopher_Reset_Plane;
    [SerializeField]
    private GameObject NPC;

    private void Awake()
    {
        Maxi_GrabbableController.isScoreNotStarted = true;

        if (mainOptionsController == null)
            mainOptionsController = this;
        else
            throw new AmbiguousImplementationException("Project should only contain one OptionsController!");
        Maxi_LanguageController.Initialize(languagesTextsFile, "German");
    }

    // Start is called before the first frame update

    void Start()
    {
        languages = Maxi_LanguageController.GetLanguages();
        dropdownLanguage.options.Clear();
        dropdownLanguage.options.AddRange(languages.Select(l => new Dropdown.OptionData(l)));
        dropdownLanguage.onValueChanged.AddListener((newValue) => OnLanguageChanged(newValue));
        difficulties = Maxi_DifficultyManager.difficulties.Keys.ToArray();
        difficultiesTexts = difficulties.Select(d => d.ToString()).ToArray();
        dropdownDifficulty.options.Clear();
        dropdownDifficulty.options.AddRange(difficultiesTexts.Select(d => new Dropdown.OptionData(d)));
        dropdownDifficulty.onValueChanged.AddListener((newValue) => OnDifficultyChanged(newValue));
        dropdownLanguage.value = -1;   // joystickValue is initially 0. Only if it
        dropdownDifficulty.value = -1; // actually changes the inital text is changed
        dropdownLanguage.value = GetIndexOf(Maxi_LanguageController.ActiveLanguage, languages, true);
        dropdownDifficulty.value = GetIndexOf(Maxi_DifficultyManager.Difficulty.ToString(), difficultiesTexts);
        GetComponent<Cansel_OptionsToggle>().AddOptionsEvent(OnOptionMenuEvent);

        restartButton.onClick.AddListener(christopher_Reset_Plane.resetCompleteScene);
    }

    void OnOptionMenuEvent(bool isBeingOpened)
    {
        if (isBeingOpened)
        {
            scoreController.Pause();
        }
        else
        {
            scoreController.Resume();
        }
    }

    public void StartScore()
    {
        scoreController.StartInvoked();
    }

    public void StopScore()
    {
        scoreController.EndeInvoked(); //calls write csv
    }

    void OnLanguageChanged(int newValue)
    {
        if (newValue < languages.Length)
        {
            if (Maxi_LanguageController.SetLanguage(languages[newValue]))
            {
                NotifyLanguageChanged(); 
                if (ConversationManager.Instance.IsConversationActive)
                {
                    ConversationManager.Instance.EndConversation();
                    NPC.GetComponent<NPCControls>().StartDialog();
                }
            }
        }
        else
        {
            dropdownDifficulty.SetValueWithoutNotify(GetIndexOf(Maxi_LanguageController.ActiveLanguage, languages, true));
            Debug.LogError($"Could not set Difficulty to value {newValue} -> only {languages.Length} values known!");
        }
    }

    void OnDifficultyChanged(int newValue)
    {
        if (newValue < difficulties.Length)
        {
            Maxi_DifficultyManager.Difficulty = difficulties[newValue];
        }
        else
        {
            dropdownDifficulty.SetValueWithoutNotify(GetIndexOf(Maxi_DifficultyManager.Difficulty.ToString(), difficultiesTexts));
            Debug.LogError($"Could not set Difficulty to value {newValue} -> only {difficulties.Length} values known!");
        }
    }

    int GetIndexOf(string value, string[] strings, bool ignoreCase = false)

    {

        if (ignoreCase)

            value = value.ToLower();

        for (int i = 0; i < strings.Length; i++)

            if ((ignoreCase ? strings[i].ToLower() : strings[i]) == value)

                return i;

        return -1;

    }

    public void AddLanguageChangedCallback(UnityAction action)
    {
        languageChangedCallbacks.Add(action);
    }

    public bool RemoveLanguageChangedCallback(UnityAction action)
    {
        return languageChangedCallbacks.Remove(action);
    }

    public int RemoveAllLanguageChangedCallback(UnityAction action)
    {
        return languageChangedCallbacks.RemoveAll(a => a == action);
    }

    private void NotifyLanguageChanged()
    {
        foreach (var action in languageChangedCallbacks)
            action();
    }
}