using UnityEngine;

[DisallowMultipleComponent]
public class HitCameraShaker : MonoBehaviour
{
	[SerializeField]
	private AnimationCurve _positionCurve;

	[SerializeField]
	private AnimationCurve _hitBackCurve;

	[SerializeField]
	private float _maxOffset = 0.2f;

	[SerializeField]
	private float _goForwardTime = 0.5f;

	[SerializeField]
	private float _goBackTime = 1.5f;

	[SerializeField]
	private float _eulersNoiseXYMaxValue = 0.5f;

	[SerializeField]
	private float _eulersNoiseZMaxValue = 1f;

	[SerializeField]
	private float _positionXYNoise = 0.1f;

	[SerializeField]
	private float _positionZNoise = 0.02f;

	private float m__E000;

	private Vector3 _E001;

	private Vector3 _E002;

	[SerializeField]
	private Transform _transform;

	private bool _E003;

	private Vector3 _E004;

	private Vector3 _E005;

	private AnimationCurve _E006;

	private float _E007;

	private void Start()
	{
		if (_transform == null)
		{
			_transform = base.transform;
		}
		_E001 = _transform.localPosition;
		_E002 = _transform.localEulerAngles;
		_E005 = _E001;
		_E006 = _positionCurve;
	}

	public void _E000(Vector3 _E000, float _E001)
	{
		if (_E000.sqrMagnitude < Mathf.Epsilon * Mathf.Epsilon)
		{
			_E000 = new Vector3(0f, 0f, -1f);
		}
		_E003 = true;
		_E007 = Mathf.Clamp01(_E001 / 10f);
		_E000.z = Mathf.Max(0f, _E000.z);
		_E000 = -_E000;
		_E000.Normalize();
		float num = _E007 * _maxOffset;
		_E000.Scale(new Vector3(num, num, num));
		_E004 = _E000 + this._E001;
		_E005 = _transform.localPosition;
		_E006 = _positionCurve;
	}

	public void LateUpdate()
	{
		Vector3 vector = Vector3.zero;
		if (_E003)
		{
			this.m__E000 = Mathf.Clamp01(this.m__E000 + Time.deltaTime / (_goForwardTime * _E007));
			if (this.m__E000 >= 1f)
			{
				_E003 = false;
				_E006 = _hitBackCurve;
				_E005 = _E001;
			}
			_transform.localEulerAngles = new Vector3(Random.Range(0f - _eulersNoiseXYMaxValue, _eulersNoiseXYMaxValue) * _E007, Random.Range(0f - _eulersNoiseXYMaxValue, _eulersNoiseXYMaxValue) * _E007, Random.Range(0f - _eulersNoiseZMaxValue, _eulersNoiseZMaxValue) * _E007) + _E002;
			vector = new Vector3(Random.Range(0f - _positionXYNoise, _positionXYNoise) * _E007, Random.Range(0f - _positionXYNoise, _positionXYNoise) * _E007, Random.Range(0f - _positionZNoise, _positionZNoise)) * _E007;
		}
		else
		{
			this.m__E000 = Mathf.Clamp01(this.m__E000 - Time.deltaTime / (_goBackTime * _E007));
			_transform.localRotation = Quaternion.Slerp(Quaternion.Euler(_E002), Quaternion.Euler(_transform.localEulerAngles), this.m__E000);
		}
		_transform.localPosition = Vector3.Lerp(_E005, _E004, Mathf.Clamp01(_E006.Evaluate(this.m__E000))) + vector;
	}
}
