using System;
using UnityEngine;

public class MultiplicitySetter : MonoBehaviour
{
	public Camera Camera;

	public float BaseFov;

	public float Multiplicity;

	private float m__E000;

	private void Start()
	{
		this.m__E000 = Mathf.Tan(BaseFov * ((float)Math.PI / 180f));
		if (Camera == null)
		{
			Camera = GetComponent<Camera>();
		}
		if (!(Camera == null))
		{
			_E000(Multiplicity);
		}
	}

	private void OnValidate()
	{
		Start();
	}

	public void _E000(float _E000)
	{
		Camera.fieldOfView = _E001(_E000);
	}

	private float _E001(float _E000)
	{
		return 57.29578f * Mathf.Atan(this.m__E000 / _E000);
	}

	private float _E002(float _E000)
	{
		return this.m__E000 / Mathf.Tan(_E000 * ((float)Math.PI / 180f));
	}
}
