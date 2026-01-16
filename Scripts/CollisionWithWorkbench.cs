using TMPro;
using UnityEngine;

public class CollisionWithWorkbench : MonoBehaviour
{
    private int objektAnzahl = 0;
    //public TMP_Dropdown dropdown;
    public TextMeshProUGUI textfeldName;
    public TextMeshProUGUI textfeldInfo;
    //public TextMeshProUGUI textfeldKonfigEigenschaften;

    public GameObject aktuellesObjekt = null;

    // public Material rotMaterial;
    // public Material lilaMaterial;
    // public Material grünMaterial;

    private string dtcoInfoText = "Ein DTCO (Digitaler Tachograph) ist ein elektronisches Gerät in Nutzfahrzeugen, das Fahr- und Ruhezeiten der Fahrer sowie Geschwindigkeit und Strecke aufzeichnet. Er dient der Einhaltung gesetzlicher Vorschriften und verbessert die Sicherheit im Straßenverkehr.";
    private string[] dtcoKonfig = { "Größe", "Farbe", "LKW-Marke" };


    void Start()
    {
        //dropdown.onValueChanged.AddListener(OnDropdownValueChanged);

    }

    void OnCollisionExit(Collision collision)
    {
        objektAnzahl--;
        if (objektAnzahl == 1)
        {
            aktuellesObjekt = null;
        }
    }

    void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.name != "Plane")
        {
            if (objektAnzahl == 1)
            {
                aktuellesObjekt = collision.gameObject;

                // if (aktuellesObjekt.gameObject.name == "lila")
                // {
                //     ColorChangeOnInput("rot");
                // }
                // else if (aktuellesObjekt.gameObject.name == "rot")
                // {
                //     ColorChangeOnInput("grün");
                // }

            }
            else
            {
                aktuellesObjekt = null;

            }

        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name != "Plane")
        {
            objektAnzahl++;
        }

    }

    void Update()
    {
        if (objektAnzahl == 1 && aktuellesObjekt != null)
        {
            //Debug.Log(aktuellesObjekt.name);
            textfeldName.text = aktuellesObjekt.name;
            KonfigChange(aktuellesObjekt, "Konfig1", true);
            InfoTextChange(aktuellesObjekt);
            KonfigEigenschaftenChange(aktuellesObjekt);
        }
        else if (objektAnzahl > 1)
        {
            //textfeldInfo.text = "Sie können nur ein Objekt auswählen!";
            //textfeldName.text = "Information";
            //textfeldKonfigEigenschaften.text = "";
        }
        else
        {
            //textfeldInfo.text = "Legen sie hier ein Objekt ab";
            //textfeldName.text = "Information";
            //textfeldKonfigEigenschaften.text = "";
        }
        //Debug.Log(objektAnzahl);
    }

    // private void OnDropdownValueChanged(int index)
    // {
    //     string selectedOption = dropdown.options[index].text;
    //     Debug.Log("Selected option: " + selectedOption);

    //     ColorChangeOnInput(selectedOption);
    // }

    // private void ColorChangeOnInput(string color)
    // {
    //     if (color == "rot")
    //     {
    //         aktuellesObjekt.GetComponent<Renderer>().material = rotMaterial;
    //     }
    //     else if (color == "grün")
    //     {
    //         aktuellesObjekt.GetComponent<Renderer>().material = grünMaterial;
    //     }
    //     else if (color == "lila")
    //     {
    //         aktuellesObjekt.GetComponent<Renderer>().material = lilaMaterial;
    //     }
    // }

    private void KonfigChange(GameObject parentObjekt, string childName, bool turnActive)
    {
        if (parentObjekt.name == "dtco")
        {
            Transform[] children = parentObjekt.GetComponentsInChildren<Transform>(true);

            foreach (Transform child in children)
            {
                if (child.name == childName)
                {
                    // Activate the child GameObject
                    child.gameObject.SetActive(turnActive);
                }
            }
        }
    }

    private void InfoTextChange(GameObject gameObject)
    {
        if (gameObject.name == "dtco")
        {
            textfeldInfo.text = dtcoInfoText;
        }
        else
        {
            textfeldInfo.text = "Hier könnte ihre Beschreibung stehen!";
        }
    }

    private void KonfigEigenschaftenChange(GameObject gameObject)
    {
        if (gameObject.name == "dtco")
        {
            string text = "";
            foreach (string s in dtcoKonfig)
            {
                text += s + "\n";
            }
            //textfeldKonfigEigenschaften.text = text;
        }
        else
        {
            //textfeldKonfigEigenschaften.text = "Hier könnte ihre Konfig-Möglichkeiten stehen";
        }
    }
}
