using System.Collections.Generic;
using UnityEngine;

public class Maxi_HandTrigger : MonoBehaviour
{
    internal List<GameObject> collisions = new();

    [SerializeField]
    private Renderer r;
    [SerializeField]
    private bool useHighlighting = true;
    [SerializeField]
    [Tooltip("Only used when useHighlighting is set to true.")]
    private Color col;

    internal void OnTriggerEnter(Collider other)
    {
        if (!collisions.Contains(other.gameObject) && other.GetComponent<Maxi_GrabbableController>() != null)
        {
            collisions.Add(other.gameObject);
            if (useHighlighting && r != null)
                Maxi_Highlighting.Highlight(r, col);
        }
    }

    internal void OnTriggerExit(Collider other)
    {
        if (collisions.Contains(other.gameObject))
        {
            collisions.Remove(other.gameObject);
            if (useHighlighting && r != null && collisions.Count == 0)
                Maxi_Highlighting.Unhighlight(r);
        }
    }

    public bool IsInTrigger(GameObject other)
    {
        return collisions.Contains(other);
    }
}
