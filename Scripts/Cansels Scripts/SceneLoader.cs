using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadLevel0()
    {
        SceneManager.LoadScene("Level0_Start");
        //xrOriginGameObject.position = new Vector3(0, 0, 0);
        //mainMenu.SetActive(true);
        //settingsMenu.SetActive(false);

    }
    public void LoadLevel1()
    {
        SceneManager.LoadScene("Level1");
        //xrOriginGameObject.position = new Vector3(0, 100, 0);
    }

    public void LoadLevel2()
    {
        SceneManager.LoadScene("Level2");


    }
    public void LoadLevelPause()
    {
        SceneManager.LoadScene("AR-Scene");

    }

    public void LoadLevelAR()
    {
        SceneManager.LoadScene("newArScene");
    }

}
