using DialogueEditor;
using UnityEngine;

public class DialogFunctions : MonoBehaviour
{
    int partsCount;

    private string[] parts = new string[2];

    void Start()
    {
        partsCount = 0;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.G))
        {
            addPart();
        }

    }

    public void addPart()
    {
        partsCount++;
        Debug.Log(partsCount);

        if (partsCount > 5)
        {
            ConversationManager.Instance.SetBool("Parts", true);
        }
        else
        {
            ConversationManager.Instance.SetBool("Parts", false);
        }
    }

    public void PartRandom()
    {
        int value = Random.Range(0, 2);
    }

    public void Test()
    {

    }
}
