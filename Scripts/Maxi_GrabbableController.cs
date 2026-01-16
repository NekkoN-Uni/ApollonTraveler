using UnityEngine;

public class Maxi_GrabbableController : MonoBehaviour
{
    internal Rigidbody rb;
    //private new Collider collider;

    private bool originalIsKinematic/*, originalColliderTrigger*/;
    private Transform originalParent;

    private static readonly uint ANIMATION_STEPS = 10;
    private uint passedAnimationSteps;

    private bool runAnimation = false;
    // Position
    private Maxi_TargetPositionController tpc = null;
    private Vector3 targetPosition, directionalVector;
    // Rotation
    private Quaternion targetRotation;
    private float rotationMaxAngle;
    // Scale
    private Vector3 originalScale, scale;

    // For starting score counter
    public static bool isScoreNotStarted { get; internal set; } = true;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        //collider = GetComponent<Collider>();
        originalIsKinematic = rb.isKinematic;
        if (transform.parent != null)
            originalParent = transform.parent.transform;
        else
            originalParent = null;
        //originalColliderTrigger = collider.isTrigger;
        originalScale = transform.localScale;
    }

    void FixedUpdate()
    {
        if (runAnimation)
        {
            if (++passedAnimationSteps < ANIMATION_STEPS)
            {
                transform.position += directionalVector;
                transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationMaxAngle);
                transform.localScale += scale;
            }
            else
            {
                transform.SetPositionAndRotation(targetPosition, targetRotation);
                transform.localScale = Vector3.one;
                runAnimation = false;

                if (GetComponent<Collider>() is MeshCollider m && m.enabled)
                {
                    // Has to reload MeshCollider sometimes for some reason
                    m.enabled = false;
                    m.enabled = true;
                }
            }
        }
    }

    public void Grab(Transform newParent)
    {
        CancelAnimation();
        transform.SetParent(newParent);
        rb.isKinematic = true;
        // controllerTransform.localScale = originalScale;

        // start score when first grabbable is picked up
        if (isScoreNotStarted)
        {
            isScoreNotStarted = false;
			foreach (Maxi_OptionsController o in FindObjectsByType<Maxi_OptionsController>(FindObjectsSortMode.None))
				o.StartScore();
        }
	}

    public void Release(Vector3 velocity, Vector3 angularVelocity)
    {
        transform.SetParent(originalParent);
        rb.isKinematic = originalIsKinematic;
        rb.linearVelocity = velocity;
        rb.angularVelocity = angularVelocity;
    }

    public bool StartPlacementAnimation(Transform target)
    {
        tpc = target.GetComponent<Maxi_TargetPositionController>();
        if (tpc != null && tpc.enabled && !tpc.isOccupied)
        {
            tpc.isOccupied = true;
            rb.isKinematic = true;
            transform.SetParent(target);
            // Position
            targetPosition = target.position;
            directionalVector = (targetPosition - transform.position) / ANIMATION_STEPS;
            // Rotation
            targetRotation = target.rotation;
            rotationMaxAngle = Quaternion.Angle(transform.rotation, target.transform.rotation) / ANIMATION_STEPS;
            // Scale
            scale = new((1f - transform.localScale.x) / ANIMATION_STEPS, (1f - transform.localScale.y) / ANIMATION_STEPS, (1f - transform.localScale.z) / ANIMATION_STEPS);
            runAnimation = true;

            passedAnimationSteps = 0;

            return true;
        }
        else
            return false;
    }

    public void CancelAnimation()
    {
        runAnimation = false;
        rb.isKinematic = originalIsKinematic;

        if (tpc != null)
        {
            tpc.isOccupied = false;
            tpc = null;
        }
    }
}