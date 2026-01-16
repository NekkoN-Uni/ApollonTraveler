using System;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Movement;
using UnityEngine.XR.Interaction.Toolkit.Utilities;

public class Maxi_HeightController : MonoBehaviour
{
	[SerializeField]
	[Tooltip("Leave empty if object IS xrOrigin")]
	private XROrigin xrOrigin;

	[SerializeField]
	private float targetSize = 3f;

	[SerializeField]
	[Tooltip("Min scale relative to initial size")]
	private float minScaleRelativeToTargetSize = .3f;
	[SerializeField]
	[Tooltip("Max scale relative to initial size")]
	private float maxScaleRelativeToTargetSize = 1.3f;

	[SerializeField]
	private float speed = .5f;

	[SerializeField]
	private InputActionProperty joystick;

	[SerializeField]
	private float threshold = .5f;

	private Vector3 minScale, maxScale;
	private float joystickValue;
	private Vector3 newScale;

	[SerializeField]
	private InputActionProperty joystickPress;
	private bool isJoystickPressed;

	[SerializeField]
	private GameObject cameraObject;//, cameraResetPosition;

	[SerializeField]
	private int framesAfterStartUntilHeightReset = 3;

	[SerializeField]
	private GameObject[] objectsToResizeForBalance;

	[SerializeField]
	private ContinuousMoveProvider continuousMoveProvider;

	// Start is called before the first frame update
	void Start()
	{
		if (minScaleRelativeToTargetSize < 0f || minScaleRelativeToTargetSize > 1f)
		{
			Debug.LogError("Min size cannot be negative or bigger than 1");
			minScaleRelativeToTargetSize = 1f;
		}
		if (maxScaleRelativeToTargetSize < 1f)
		{
			Debug.LogError("Max size cannot be smaller than 1");
			maxScaleRelativeToTargetSize = 1f;
		}

		if (xrOrigin == null)
			xrOrigin = GetComponent<XROrigin>();

		ReloadMinMax();

		isJoystickPressed = false;
	}

	// Update is called once per frame
	void Update()
	{
		// reset size in case bug with size being incredibly high or low occurs
		if (Time.frameCount == framesAfterStartUntilHeightReset)
		{
			try
			{
				//xrOrigin.controllerTransform.localScale = ScaleToHeightOf(xrOrigin.controllerTransform.localScale,
				//        cameraObject.controllerTransform.position.y, cameraResetPosition.controllerTransform.position.y);
				xrOrigin.transform.localScale = ScaleToHeightOf(xrOrigin.transform.localScale, cameraObject.transform.position.y,
						xrOrigin.GetCameraFloorWorldPosition().y);

				ReloadMinMax();
			}
			catch
			{
				// if vr glasses are not put on error occurs -> ignore
			}
		}

		joystickValue = joystick.action.ReadValue<Vector2>().y;
		if (Mathf.Abs(joystickValue) >= threshold)
		{
			Resize(joystickValue);
		}

		if (joystickPress.action.IsPressed())
		{
			if (!isJoystickPressed)
			{
				isJoystickPressed = true;

				SetScale(ScaleToHeightOf(xrOrigin.transform.localScale, cameraObject.transform.position.y,
					xrOrigin.GetCameraFloorWorldPosition().y));

				ReloadMinMax();
			}
		}
		else
		{
			//Debug.Log("Not pressed");
			isJoystickPressed = false;
		}
	}

	void Resize(float joystickValue)
	{
		newScale = (Time.deltaTime * joystickValue * speed + 1) * xrOrigin.transform.localScale;

		newScale.x = Mathf.Clamp(newScale.x, minScale.x, maxScale.x);
		newScale.y = Mathf.Clamp(newScale.y, minScale.y, maxScale.y);
		newScale.z = Mathf.Clamp(newScale.z, minScale.z, maxScale.z);

		SetScale(newScale);
	}

	void SetScale(Vector3 value)
	{
		float changeX = xrOrigin.transform.localScale.x / value.x;
		float changeY = xrOrigin.transform.localScale.y / value.y;
		float changeZ = xrOrigin.transform.localScale.z / value.z;

		foreach (GameObject go in objectsToResizeForBalance)
			go.transform.localScale = new Vector3(go.transform.localScale.x * changeX, go.transform.localScale.y * changeY, go.transform.localScale.z * changeZ);
		continuousMoveProvider.moveSpeed *= (changeX + changeY + changeZ) / 3f;

		xrOrigin.transform.localScale = value;
	}

	void ReloadMinMax()
	{
		minScale = xrOrigin.transform.localScale * minScaleRelativeToTargetSize;
		maxScale = xrOrigin.transform.localScale * maxScaleRelativeToTargetSize;
	}

	//Vector3 ScaleToHeightOf(Vector3 objectToScale_scale, float objectToPosition_position, float objectWithPosition_position)
	//{
	//    if (objectToPosition_position > 0f && objectWithPosition_position > 0f ||
	//        objectToPosition_position < 0f && objectWithPosition_position < 0f ||
	//        objectToPosition_position == 0f && objectWithPosition_position == 0f)
	//    {
	//        return objectToScale_scale * (1 -
	//            // height diff relative to current position
	//            (objectToPosition_position - objectWithPosition_position) / objectToPosition_position);
	//    }
	//    else
	//    {
	//        Debug.LogError("To position and with position have to be either both positive, negative or 0!\nResizing by changing scale is not possible otherwise!");
	//        return objectToScale_scale;
	//    }
	//}


	Vector3 ScaleToHeightOf(Vector3 objectToScale_scale, float cameraPositionY, float floorPositionY)
	{
		Debug.Log("Scaling");
		Debug.Log("objectToScale_scale: " + objectToScale_scale);
		Debug.Log("cameraPositionY: " + cameraPositionY);
		Debug.Log("floorPositionY: " + floorPositionY);
		Debug.Log("--------------------------------");
		return objectToScale_scale * targetSize / Math.Abs(cameraPositionY - floorPositionY);
	}
}
