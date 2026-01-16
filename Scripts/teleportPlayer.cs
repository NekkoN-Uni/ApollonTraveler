using UnityEngine;

public class teleportPlayer : MonoBehaviour
{
    public GameObject xrRig;
    private teleportController teleport;

    void Start()
    {
        teleport = xrRig.GetComponent<teleportController>();
        
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.name == "XR Origin (XR Rig)")
        {
            //Debug.Log("Trigger entered by player, teleport called");
            teleport.teleport();
        }
    }
}
