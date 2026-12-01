using System.Collections;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class SightingCartridge : MonoBehaviour
{
	public Transform WeaponHierarchy;

	private Transform m__E000;

	private Vector3 _E001;

	private LineRenderer _E002;

	public float GizmoSize = 0.1f;

	private GameObject _E003;

	private IEnumerator Start()
	{
		_E041<_E16C> obj = _E14B._E000(base.StartCoroutine);
		yield return obj;
		if (!obj.Failed)
		{
			_E14A.Manager = obj.Result;
			_E002 = GetComponent<LineRenderer>();
			_E002.SetWidth(0.01f, 0.05f);
			_E003 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
			_E003.transform.localScale = new Vector3(GizmoSize, GizmoSize, GizmoSize);
			_E003.GetComponent<Renderer>().material.SetColor(_E914._E000(18332), Color.red);
			Object.Destroy(_E003.GetComponent<Collider>());
		}
	}

	private void Update()
	{
		if (WeaponHierarchy != null)
		{
			_E000(WeaponHierarchy);
			WeaponHierarchy = null;
		}
		if (this.m__E000 != null)
		{
			_E002.SetPosition(0, this.m__E000.position);
			_E002.SetPosition(1, this.m__E000.position - this.m__E000.up * 600f);
			Vector3 direction = -this.m__E000.up;
			if (Physics.Raycast(this.m__E000.position, direction, out var hitInfo, 600f))
			{
				_E003.transform.position = hitInfo.point;
				_E003.transform.localScale = new Vector3(GizmoSize, GizmoSize, GizmoSize);
			}
		}
	}

	private void _E000(Transform _E000)
	{
		this.m__E000 = _E5BB._E011(_E000, _E914._E000(13871));
	}
}
