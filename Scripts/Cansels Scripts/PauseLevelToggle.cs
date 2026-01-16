using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class UIManagerNewLevel : MonoBehaviour
{
    private string currentScene;
    public InputActionProperty pauseLevelToggle;

    bool isButtonPressed = false;


    void Update()
    {
        if (pauseLevelToggle.action.IsPressed())
        {
            if (!isButtonPressed)
            {
                isButtonPressed = true;

                if ("AR-Scene" != SceneManager.GetActiveScene().name)
                {
                    currentScene = SceneManager.GetActiveScene().name;
                    SceneManager.LoadScene("AR-Scene");
                }
                else
                {
                    SceneManager.LoadScene(currentScene);
                }
            }
        }
        else
        {
            isButtonPressed = false;
        }
    }

    public void togglePauseLevel()
    {
        if ("AR-Scene" != SceneManager.GetActiveScene().name)
        {
            currentScene = SceneManager.GetActiveScene().name;
            SceneManager.LoadScene("AR-Scene");
        }
        else
        {
            SceneManager.LoadScene(currentScene);
        }
    }

}
