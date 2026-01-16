using UnityEngine;
using UnityEngine.UI;


public class PauseMenuHandler : MonoBehaviour
{
    public UnityEngine.UI.Dropdown languageDropdown;
    public UnityEngine.UI.Dropdown difficultyDropdown;
    public Slider volumeSlider;
    public GameManager gameManager;


    void Start()
    {
        languageDropdown.onValueChanged.AddListener(setLanguage);
        difficultyDropdown.onValueChanged.AddListener(setDifficulty);
        volumeSlider.onValueChanged.AddListener(setVolume);


        languageDropdown.value = (int)gameManager.language;
        difficultyDropdown.value = (int)gameManager.difficulty;
        volumeSlider.value = gameManager.volume;
    }
    public void setLanguage(int value)
    {
        gameManager.setLanguage(value);
    }

    public void setDifficulty(int value)
    {
        gameManager.setDifficulty(value);

    }

    public void setVolume(float value)
    {
        gameManager.setVolume(value);

    }
}
