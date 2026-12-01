using UnityEngine;

public class XCoordRotation : MonoBehaviour
{
	private float m__E000;

	private Transform m__E001;

	internal void _E000(Transform _E000)
	{
		this.m__E001 = _E000;
		this.m__E000 = _E000.eulerAngles.y;
	}

	internal void _E001(float _E000)
	{
		this.m__E000 -= _E000 * 0.3f;
		if (this.m__E000 >= 360f)
		{
			this.m__E000 -= 360f;
		}
		else if (this.m__E000 < -360f)
		{
			this.m__E000 += 360f;
		}
		this.m__E001.localRotation = Quaternion.Euler(0f, this.m__E000, 0f);
	}
}
