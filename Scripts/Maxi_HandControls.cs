using UnityEngine;
using UnityEngine.InputSystem;

public class Maxi_HandControls : MonoBehaviour
{
    public InputActionProperty gripAction;
    public InputActionProperty triggerAction;
    public Animator HandAnimator;

    // Update is called once per frame
    void Update()
    {
        HandAnimator.SetFloat("Grip", gripAction.action.ReadValue<float>());
        HandAnimator.SetFloat("Trigger", triggerAction.action.ReadValue<float>());
    }
}
