using UnityEngine;

public class PauseMenuDistance : MonoBehaviour
{
    public Transform head;
    private GameObject menu;
    public float spawnDistance = 3;

    private void Start()
    {
        menu = gameObject;
    }

    void Update()
    {
        Vector3 spawnPosition = head.position + new Vector3(head.forward.x, 0, head.forward.z).normalized * spawnDistance;
        spawnPosition.y = head.position.y;
        menu.transform.SetPositionAndRotation(spawnPosition, Quaternion.LookRotation(new Vector3(head.forward.x, 0, head.forward.z)));
    }
}
