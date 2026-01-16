using UnityEngine;

public class Maxi_Highlighting : MonoBehaviour
{
    public static void Highlight(Renderer r, Color c)
    {
        foreach (Material mat in r.materials)
        {
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", c);
        }
    }

    public static void Unhighlight(Renderer r)
    {
        foreach (Material mat in r.materials)
        {
            mat.DisableKeyword("_EMISSION");
        }
    }
}
