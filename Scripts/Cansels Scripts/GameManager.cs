using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{

    public UnityEngine.UI.Dropdown languageDropdown;
    public UnityEngine.UI.Dropdown difficultyDropdown;
    public Slider volumeSlider;

    // public UnityEngine.UI.Dropdown languageDropdownPause;
    // public UnityEngine.UI.Dropdown difficultyDropdownPause;
    // public Slider volumeSliderPause;

    public int playerScore;
    public enum Language
    {
        english = 0,
        german = 1,
    };
    public Language language = Language.english;
    public float volume;
    public enum Difficulty
    {
        easy = 0,
        medium = 1,
        hard = 2,

    };
    public Difficulty difficulty = Difficulty.medium;

    void Start()
    {
        languageDropdown.onValueChanged.AddListener(setLanguage);
        difficultyDropdown.onValueChanged.AddListener(setDifficulty);
        volumeSlider.onValueChanged.AddListener(setVolume);


        // languageDropdownPause.onValueChanged.AddListener(setLanguage);
        // difficultyDropdownPause.onValueChanged.AddListener(setDifficulty);
        // volumeSliderPause.onValueChanged.AddListener(setVolume);



        languageDropdown.value = (int)language;
        difficultyDropdown.value = (int)difficulty;
        volumeSlider.value = volume;

        // languageDropdownPause.joystickValue = (int)language;
        // difficultyDropdownPause.joystickValue = (int)difficulty;
        // volumeSliderPause.joystickValue = volume;

        Debug.Log(volume);
        Debug.Log(language);
        Debug.Log(difficulty);
    }

    void Update()
    {
        //prop useless
        languageDropdown.value = (int)language;
        difficultyDropdown.value = (int)difficulty;
        volumeSlider.value = volume;

        // languageDropdownPause.joystickValue = (int)language;
        // difficultyDropdownPause.joystickValue = (int)difficulty;
        // volumeSliderPause.joystickValue = volume;


    }
    public void setLanguage(int value)
    {
        language = (Language)value;
        Debug.Log("Language set to: " + language);

    }

    public void setDifficulty(int value)
    {
        difficulty = (Difficulty)value;
        Debug.Log("Difficulty set to: " + difficulty);
    }

    public void setVolume(float value)
    {
        volume = value;
        Debug.Log("Volume set to: " + volume);
    }




}
