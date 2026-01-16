using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

public class HoverDescription : MonoBehaviour
{
    [System.Serializable]
    public class ObjectDescription
    {
        public GameObject obj;
        public string title; // Titel des Objekts
        public string description; // Beschreibung des Objekts
    }

    public List<ObjectDescription> objectDescriptions; // Liste der Objekte und Beschreibungen
    public GameObject descriptionPanel; // Das UI-Panel für die Beschreibung
    public TMP_Text objectText; // Das Text-Element für den Objektnamen
    public TMP_Text descriptionText; // Das Text-Element für die Beschreibung
    public Transform controllerTransform; // Der XR-Controller
    public float hoverDelay = 1.0f; // Verzögerung in Sekunden

    private Coroutine hoverCoroutine;
    private GameObject currentObject; // Das aktuell ausgewählte Objekt
    private bool isPanelVisible = false; // Status des Panels
    private bool previousButtonState = false; // Vorheriger Zustand der Taste

    public Vector2 panelSize = new Vector2(50, 50); // Standardgröße des Panels

    [SerializeField]
    private InputActionProperty showDescription;

    void Start()
    {
        descriptionPanel.SetActive(false); // Panel zu Beginn deaktivieren
        descriptionPanel.GetComponent<RectTransform>().sizeDelta = panelSize; // Panelgröße anpassen

        //BoxCollider collider;
        //descriptionPanel.GetComponent<BoxCollider>().size;
    }

    void Update()
    {
        // Überprüfen, ob die Y-Taste gedrückt wird
        if (showDescription.action.IsPressed())
        {
            if (!previousButtonState)
            {
                //Debug.Log("Y Gedrückt");

                // Überprüfen, ob der Controller auf ein Objekt zeigt
                Ray ray = new Ray(controllerTransform.position, controllerTransform.forward);
                if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, LayerMask.GetMask("Grabbable")))
                {
                    GameObject hitObject = hit.collider.gameObject;
                    //Debug.Log("Getroffenes Objekt: " + hitObject.name);

                    // Überprüfen, ob das getroffene Objekt in der Liste der Objekte ist
                    foreach (var objDesc in objectDescriptions)
                    {
                        if (objDesc.obj == hitObject)
                        {
                            // Wenn das gleiche Objekt erneut ausgewählt wird, Panel umschalten
                            if (hitObject == currentObject)
                            {
                                isPanelVisible = !isPanelVisible;
                                descriptionPanel.SetActive(isPanelVisible);
                                //Debug.Log("hitobject=currentobject true");
                            }
                            else
                            {
                                // Anderes Objekt ausgewählt, Panel anzeigen und aktualisieren
                                currentObject = hitObject;
                                isPanelVisible = true;
                                UpdateDescriptionPanel(hitObject);
                            }
                            break;
                        }
                    }
                }
            }
            previousButtonState = true;
        }
        else
        {
            previousButtonState = false;
        }

        // Panel aktualisieren, wenn es sichtbar ist und ein aktuelles Objekt gesetzt ist
        if (isPanelVisible && currentObject != null)
        {
            UpdateDescriptionPanel(currentObject);
        }
    }

    private void UpdateDescriptionPanel(GameObject hitObject)
    {
        foreach (var objDesc in objectDescriptions)
        {
            if (objDesc.obj == hitObject)
            {
                //Debug.Log("objectdescription updated");
                objectText.text = objDesc.title; // Objekttitel setzen
                descriptionText.text = objDesc.description; // Beschreibung setzen

                //Debug.Log("Title: " + objDesc.title); // Debug-Log für den Titel
                //Debug.Log("Description: " + objDesc.description); // Debug-Log für die Beschreibung

                // Position des Panels relativ zur Weltkoordinate setzen (1 Einheit über dem Objekt)
                Vector3 panelPosition = hitObject.transform.position + Vector3.up * 1.0f;
                descriptionPanel.transform.position = panelPosition;

                // Panelgröße anpassen
                descriptionPanel.GetComponent<RectTransform>().sizeDelta = panelSize;

                // Panel zur Kamera ausrichten
                Vector3 directionToCamera = Camera.main.transform.position - descriptionPanel.transform.position;
                Quaternion rotationToCamera = Quaternion.LookRotation(directionToCamera);

                // Panel um 180 Grad um die Y-Achse drehen
                rotationToCamera *= Quaternion.Euler(0, 180, 0);

                descriptionPanel.transform.rotation = rotationToCamera;

                descriptionPanel.SetActive(true); // Panel aktivieren
                break;
            }
        }
    }
}