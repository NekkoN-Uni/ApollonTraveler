using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

public class Maxi_Grabber : MonoBehaviour
{
    private Maxi_Tracker positions, rotations;

    private bool prevPressed = false;

    [SerializeField]
    private ushort trackedFixedUpdatePositions = 15;
    [SerializeField]
    private ushort trackedFixedUpdateRotations = 4;
    [SerializeField]
    private ushort thresholdDiffFramesPositions = 2;
    [SerializeField]
    private ushort thresholdDiffFramesRotations = 2;

    [SerializeField]
    private InputActionProperty grab;

    [SerializeField]
    private Transform objectHolder;

    private GameObject[] objectsOfType;
    private GameObject closestObjectOfType;
    private float closestDistance, distance;

    private GameObject grabbable = null;
    private Maxi_GrabbableController grabbableController;

    private GameObject targetPosition;

    [SerializeField]
    private float throwingStrength = 10f;

    private Maxi_Grabber[] otherGrabbers;
    private Maxi_HandTrigger handCollisions;

    [SerializeField]
    internal float positionChangingThreshold = .025f;
    [SerializeField]
    internal float rotationChangingThreshold = 10f;
    private Vector3 velocity, angularVelocity;

    private readonly List<UnityAction<bool>> objectPositionedCallbacks = new();
    private List<GameObject> correctlyPlacedObjects;

    [SerializeField]
    private Christopher_GameEnding christopherGameEnding;

    private void Start()
    {
        positions = new(trackedFixedUpdatePositions, thresholdDiffFrames: thresholdDiffFramesPositions);
        rotations = new(trackedFixedUpdateRotations, thresholdDiffFrames: thresholdDiffFramesRotations);
        otherGrabbers = FindObjectsByType<Maxi_Grabber>(FindObjectsSortMode.None).Where(g => g != this && g.enabled).ToArray();
        correctlyPlacedObjects = new();
        try
        {
            handCollisions = GetComponentInChildren<Maxi_HandTrigger>();
        }
        catch (System.NullReferenceException)
        {
            Debug.Log("Not Found");
            // ignore
        }
    }

    private void FixedUpdate()
    {
        if (grabbable != null)
        {
            positions.Add(grabbable.transform.position);
            rotations.Add(grabbable.transform.rotation.eulerAngles);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!prevPressed && grab.action.IsPressed())
        {
            OnButtonPressed();
            prevPressed = true;
        }
        else if (prevPressed && !grab.action.IsPressed())
        {
            OnButtonReleased();
            prevPressed = false;
        }
    }

    void OnButtonPressed()
    {
        if (grabbable == null)
        {
            FindClosestGrabbableInCollider();

            if (grabbable != null)
            {
                otherGrabbers.Where(g => g.grabbable == grabbable).ToList().ForEach(g => g.grabbable = null);
                grabbableController = grabbable.GetComponent<Maxi_GrabbableController>();
                GrabObject();
            }
            else
                grabbable = null;
        }
    }

    void OnButtonReleased()
    {
        if (grabbable != null)
        {
            ReleaseObject();
        }
    }

    void FindClosestGrabbable()
    {
        grabbable = FindClosestWith<Maxi_GrabbableController>();
    }

    void FindClosestGrabbableInCollider()
    {
        FindClosestGrabbable();

        if (grabbable != null && handCollisions != null && !handCollisions.IsInTrigger(grabbable))
            grabbable = null;
    }

    bool? FindClosestTargetPosition()
    {
        Maxi_DifficultyManager.DifficultyInformation di = Maxi_DifficultyManager.GetActiveDifficultyInformation();
        targetPosition = FindClosestWith<Maxi_TargetPositionController>(di.maxDistance, di.maxAngle, grabbable);
#pragma warning disable UNT0008 // Null propagation on Unity objects // should not be a problem here
        return targetPosition?.GetComponent<Maxi_TargetPositionController>().targetObjects.Contains(grabbable);
#pragma warning restore UNT0008 // Null propagation on Unity objects
    }

    GameObject FindClosestWith<T>(float maxDistance = float.MaxValue, float maxAngle = 360f, GameObject grabbable = null) where T : MonoBehaviour
    {
        objectsOfType = FindObjectsByType(typeof(T), FindObjectsSortMode.None).Select(tpc => ((T)tpc).gameObject).ToArray();
        closestDistance = float.MaxValue;
        closestObjectOfType = null;

        foreach (GameObject objectOfType in objectsOfType)
        {
            if (grabbable != null)
                distance = Vector3.Distance(objectOfType.transform.position, grabbable.transform.position);
            else
                distance = Vector3.Distance(objectOfType.transform.position, transform.position);

            if (distance <= maxDistance && distance < closestDistance && Quaternion.Angle(objectOfType.transform.rotation, grabbable != null ? grabbable.transform.rotation : transform.rotation) <= maxAngle)
            {
                if (grabbable != null)
                {
                    Maxi_TargetPositionController tpc = objectOfType.GetComponent<Maxi_TargetPositionController>();
                    if (tpc == null || tpc.isOccupied)
                        continue;
                }

                closestObjectOfType = objectOfType;
                closestDistance = distance;
            }
        }

        return closestObjectOfType;
    }

    void GrabObject()
    {
        grabbableController.Grab(objectHolder);
        bool? objectResult = FindClosestTargetPosition();
        int index = correctlyPlacedObjects.FindIndex(x => x == targetPosition);
        if (objectResult != null && index >= 0)
        {
            correctlyPlacedObjects.RemoveAt(correctlyPlacedObjects.FindIndex(x => x == targetPosition));
            christopherGameEnding.decreaseCounter();
        }
    }

    void ReleaseObject()
    {
        bool? objectResult = FindClosestTargetPosition();
        if (objectResult != null)
        {
            if (objectResult == true)
            {
                if (!correctlyPlacedObjects.Contains(targetPosition))
                {
                    christopherGameEnding.increaseCounter();
                    Debug.Log("counter ++");
                    NotifyObjectPositioned(true);
                    correctlyPlacedObjects.Add(targetPosition);

                }
            }
            else
                NotifyObjectPositioned(false);
            grabbableController.StartPlacementAnimation(targetPosition.transform);
        }
        else
        {
            velocity = GetVelocity();
            angularVelocity = GetAngularVelocity();

            grabbableController.Release(velocity, angularVelocity);
        }
        grabbable = null;
        positions.Clear();
        rotations.Clear();
    }

    public Vector3 GetVelocity()
    {
        return positions.GetDiff(positionChangingThreshold) * throwingStrength;
    }

    public Vector3 GetAngularVelocity()
    {
        return rotations.GetDiff(rotationChangingThreshold) * throwingStrength;
    }

    public void AddObjectPositionedCallback(UnityAction<bool> action)
    {
        objectPositionedCallbacks.Add(action);
    }

    public bool RemoveLanguageChangedCallback(UnityAction<bool> action)
    {
        return objectPositionedCallbacks.Remove(action);
    }

    public int RemoveAllLanguageChangedCallback(UnityAction<bool> action)
    {
        return objectPositionedCallbacks.RemoveAll(a => a == action);
    }

    private void NotifyObjectPositioned(bool isCorrect)
    {
        foreach (UnityAction<bool> action in objectPositionedCallbacks)
            action(isCorrect);
    }
}