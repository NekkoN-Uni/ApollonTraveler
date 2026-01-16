using DialogueEditor;
using System;
using System.Collections;
using UnityEngine;

[Serializable]
public struct Action
{
    public EActionType ActionType;
    public Vector3 Coordinates;
    [SerializeField] public Dialog dialog;
    [SerializeField] public Grab grab;
    [SerializeField] public Sit sit;
    public float waitTime;

}

[Serializable]
public struct Dialog
{
    public NPCConversation germanDialog;
    public NPCConversation englishDialog;
}

[Serializable]
public struct Grab
{
    public GameObject TrigerZone;
    public GameObject GrabberObject;

    [HideInInspector]
    public TriggerAreaForNPC script;
}

[Serializable]
public struct Sit
{
    public GameObject LKW;
}

public enum EActionType
{
    Move,
    Dialog,
    Grab,
    Sit,
    Wait
}

public class NPCControls : MonoBehaviour
{
    public Vector3 StartPosition;
    [SerializeField] public Action[] Actions;

    public float movementSpeed = 5f;
    public float rotationSpeed = 5f;
    public Transform grabberPosition;
    public Animator LKWAnimator;

    private int CurrentAction;
    private Animator animator;
    private bool IsAction;
    private float actionStartTime;

    IEnumerator WaitForTime(float time)
    {
        yield return new WaitForSeconds(time);
    }

    void Start()
    {
        animator = GetComponent<Animator>();

        transform.localPosition = StartPosition;
        CurrentAction = 0;
        IsAction = false;
        actionStartTime = Time.time;

        for (int i = 0; i < Actions.Length; i++)
        {
            if (Actions[i].ActionType == EActionType.Grab)
            {
                Actions[i].grab.script = Actions[i].grab.TrigerZone.AddComponent<TriggerAreaForNPC>();
                Actions[i].grab.script.targetObject = Actions[i].grab.GrabberObject;
            }
        }
        StartDialog();
    }

    void FixedUpdate()
    {
        
    }

    private void Move()
    {
        animator.SetTrigger("Walk");

        Vector3 direction = (Actions[CurrentAction].Coordinates - transform.localPosition).normalized;
        transform.rotation = Quaternion.LookRotation(Vector3.RotateTowards(transform.forward, direction, rotationSpeed * Time.deltaTime, 0.0f));

        transform.localPosition = Vector3.MoveTowards(transform.localPosition, Actions[CurrentAction].Coordinates, movementSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.localPosition, Actions[CurrentAction].Coordinates) < 0.1f)
        {
            NextAction();
        }
    }

    public void Dialog()
    {
        animator.SetTrigger("Idle");
        if (!IsAction)
        {
            StartDialog();

            IsAction = true;
        }
    }

    public void Grab()
    {
        if (Actions[CurrentAction].grab.script.IsTargetInTrigger())
        {


            if (!IsAction)
            {
                animator.SetTrigger("TakeRight");
                IsAction = true;
                Actions[CurrentAction].grab.GrabberObject.transform.SetParent(grabberPosition, true);
                Actions[CurrentAction].grab.GrabberObject.transform.localScale = new Vector3(0.008f, 0.008f, 0.008f);
                Actions[CurrentAction].grab.GrabberObject.transform.localPosition = new Vector3(0.00109999999f, 0.00200000009f, 0.00540000014f);

                try
                {
                    Actions[CurrentAction].grab.GrabberObject.GetComponent<Rigidbody>().useGravity = false;
                    Actions[CurrentAction].grab.GrabberObject.GetComponent<Rigidbody>().isKinematic = true;
                    Actions[CurrentAction].grab.GrabberObject.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezePosition | RigidbodyConstraints.FreezeRotation;
                }
                catch (System.Exception)
                {

                }

            }

        }
        else if (!IsAction)
        {
            animator.SetTrigger("Idle");
        }
        else
        {
            animator.SetTrigger("TakeRight");
        }
    }

    public void Sit()
    {
        if (!IsAction)
        {
            Transform LKWOpenPosition = Actions[CurrentAction].sit.LKW.transform.Find("SitPosition");
            Quaternion sitRotation = Quaternion.Euler(0f, Actions[CurrentAction].sit.LKW.transform.rotation.eulerAngles.y - 90f, 0f);
            LKWAnimator = Actions[CurrentAction].sit.LKW.GetComponent<Animator>();

            if (Vector3.Distance(transform.position, LKWOpenPosition.position) > 0.1f)
            {
                Action action = new Action();
                action.ActionType = EActionType.Move;
                action.Coordinates = LKWOpenPosition.position;
                Actions = InsertAction(Actions, action, CurrentAction);
            }
            else if (sitRotation != transform.rotation)
            {
                transform.rotation = Quaternion.RotateTowards(transform.rotation, sitRotation, Time.deltaTime * rotationSpeed * 30f);
                animator.SetTrigger("Idle");
            }
            else
            {
                animator.SetTrigger("Sit");
                LKWAnimator.SetTrigger("LeftDoorOpen");
            }
        }
        else
        {
            Vector3 sitLocation = new Vector3(0.6f, -0.47f, -2.96f);
            Quaternion sitRotation = Quaternion.Euler(0f, Actions[CurrentAction].sit.LKW.transform.rotation.eulerAngles.y + 180f, 0f);

            if (sitRotation != transform.rotation)
            {
                transform.rotation = Quaternion.RotateTowards(transform.rotation, sitRotation, Time.deltaTime * rotationSpeed * 30f);
                animator.SetTrigger("Idle");
            }
            if (Vector3.Distance(transform.localPosition, sitLocation) > 0.1f)
            {
                transform.localPosition = Vector3.MoveTowards(transform.localPosition, sitLocation, Time.deltaTime * 4f);
            }
            else
            {
                LKWAnimator.SetTrigger("LeftDoorClose");
            }


        }
    }

    public void Wait()
    {
        AnimatorStateInfo animationInfo = animator.GetCurrentAnimatorStateInfo(0);
        if (!animationInfo.IsName("Sit down"))
        {
            animator.SetTrigger("Idle");
        }

        if (Actions[CurrentAction].waitTime != 0 && Time.time - actionStartTime > Actions[CurrentAction].waitTime)
        {
            NextAction();
        }
    }

    public void NextAction()
    {
        actionStartTime = Time.time;
        IsAction = false;
        CurrentAction++;
        if (CurrentAction >= Actions.Length)
        {
            animator.SetTrigger("Idle");
        }

    }

    public void SitInLKW()
    {
        transform.parent = Actions[CurrentAction].sit.LKW.transform;

        IsAction = true;
    }

    private Action[] InsertAction(Action[] array, Action action, int index)
    {
        Action[] newArray = new Action[array.Length + 1];

        for (int i = 0; i < index; i++)
        {
            newArray[i] = array[i];
        }

        newArray[index] = action;

        for (int i = index; i < array.Length; i++)
        {
            newArray[i + 1] = array[i];
        }

        return newArray;
    }

    public void StartDialog()
    {
        if (Maxi_LanguageController.ActiveLanguage == "German")
        {
            ConversationManager.Instance.StartConversation(Actions[0].dialog.germanDialog);
        }
        else if (Maxi_LanguageController.ActiveLanguage == "English")
        {
            ConversationManager.Instance.StartConversation(Actions[CurrentAction].dialog.englishDialog);
        }
        else
        {
            ConversationManager.Instance.StartConversation(Actions[CurrentAction].dialog.germanDialog);
            Debug.Log("Language wasn't found");
        }
    }
}
