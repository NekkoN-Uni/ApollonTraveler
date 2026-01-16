using TMPro;
using UnityEngine;

public class Maxi_LanguageTextHandler : MonoBehaviour
{
    protected TMP_Text uiText;
    [SerializeField]
    protected string requestedString;

    void Start()
    {
        Maxi_OptionsController.mainOptionsController.AddLanguageChangedCallback(() => OnChange());
        uiText = GetComponent<TMP_Text>();
        uiText.text = Maxi_LanguageController.GetString(requestedString);
    }

    public void OnChange()
    {
        uiText.text = Maxi_LanguageController.GetString(requestedString);
    }

    public void SetToString(string name)
    {
        requestedString = name;
        OnChange();
    }
}