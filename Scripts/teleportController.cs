using UnityEngine;
using System.Collections;

public class teleportController : MonoBehaviour
{
    private Rigidbody rb;
    public GameObject xrRig;

    void Start()
    {
        rb = GetComponent<Rigidbody>();       
    }

    public void teleport()
    {
        //Debug.Log("Teleport called");
        StartCoroutine("TeleportCoroutine");
    }

    IEnumerator TeleportCoroutine()
    {
        if (rb != null)
        {
            //Debug.Log("rb/fall disabled");
            rb.useGravity = false;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        yield return new WaitForSeconds(0.1f);
        xrRig.transform.position = new Vector3(132, 0, 183);
        yield return new WaitForSeconds(0.1f);
        //Debug.Log("teleported");
        if (rb != null)
        {
            rb.useGravity = true;
            //Debug.Log("rb/fall enabled");
        }
    }
}
