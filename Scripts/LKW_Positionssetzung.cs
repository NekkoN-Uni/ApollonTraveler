using UnityEngine;

public class LKW_Positionssetzung : MonoBehaviour
{
    public Transform head;
    public GameObject lkw;
    public GameObject lkw2;



    void Update()
    {
        Vector3 spawnPosition = head.position;

        // Set the position of the lkw relative to the head
        lkw.transform.position = spawnPosition + new Vector3(0.5f, 0, -3);

        // Make the lkw face the same direction as the head
        lkw.transform.rotation = Quaternion.LookRotation(new Vector3(head.forward.x, 0, head.forward.z));

    }
}
