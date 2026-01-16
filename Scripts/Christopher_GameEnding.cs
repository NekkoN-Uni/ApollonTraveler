using DialogueEditor;
using UnityEngine;


public class Christopher_GameEnding : MonoBehaviour
{

    // This variable's purpose is to deactivate or activate a gameObject when the user finishes the game, so the ui can appear.
    public GameObject objectDeAc;
    public int countCorrect = 0;
    private static void callName(GameObject obj){
        Debug.Log("this is my name" + obj.name);
    }
    public void Start(){
        //objectDeAc = GameObject.Find("PlaneEnd");
        if(objectDeAc != null){
            callName(this.gameObject);
        }
    }
    // Update is called once per frame
    void Update()
    {
        //if (.Instance.IsConversationActive)//keine fragen!! der skript vom lehrjahr davor war unverständlich und keine doku
        //{
            // When 5 Object are puzzeled correctly we activate the canvas. The count will be increased before the comparission to 5
            if (countCorrect >= 5)
            {
                // With this method, the object disappears from the canvas
                Debug.Log("gewonnen");
                objectDeAc.SetActive(true);
                //ConversationManager.Instance.SetBool("Parts", true);
            }
            else
            {
                //ConversationManager.Instance.SetBool("Parts", false);
            }
        //}
    }

    public void increaseCounter()
    {
        countCorrect++;
    }

    public void decreaseCounter()
    {
        countCorrect--;
    }
}
