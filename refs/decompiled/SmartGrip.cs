using RootMotion.FinalIK;
using UnityEngine;

public class SmartGrip : GripPose
{
	public Quaternion _initial;

	public Transform Targets;

	public Transform Pivot;

	public bool IkEnabled;

	private new LimbIK[] m__E000;

	public Transform DEBUG_TARGET;

	public float Weight = 1f;

	private void OnDrawGizmos()
	{
		if (!(Pivot == null) && DebugDisplay)
		{
			Gizmos.color = Color.cyan;
			Gizmos.DrawCube(Pivot.position, Vector3.one * 0.02f);
			Debug.DrawLine(Pivot.position, Pivot.position + Pivot.forward / 3f, Color.cyan, Time.deltaTime);
			Debug.DrawLine(Pivot.position, Pivot.position + Pivot.up / 4f, Color.red, Time.deltaTime);
			_E000(base.transform);
		}
	}

	private void Update()
	{
		if (DEBUG_TARGET != null)
		{
			_E000(DEBUG_TARGET.position, _E001: true);
		}
	}

	public void Start()
	{
		if (Pivot == null)
		{
			Debug.Log(_E914._E000(44012) + base.name);
			return;
		}
		base.transform.parent = Pivot;
		_initial = Pivot.localRotation;
		this.m__E000 = GetComponentsInChildren<LimbIK>();
		if (this.m__E000.Length < 5)
		{
			Debug.LogFormat(_E914._E000(43939), base.name, this.m__E000.Length);
		}
		if (Targets.childCount < 5)
		{
			Debug.LogFormat(_E914._E000(43933), base.name, Targets.childCount);
		}
		for (int i = 0; i < Targets.childCount; i++)
		{
			this.m__E000[i].solver.target = Targets.GetChild(i);
		}
		Reset();
	}

	private void OnValidate()
	{
		MeshFilter[] componentsInChildren = base.transform.GetComponentsInChildren<MeshFilter>(includeInactive: true);
		foreach (MeshFilter meshFilter in componentsInChildren)
		{
			meshFilter.gameObject.SetActive(DebugDisplay);
		}
	}

	public void _E000(Vector3 _E000, bool _E001 = false)
	{
		if (!IkEnabled)
		{
			this._E001();
		}
		if (DebugDisplay && !_E001)
		{
			MeshFilter[] componentsInChildren = base.transform.GetComponentsInChildren<MeshFilter>(includeInactive: true);
			foreach (MeshFilter meshFilter in componentsInChildren)
			{
				meshFilter.gameObject.SetActive(value: false);
			}
		}
		Pivot.LookAt(_E000);
		Pivot.localRotation = Quaternion.Lerp(_initial, Pivot.localRotation, Weight);
	}

	public void _E001()
	{
		LimbIK[] array = this.m__E000;
		foreach (LimbIK limbIK in array)
		{
			limbIK.enabled = true;
		}
	}

	public void Reset()
	{
		Pivot.localRotation = _initial;
		LimbIK[] array = this.m__E000;
		foreach (LimbIK limbIK in array)
		{
			limbIK.enabled = false;
		}
		IkEnabled = false;
		if (DebugDisplay)
		{
			MeshFilter[] componentsInChildren = base.transform.GetComponentsInChildren<MeshFilter>(includeInactive: true);
			foreach (MeshFilter meshFilter in componentsInChildren)
			{
				meshFilter.gameObject.SetActive(value: true);
			}
		}
	}
}
