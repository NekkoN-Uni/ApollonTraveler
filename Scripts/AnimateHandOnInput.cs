using UnityEngine;
using UnityEngine.InputSystem;

public class AnimateHandOnInput : MonoBehaviour
{

    // Every variable can be used in unity to connect with it's interface and objects.
    // Trigger + Grip Action
    public InputActionProperty pinchAnimationAction;
    public InputActionProperty gripAnimationAction;
    // This should have access to the animation of our hand
    public Animator handAnimator;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        // Saves the joystickValue of how much a button is pressed
        float triggerValue = pinchAnimationAction.action.ReadValue<float>();
        float gripValue = gripAnimationAction.action.ReadValue<float>();
        // This sets the joystickValue of the animation amount.
        handAnimator.SetFloat("Trigger", triggerValue);
        handAnimator.SetFloat("Grip", gripValue);
    }
}
