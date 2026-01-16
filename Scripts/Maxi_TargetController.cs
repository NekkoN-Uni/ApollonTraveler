using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class Maxi_TargetController : MonoBehaviour
{
    [SerializeField]
    [Tooltip("Leave empty if children are Target Positions")]
    private Maxi_TargetPositionController[] targetPositions;

    private List<Maxi_TargetPositionController> currentTargets;
    private Maxi_TargetPositionController activeTarget;
    private Renderer[] activeRenderers;

    [SerializeField]
    private Color highlightingColor = new(0xFC, 0xA8, 0x02);

    // Start is called before the first frame update
    void Start()
    {
        if (targetPositions.Length == 0)
            targetPositions = GetComponentsInChildren<Maxi_TargetPositionController>();

        foreach (Maxi_TargetPositionController targetPosition in targetPositions)
            targetPosition.enabled = false;

        RunTargets();
    }

    // Update is called once per frame
    void Update()
    {
        if (activeTarget != null && activeTarget.isOccupied)
            if (currentTargets.Count > 0)
                GetNextTarget();
            else
            {
                activeTarget = null;
                Array.ForEach(activeRenderers, ar => Maxi_Highlighting.Unhighlight(ar));
                activeRenderers = null;
                Maxi_GameController.Finished();
            }
    }

    void RunTargets()
    {
        currentTargets = new List<Maxi_TargetPositionController>(targetPositions);
        Maxi_GameController.AddTargets((uint)currentTargets.Count);
        GetNextTarget();
    }

    void GetNextTarget()
    {
        if (activeRenderers != null)
            Array.ForEach(activeRenderers, ar => Maxi_Highlighting.Unhighlight(ar));
        (activeTarget = currentTargets[Random.Range(0, currentTargets.Count)]).enabled = true;
        activeRenderers = activeTarget.GetComponent<Maxi_TargetPositionController>().targetObjects.Select(to => to.GetComponent<Renderer>()).ToArray();
        currentTargets.Remove(activeTarget);
        Maxi_GameController.NextTarget();
        Maxi_GameController.SetTargetName(activeTarget.name);
        Array.ForEach(activeRenderers, ar => Maxi_Highlighting.Highlight(ar, highlightingColor));
    }
}
