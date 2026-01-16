using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Movement;

public class Cansel_OptionsToggle : MonoBehaviour
{

    [SerializeField]

    private Transform head;

    [SerializeField]

    private InputActionProperty pauseLevelToggle;

    [SerializeField]

    private GameObject menu;

    [SerializeField]

    private GameObject xrOrigin;

    private ContinuousMoveProvider cmp;

    private float originalSpeed;

    [SerializeField]

    private float menuDistance = 3;

    private readonly List<UnityAction<bool>> optionsEvents = new();

    public bool IsPaused { get; private set; } = false;

    [SerializeField]

    private uint framesUntilReset = 4;

    private uint framesPassed;

    private void Start()
    {

        menu.SetActive(false);

        cmp = xrOrigin.GetComponent<ContinuousMoveProvider>();

        framesPassed = framesUntilReset;

    }

    void Update()
    {

        if (++framesPassed == uint.MaxValue) // if overflow
        {
            framesPassed = framesUntilReset;
        }

        if (pauseLevelToggle.action.IsPressed())
        {
            if (framesPassed >= framesUntilReset)
            {
                if (IsPaused)
                {
                    cmp.moveSpeed = originalSpeed;
                    menu.SetActive(false);
                    IsPaused = false;
                }
                else
                {
                    originalSpeed = cmp.moveSpeed;
                    cmp.moveSpeed = 0;
                    menu.transform.SetPositionAndRotation(head.position + new Vector3(head.forward.x, 0f, head.forward.z).normalized * menuDistance,
                        Quaternion.LookRotation(new Vector3(head.forward.x, 0f, head.forward.z)));
                    menu.SetActive(true);
                    IsPaused = true;
                }
                OnOptionsEvent(IsPaused);
            }
            framesPassed = 0;
        }
    }

    private void OnOptionsEvent(bool isBeingOpened)
    {
        foreach (UnityAction<bool> action in optionsEvents)
            action(isBeingOpened);
    }

    public void AddOptionsEvent(UnityAction<bool> e)
    {
        optionsEvents.Add(e);
    }

    public void RemoveOptionsEvent(UnityAction<bool> e)
    {
        optionsEvents.Remove(e);
    }
}