using UnityEngine;

public class SingleFlareController : MonoBehaviour
{
	public MultiFlareLight Light;

	public float Angle;

	public float StartWidth;

	private float m__E000;

	private float _E001;

	private float _E002;

	private void Start()
	{
		_E000();
	}

	private void OnValidate()
	{
		if (!Application.isPlaying)
		{
			_E000();
		}
	}

	private void OnDrawGizmosSelected()
	{
	}

	private void _E000()
	{
		if (Light == null)
		{
			Light = GetComponent<MultiFlareLight>();
		}
		if (Light == null)
		{
			Debug.LogError(base.gameObject.name + _E914._E000(90538));
			return;
		}
		this.m__E000 = Light.Alpha;
		_E001 = Angle - 1f;
		_E002 = 1f / Angle;
	}

	private void Update()
	{
		Camera camera = _E6C3.Camera;
		if (camera == null)
		{
			camera = Camera.main;
		}
		if (!(camera == null) && !(Light == null))
		{
			float num = Vector3.Dot(Vector3.Normalize(camera.transform.position - base.transform.position), base.transform.forward);
			float num2 = Mathf.Clamp01(num + _E001) * _E002;
			Light.Alpha = this.m__E000 * num2 * num2;
		}
	}
}
