using UnityEngine;
using UnityEngine.InputSystem;

public class RayControls : MonoBehaviour
{
    public InputActionProperty primaryButton;
    public InputActionProperty secondaryButton;

    public GameObject InterectionRay;
    public GameObject TeleportRay;

    private bool primaryButtonIsClicked;
    private bool secondaryButtonIsClicked;

    // Start is called before the first frame update
    void Start()
    {
        InterectionRay.SetActive(false);
        TeleportRay.SetActive(false);

        primaryButtonIsClicked = false;
        secondaryButtonIsClicked = false;
    }

    void Update()
    {
        if (primaryButtonIsClicked != (primaryButton.action.ReadValue<float>() == 1f))
        {
            primaryButtonIsClicked = !primaryButtonIsClicked;
            if (primaryButtonIsClicked)
            {
                InterectionRay.SetActive(!InterectionRay.activeSelf);
                TeleportRay.SetActive(false);
            }
        }

        if (secondaryButtonIsClicked != (secondaryButton.action.ReadValue<float>() == 1f))
        {
            secondaryButtonIsClicked = !secondaryButtonIsClicked;
            if (secondaryButtonIsClicked)
            {
                InterectionRay.SetActive(false);
                TeleportRay.SetActive(!TeleportRay.activeSelf);
            }
        }
    }
}
