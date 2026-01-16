using DialogueEditor;
using System;
using System.Globalization;
using UnityEditor;
using UnityEngine;

#if UNITY_EDITOR
[CustomEditor(typeof(NPCControls))]
public class EnumNPCControls : Editor
{
    private NPCControls myTarget;
    private bool[] foldouts;
    private bool AllActionsFoldout;

    private void OnEnable()
    {
        myTarget = (NPCControls)target;
        AllActionsFoldout = true;
        foldouts = new bool[myTarget.Actions.Length];
        for (int i = 0; i < foldouts.Length; i++)
        {
            foldouts[i] = true;
        }
    }

    public override void OnInspectorGUI()
    {
        Rect rect;

        myTarget = (NPCControls)target;
        if (myTarget.Actions.Length != foldouts.Length)
        {
            foldouts = new bool[myTarget.Actions.Length];
            for (int i = 0; i < foldouts.Length; i++)
            {
                foldouts[i] = true;
            }
        }

        rect = EditorGUILayout.GetControlRect();
        myTarget.StartPosition = EditorGUI.Vector3Field(rect, "Start Position", myTarget.StartPosition);
        GenerateContextMenu(rect);

        EditorGUILayout.Space();
        AllActionsFoldout = EditorGUILayout.Foldout(AllActionsFoldout, "Actions", true);

        if (AllActionsFoldout)
        {
            EditorGUI.indentLevel++;

            for (int i = 0; i < myTarget.Actions.Length; i++)
            {
                foldouts[i] = EditorGUILayout.Foldout(foldouts[i], $"Action {i + 1}", true);

                if (foldouts[i])
                {
                    EditorGUI.indentLevel++;

                    myTarget.Actions[i].ActionType = (EActionType)EditorGUILayout.EnumPopup("Action", myTarget.Actions[i].ActionType);
                    if (myTarget.Actions[i].ActionType == EActionType.Move)
                    {
                        myTarget.Actions[i].Coordinates = EditorGUILayout.Vector3Field("Coordinates", myTarget.Actions[i].Coordinates);
                        rect = GUILayoutUtility.GetLastRect();
                        GenerateContextMenu(rect, i);
                    }

                    if (myTarget.Actions[i].ActionType == EActionType.Dialog)
                    {
                        myTarget.Actions[i].dialog.germanDialog = (NPCConversation)EditorGUILayout.ObjectField("German Dialog", myTarget.Actions[i].dialog.germanDialog, typeof(NPCConversation), true);
                        myTarget.Actions[i].dialog.englishDialog = (NPCConversation)EditorGUILayout.ObjectField("English Dialog", myTarget.Actions[i].dialog.englishDialog, typeof(NPCConversation), true);
                    }

                    if (myTarget.Actions[i].ActionType == EActionType.Grab)
                    {
                        myTarget.Actions[i].grab.TrigerZone = (GameObject)EditorGUILayout.ObjectField("Trigger Zone", myTarget.Actions[i].grab.TrigerZone, typeof(GameObject), true);
                        myTarget.Actions[i].grab.GrabberObject = (GameObject)EditorGUILayout.ObjectField("Grabber Object", myTarget.Actions[i].grab.GrabberObject, typeof(GameObject), true);
                    }

                    if (myTarget.Actions[i].ActionType == EActionType.Sit)
                    {
                        myTarget.Actions[i].sit.LKW = (GameObject)EditorGUILayout.ObjectField("LKW", myTarget.Actions[i].sit.LKW, typeof(GameObject), true);
                    }

                    if (myTarget.Actions[i].ActionType == EActionType.Wait)
                    {
                        myTarget.Actions[i].waitTime = EditorGUILayout.FloatField("Wait Time", myTarget.Actions[i].waitTime);
                    }

                    GUILayout.BeginHorizontal();
                    GUILayout.Space(30);
                    if (GUILayout.Button("↑", GUILayout.ExpandWidth(false)))
                    {
                        MoveAction(myTarget, i, i - 1);
                    }

                    if (GUILayout.Button("↓", GUILayout.ExpandWidth(false)))
                    {
                        MoveAction(myTarget, i, i + 1);
                    }
                    GUILayout.EndHorizontal();

                    EditorGUI.indentLevel--;
                    EditorGUILayout.Space();
                }

            }

            GUILayout.BeginHorizontal();

            if (GUILayout.Button("Add New Action"))
            {
                Array.Resize(ref myTarget.Actions, myTarget.Actions.Length + 1);
                myTarget.Actions[myTarget.Actions.Length - 1] = new Action();
                Array.Resize(ref foldouts, foldouts.Length + 1);
                foldouts[foldouts.Length - 1] = true;
            }

            if (GUILayout.Button("Delete Last Action"))
            {
                if (myTarget.Actions.Length > 0)
                {
                    Array.Resize(ref myTarget.Actions, myTarget.Actions.Length - 1);
                    Array.Resize(ref foldouts, foldouts.Length - 1);
                }

            }

            GUILayout.EndHorizontal();

            EditorGUI.indentLevel--;
            EditorGUILayout.Space();
        }
        EditorGUILayout.Space();

        myTarget.movementSpeed = EditorGUILayout.FloatField("Movement Speed", myTarget.movementSpeed);
        myTarget.rotationSpeed = EditorGUILayout.FloatField("Rotation Speed", myTarget.rotationSpeed);
        myTarget.grabberPosition = (Transform)EditorGUILayout.ObjectField("Grabber Position", myTarget.grabberPosition, typeof(Transform), true);
        myTarget.LKWAnimator = (Animator)EditorGUILayout.ObjectField("LKW Animator", myTarget.LKWAnimator, typeof(Animator), true);

        if (GUI.changed)
        {
            EditorUtility.SetDirty(target);
        }
    }

