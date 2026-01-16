using UnityEngine;

public class TriggerAreaForNPC : MonoBehaviour
{

    public GameObject targetObject;
    private bool isTargetInTrigger = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == targetObject)
        {
            isTargetInTrigger = true;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject == targetObject)
        {
            isTargetInTrigger = true;
        }

    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject == targetObject)
        {
            isTargetInTrigger = false;
        }

    }

    public bool IsTargetInTrigger()
    {
        return isTargetInTrigger;
    }
}
