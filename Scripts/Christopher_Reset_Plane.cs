using System.Collections.Generic;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Christopher_Reset_Plane : MonoBehaviour
{
    public GameObject xrObject;
    public GameObject objectDeAc;
    public GameObject objectReset;
    public GameObject door;
    public GameObject garagedoor1;
    public GameObject garagedoor2;
    public GameObject objectToDoUI;
    public GameObject objectTruck;
    public GameObject objectTruckblur;
    public Button buttonReset;
    public Button buttonDiscover;
    public GameObject[] outsideWorld;
    private bool[] outsideWorldIsInitiallyActive;
    private bool score_accounted = false;

    private List<GameObject> children;

    // Start is called before the first frame update
    void Start()
    {
        children = new();
        xrObject.GetChildGameObjects(children);

        buttonReset.onClick.AddListener(resetCompleteScene);
        buttonDiscover.onClick.AddListener(openUp);
        outsideWorldIsInitiallyActive = new bool[outsideWorld.Length];
        for (int i = 0; i < outsideWorld.Length; i++)
        {
            outsideWorldIsInitiallyActive[i] = outsideWorld[i].activeSelf;
            outsideWorld[i].SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == xrObject || children.Contains(other.gameObject))
        {
            Christopher_GameEnding objectReturn = FindFirstObjectByType<Christopher_GameEnding>();
            if (objectReturn.countCorrect >= 5 && !score_accounted)
            {
                Debug.Log("triggered scoreprint");
                objectReset.SetActive(true);
                foreach (Maxi_OptionsController o in FindObjectsByType<Maxi_OptionsController>(FindObjectsSortMode.None))
                    o.StopScore();//write csv
                score_accounted = true;
            }
        }
    }

    public void resetCompleteScene()
    {
        SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex);
    }

    // Opens the door and the two garages so you can discover the fields outside of the house
    public void openUp()
    {
        door.SetActive(false);
        garagedoor1.SetActive(false);
        garagedoor2.SetActive(false);
        objectTruck.SetActive(true);
        objectTruckblur.SetActive(false);
        for (int i = 0; i < outsideWorld.Length; i++)
            outsideWorld[i].SetActive(outsideWorldIsInitiallyActive[i]);
    }

    public void showToDo()
    {
        // objectToDoUI.SetActive(true);
    }
}
