using TMPro;
using UnityEngine;

public class Maxi_GameController : MonoBehaviour
{
    [SerializeField]
    private TMP_Text targetNumText, nextTargetText;

    private static uint targets, finished;
    private static string targetName;

    private static bool change, isFinished;

    // Start is called before the first frame update
    public Maxi_GameController()
    {
        Reset();
        isFinished = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (change && targetNumText != null && nextTargetText != null)
        {
            if (isFinished)
            {
                targetNumText.SetText(string.Empty);
                nextTargetText.SetText("Finished!");
            }
            else if (targets == 0)
            {
                targetNumText.SetText(string.Empty);
                nextTargetText.SetText("No targets");
            }
            else
            {
                targetNumText.SetText($"Target {finished}/{targets}");
                nextTargetText.SetText(targetName != null ? $"Target: {targetName}" : string.Empty);
            }
            change = false;
        }
    }

    public static void Reset()
    {
        targets = finished = 0;
        targetName = string.Empty;
        change = true;
    }

    public static void AddTargets(uint amount)
    {
        targets += amount;
        change = true;
    }

    public static void NextTarget(uint amount = 1)
    {
        if (targets < finished + amount)
            finished = targets;
        else
            finished += amount;
        change = true;
    }

    public static void SetTargetName(string name)
    {
        targetName = name;
        change = true;
    }

    public static void Finished()
    {
        finished = targets;
        change = true;
        isFinished = true;
    }
}