    private void MoveAction(NPCControls target, int fromIndex, int toIndex)
    {
        Action TempAction = target.Actions[fromIndex];

        target.Actions[fromIndex] = target.Actions[toIndex];
        target.Actions[toIndex] = TempAction;
    }

    private void GenerateContextMenu(Rect rect, int index)
    {
        if (Event.current.type == EventType.ContextClick && rect.Contains(Event.current.mousePosition))
        {
            GenericMenu menu = new GenericMenu();

            menu.AddItem(new GUIContent("Copy"), false, () => CopyVectorToClipboard(index));

            if (IsClipboardValidVector3())
            {
                menu.AddItem(new GUIContent("Paste"), false, () => PasteVectorToClipboard(index));
            }
            else
            {
                menu.AddDisabledItem(new GUIContent("Paste"));
            }


            menu.ShowAsContext();
            Event.current.Use();
        }
    }

    private void GenerateContextMenu(Rect rect)
    {
        if (Event.current.type == EventType.ContextClick && rect.Contains(Event.current.mousePosition))
        {
            GenericMenu menu = new GenericMenu();

            menu.AddItem(new GUIContent("Copy"), false, () => CopyVectorToClipboard());

            if (IsClipboardValidVector3())
            {
                menu.AddItem(new GUIContent("Paste"), false, () => PasteVectorToClipboard());
            }
            else
            {
                menu.AddDisabledItem(new GUIContent("Paste"));
            }


            menu.ShowAsContext();
            Event.current.Use();
        }
    }

    private void CopyVectorToClipboard(int index)
    {
        EditorGUIUtility.systemCopyBuffer = string.Format(CultureInfo.InvariantCulture,
            "Vector3({0},{1},{2})",
            myTarget.Actions[index].Coordinates.x,
            myTarget.Actions[index].Coordinates.y,
            myTarget.Actions[index].Coordinates.z
        );
    }

    private void CopyVectorToClipboard()
    {
        EditorGUIUtility.systemCopyBuffer = string.Format(CultureInfo.InvariantCulture,
            "Vector3({0},{1},{2})",
            myTarget.StartPosition.x,
            myTarget.StartPosition.y,
            myTarget.StartPosition.z
        );
    }

    private void PasteVectorToClipboard(int index)
    {
        string clipboardText = EditorGUIUtility.systemCopyBuffer;
        myTarget.Actions[index].Coordinates = ParseVector3(clipboardText);
    }

    private void PasteVectorToClipboard()
    {
        string clipboardText = EditorGUIUtility.systemCopyBuffer;
        myTarget.StartPosition = ParseVector3(clipboardText);
    }

    private bool IsClipboardValidVector3()
    {
        string clipboardText = EditorGUIUtility.systemCopyBuffer;
        if (clipboardText == "Vector3(0,0,0)") return true;
        Vector3 parsedVector = ParseVector3(clipboardText);
        return !(parsedVector == Vector3.zero);
    }

    private Vector3 ParseVector3(string value)
    {
        value = value.Replace("Vector3(", "").Replace(")", "");
        string[] values = value.Split(',');

        if (values.Length == 3 &&
            float.TryParse(values[0], NumberStyles.Float, CultureInfo.InvariantCulture, out float x) &&
            float.TryParse(values[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float y) &&
            float.TryParse(values[2], NumberStyles.Float, CultureInfo.InvariantCulture, out float z))
        {
            return new Vector3(x, y, z);
        }

        return new Vector3(0, 0, 0);
    }
}
#endif
