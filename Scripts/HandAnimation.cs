using UnityEngine;
using UnityEngine.InputSystem;

public class HandAnimation : MonoBehaviour
{
    public InputActionProperty HandTriget;
    public Animator HandAnimator;

    // Update is called once per frame
    void Update()
    {
        HandAnimator.SetFloat("Trigger", HandTriget.action.ReadValue<float>());
    }
}
