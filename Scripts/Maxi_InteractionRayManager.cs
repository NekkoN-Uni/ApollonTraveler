using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Interactors.Visuals;

public class Maxi_InteractionRayManager : MonoBehaviour
{
    [SerializeField]
    private Transform controllerLeft, controllerRight;

    [SerializeField]
    private GameObject interactionRayLeft, interactionRayRight;
    private XRRayInteractor interactionRayInteractorLeft, interactionRayInteractorRight;
    private XRInteractorLineVisual interactionLineVisualLeft, interactionLineVisualRight;

    [SerializeField]
    [Tooltip("Value is only used if it is set before starting the project.")]
    private string UILayerName = "UI";

    // Button
    [SerializeField]
    private InputActionProperty btStartRayManuallyLeft, btStartRayManuallyRight;
    private bool wasPrevPressedLeft = false, wasPrevPressedRight = false;
    private bool btIsOnLeft = false, btIsOnRight = false;

    // Raycast
    private bool autoIsOnLeft = false, autoIsOnRight = false;
    private Ray ray;
    private int layerMask;

    // Start is called before the first frame update
    void Start()
    {
        layerMask = LayerMask.GetMask(UILayerName);

        interactionRayLeft.SetActive(true);
        interactionRayRight.SetActive(true);

        interactionRayInteractorLeft = interactionRayLeft.GetComponent<XRRayInteractor>();
        interactionRayInteractorLeft.enabled = false;

        interactionRayInteractorRight = interactionRayRight.GetComponent<XRRayInteractor>();
        interactionRayInteractorRight.enabled = false;

        interactionLineVisualLeft = interactionRayLeft.GetComponent<XRInteractorLineVisual>();
        interactionLineVisualLeft.enabled = false;

        interactionLineVisualRight = interactionRayRight.GetComponent<XRInteractorLineVisual>();
        interactionLineVisualRight.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        // left
        PerformCheckForInteractionRay(controllerLeft, interactionRayInteractorLeft, interactionLineVisualLeft,
            btStartRayManuallyLeft, ref wasPrevPressedLeft, ref btIsOnRight, ref autoIsOnLeft, layerMask);
        // right
        PerformCheckForInteractionRay(controllerRight, interactionRayInteractorRight, interactionLineVisualRight,
            btStartRayManuallyRight, ref wasPrevPressedRight, ref btIsOnLeft, ref autoIsOnRight, layerMask);
    }

    void PerformCheckForInteractionRay(Transform controllerTransform, XRRayInteractor interactionRayInteractor,
        XRInteractorLineVisual interactionLineVisual, InputActionProperty btStartRayManually,
        ref bool wasPrevPressed, ref bool btIsOn, ref bool autoIsOn, int layerMask)
    {
        if (btStartRayManually != null && btStartRayManually.action.IsPressed())
        // if button pressed
        {
            if (!wasPrevPressed)
            // if rising edge
            {
                if (!btIsOn)
                // if button ray is currently off
                {
                    interactionRayInteractor.enabled = true;
                    interactionLineVisual.enabled = true;
                    btIsOn = true;
                    autoIsOn = false;
                }
                else
                // if button ray is currently on
                {
                    interactionRayInteractor.enabled = false;
                    interactionLineVisual.enabled = false;
                    btIsOn = false;
                }
                wasPrevPressed = true;
            }
        }
        else
        // if button not pressed
        {
            wasPrevPressed = false;

            if (!btIsOn)
            // if ray is currently not on due to button
            {
                ray = new(controllerTransform.position, controllerTransform.forward);
                if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, layerMask) && !autoIsOn)
                // if raycast hits ui element and it is not already on due to automation
                {
                    interactionRayInteractor.enabled = true;
                    interactionLineVisual.enabled = true;
                    autoIsOn = true;
                }
                else if (autoIsOn && hit.transform == null)
                // if raycast does not hit ui element and it is already on due to automation
                {
                    interactionRayInteractor.enabled = false;
                    interactionLineVisual.enabled = false;
                    autoIsOn = false;
                }
            }
        }
    }
}