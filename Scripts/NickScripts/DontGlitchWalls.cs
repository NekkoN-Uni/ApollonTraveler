using UnityEngine;
using Unity.XR.CoreUtils;

[RequireComponent(typeof(XROrigin))]
public class XRHeadCollisionBlocker : MonoBehaviour
{
    public LayerMask wallMask;
    public float headRadius = 0.15f; // ungefähre Kopfradius
    public float wallBuffer = 0.1f; // kleiner Sicherheitsabstand

    private XROrigin xrOrigin;
    private Transform cam;
    private Vector3 lastSafeRigPos;

    void Start()
    {
        xrOrigin = GetComponent<XROrigin>();
        cam = xrOrigin.Camera.transform;
        lastSafeRigPos = transform.position;
    }

    void LateUpdate()
    {
        Vector3 headWorldPos = cam.position;

        // Prüfe, ob der Kopf in einer Wand steckt
        if (Physics.CheckSphere(headWorldPos, headRadius, wallMask))
        {
            // Wenn ja: versuche, das Rig leicht zurückzusetzen
            Vector3 rigToHead = headWorldPos - transform.position;
            Vector3 backDir = -rigToHead.normalized;

            // Raycast rückwärts – bis wir außerhalb der Wand sind
            if (Physics.Raycast(headWorldPos, backDir, out RaycastHit hit, rigToHead.magnitude + 1f, wallMask))
            {
                Vector3 correction = hit.point + backDir * (headRadius + wallBuffer);
                Vector3 rigCorrection = correction - rigToHead;
                transform.position = rigCorrection;
            }
            else
            {
                // Kein Hit: einfach auf letzte sichere Position zurücksetzen
                transform.position = lastSafeRigPos;
            }
        }
        else
        {
            // Position war sicher
            lastSafeRigPos = transform.position;
        }
    }

    void OnDrawGizmosSelected()
    {
        if (xrOrigin == null || xrOrigin.Camera == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(xrOrigin.Camera.transform.position, headRadius);
    }
}
