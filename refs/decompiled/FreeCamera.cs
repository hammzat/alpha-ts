using UnityEngine;

public class FreeCamera : MonoBehaviour
{
	public bool enableInputCapture = true;

	public bool holdRightMouseCapture;

	public float lookSpeed = 5f;

	public float moveSpeed = 5f;

	public float sprintSpeed = 50f;

	private bool m__E000;

	private float m__E001;

	private float _E002;

	private void Awake()
	{
		base.enabled = enableInputCapture;
	}

	private void OnValidate()
	{
		if (Application.isPlaying)
		{
			base.enabled = enableInputCapture;
		}
	}

	private void _E000()
	{
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
		this.m__E000 = true;
		this.m__E001 = base.transform.eulerAngles.y;
		_E002 = base.transform.eulerAngles.x;
	}

	private void _E001()
	{
		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;
		this.m__E000 = false;
	}

	private void OnApplicationFocus(bool focus)
	{
		if (this.m__E000 && !focus)
		{
			_E001();
		}
	}

	private void Update()
	{
		if (!this.m__E000)
		{
			if (!holdRightMouseCapture && Input.GetMouseButtonDown(0))
			{
				_E000();
			}
			else if (holdRightMouseCapture && Input.GetMouseButtonDown(1))
			{
				_E000();
			}
		}
		if (!this.m__E000)
		{
			return;
		}
		if (this.m__E000)
		{
			if (!holdRightMouseCapture && Input.GetKeyDown(KeyCode.Escape))
			{
				_E001();
			}
			else if (holdRightMouseCapture && Input.GetMouseButtonUp(1))
			{
				_E001();
			}
		}
		float axis = Input.GetAxis(_E914._E000(17881));
		float axis2 = Input.GetAxis(_E914._E000(17857));
		this.m__E001 = (this.m__E001 + lookSpeed * axis) % 360f;
		_E002 = (_E002 - lookSpeed * axis2) % 360f;
		base.transform.rotation = Quaternion.AngleAxis(this.m__E001, Vector3.up) * Quaternion.AngleAxis(_E002, Vector3.right);
		float num = Time.deltaTime * ((!Input.GetKey(KeyCode.LeftShift)) ? moveSpeed : sprintSpeed);
		float num2 = num * Input.GetAxis(_E914._E000(17893));
		float num3 = num * Input.GetAxis(_E914._E000(17900));
		float num4 = num * (((!Input.GetKey(KeyCode.E)) ? 0f : 1f) - ((!Input.GetKey(KeyCode.Q)) ? 0f : 1f));
		base.transform.position += base.transform.forward * num2 + base.transform.right * num3 + Vector3.up * num4;
	}
}
