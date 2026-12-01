using UnityEngine;

public class MouseLook : MonoBehaviour
{
	public enum InputAxisEnum
	{
		X,
		Y
	}

	public float MaximumY = 90f;

	public float MinimumY = -90f;

	public Vector3 Axis = Vector3.right;

	public Transform Root;

	public float SensitivityY = 5f;

	public InputAxisEnum InputAxis = InputAxisEnum.Y;

	private Quaternion m__E000;

	public bool UseLocalUpdate;

	private float m__E001;

	public float RotationY => this.m__E001;

	private void Start()
	{
		this.m__E000 = Root.transform.localRotation;
		this.m__E001 = this.m__E000.eulerAngles.y;
	}

	private void Update()
	{
		if (UseLocalUpdate)
		{
			_E000();
		}
	}

	public void _E000()
	{
		this.m__E001 += Input.GetAxis(_E914._E000(44011) + InputAxis) * SensitivityY;
		this.m__E001 = _E001(this.m__E001, MinimumY, MaximumY);
		Quaternion quaternion = Quaternion.AngleAxis(0f - this.m__E001, Axis);
		Root.localRotation = this.m__E000 * quaternion;
	}

	public static float _E001(float _E000, float _E001, float _E002)
	{
		if (_E000 < -360f)
		{
			_E000 += 360f;
		}
		if (_E000 > 360f)
		{
			_E000 -= 360f;
		}
		return Mathf.Clamp(_E000, _E001, _E002);
	}
}
