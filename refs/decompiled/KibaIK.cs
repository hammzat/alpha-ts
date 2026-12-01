using RootMotion.FinalIK;
using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(LimbIK))]
public class KibaIK : MonoBehaviour
{
	private float m__E000;

	private Animator m__E001;

	private LimbIK _E002;

	private AnimationCurve _E003;

	[Header("Curves")]
	public AnimationCurve OnCurve = new AnimationCurve(new Keyframe(0f, 0f, 1f, 1f), new Keyframe(1f, 1f, 1f, 1f));

	public AnimationCurve OffCurve = new AnimationCurve(new Keyframe(0f, 1f, -1f, -1f), new Keyframe(1f, 0f, -1f, -1f));

	private float _E004 = 1f;

	[Header("Debug")]
	public float TimeScale = 1f;

	public int GripType = 1;

	private float _E005;

	private void Start()
	{
		this.m__E001 = GetComponent<Animator>();
		_E002 = GetComponent<LimbIK>();
		this.m__E001.SetFloat(_E914._E000(43829), 2f);
	}

	private void Update()
	{
		this.m__E001.SetFloat(_E914._E000(43829), GripType);
		if (GripType == 0)
		{
			_E002.solver.IKRotationWeight = (_E002.solver.IKPositionWeight = 0f);
			return;
		}
		Time.timeScale = TimeScale;
		if (_E003 != null)
		{
			this.m__E000 = Mathf.Clamp01(_E003.Evaluate(_E005));
			this.m__E001.SetFloat(_E914._E000(43836), this.m__E000);
			_E002.solver.IKRotationWeight = (_E002.solver.IKPositionWeight = this.m__E000);
			_E005 += Time.deltaTime * _E004;
			if ((this.m__E000 == 1f && _E003 == OnCurve) || (this.m__E000 == 0f && _E003 == OffCurve))
			{
				_E003 = null;
			}
		}
	}

	public void _E000(float _E000)
	{
		if (_E003 != OnCurve)
		{
			Debug.Log(_E914._E000(43817));
			_E003 = OnCurve;
			_E005 = 0f;
		}
		else
		{
			Debug.LogError(_E914._E000(43796));
		}
		_E004 = 1f / Mathf.Max(0.0001f, _E000);
		Debug.Log(_E004);
	}

	public void _E001(float _E000)
	{
		if (_E003 != OffCurve)
		{
			Debug.Log(_E914._E000(43787));
			_E003 = OffCurve;
			_E005 = 0f;
		}
		else
		{
			Debug.LogError(_E914._E000(44021));
		}
		_E004 = 1f / Mathf.Max(0.0001f, _E000);
		Debug.Log(_E004);
	}
}
