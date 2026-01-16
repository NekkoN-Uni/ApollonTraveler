using UnityEngine;

public class StartMenuePositionScript : MonoBehaviour
{
    public Transform head;
    public GameObject menu;
    public GameObject menu2;
    public GameObject menu3;

    public float spawnDistance = 3;


    void Update()
    {
        Vector3 spawnPosition = head.position + new Vector3(head.forward.x, 0, head.forward.z).normalized * spawnDistance;
        spawnPosition.y = head.position.y;

        menu.transform.position = spawnPosition;
        menu.transform.rotation = Quaternion.LookRotation(new Vector3(head.forward.x, 0, head.forward.z));

        menu2.transform.position = spawnPosition;
        menu2.transform.rotation = Quaternion.LookRotation(new Vector3(head.forward.x, 0, head.forward.z));

        menu3.transform.position = spawnPosition;
        menu3.transform.rotation = Quaternion.LookRotation(new Vector3(head.forward.x, 0, head.forward.z));
    }
}
