using UnityEngine;

[AddComponentMenu("Dynamic Loading Kit/CharacterControl/Mouse Look Improved")]
public class MouseLookImproved : MonoBehaviour
{
	public enum RotationAxes
	{
		MouseXAndY,
		MouseX,
		MouseY
	}

	public RotationAxes axes;

	public float sensitivityX = 15f;

	public float sensitivityY = 15f;

	public float minimumX = -360f;

	public float maximumX = 360f;

	public float minimumY = -60f;

	public float maximumY = 60f;

	private float m__E000;

	private void Update()
	{
		if (axes == RotationAxes.MouseXAndY)
		{
			float y = base.transform.localEulerAngles.y + Input.GetAxis(_E914._E000(17881)) * sensitivityX;
			this.m__E000 += Input.GetAxis(_E914._E000(17857)) * sensitivityY;
			this.m__E000 = Mathf.Clamp(this.m__E000, minimumY, maximumY);
			base.transform.localEulerAngles = new Vector3(0f - this.m__E000, y, 0f);
		}
		else if (axes == RotationAxes.MouseX)
		{
			base.transform.Rotate(0f, Input.GetAxis(_E914._E000(17881)) * sensitivityX, 0f);
		}
		else
		{
			this.m__E000 += Input.GetAxis(_E914._E000(17857)) * sensitivityY;
			this.m__E000 = Mathf.Clamp(this.m__E000, minimumY, maximumY);
			base.transform.localEulerAngles = new Vector3(0f - this.m__E000, base.transform.localEulerAngles.y, 0f);
		}
	}

	private void Start()
	{
		_E000();
		if ((bool)GetComponent<Rigidbody>())
		{
			GetComponent<Rigidbody>().freezeRotation = true;
		}
	}

	public void _E000()
	{
		this.m__E000 = 0f - base.transform.localEulerAngles.x;
	}
}
