using UnityEngine;

public class DontDestroyScript : MonoBehaviour
{
    public static DontDestroyScript Instance { get; private set; }

    private void Awake()
    {
        // Überprüfen, ob bereits eine Instanz existiert
        if (Instance == null)
        {
            Instance = this; // Setze die Instanz auf dieses Objekt
            DontDestroyOnLoad(gameObject); // Verhindere, dass das Objekt beim Szenenwechsel zerstört wird
        }
        else
        {
            Destroy(gameObject); // Zerstöre das Duplikat
        }
    }
}
