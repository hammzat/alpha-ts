using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NightVisionDevice : Dress
{
	private new Transform m__E000;

	public Light Light;

	public Transform Hinge;

	private new Vector3 m__E001 = new Vector3(-79f, 0f, 0f);

	private Vector3 m__E002 = new Vector3(100f, 0f, 0f);

	private NightVision _E003;

	private Coroutine _E004;

	private bool _E005;

	public NightVision CameraEffect
	{
		get
		{
			_E003 = _E003 ?? _E6C3.Camera.GetComponent<NightVision>();
			return _E003;
		}
	}

	public bool Busy => _E004 != null;

	protected override void OnSkin(Transform playerTransform, Transform meshTransform)
	{
		this.m__E000 = base.transform.parent;
		base.transform.SetParent(PlayerBody.PlayerBones.HeadBones[1], worldPositionStays: false);
		base.transform.localPosition = Vector3.zero;
		base.transform.localRotation = Quaternion.identity;
		Hinge.localRotation = Quaternion.Euler(this.m__E001);
	}

	public override void _E1AE()
	{
		base.transform.SetParent(this.m__E000, worldPositionStays: false);
	}

	public override IEnumerable<Renderer> _E1AF()
	{
		return GetComponentsInChildren<MeshRenderer>(includeInactive: true);
	}

	public int _E000()
	{
		return (!CameraEffect._on) ? 21 : 20;
	}

	public void _E001(bool _E000)
	{
		if (_E004 == null)
		{
			_E004 = StartCoroutine(_E002(!_E005, _E000));
		}
	}

	public IEnumerator _E002(bool _E000, bool _E001)
	{
		Quaternion b = Quaternion.Euler((!_E000) ? this.m__E001 : this.m__E002);
		float num = -1f;
		if (!_E001)
		{
			CameraEffect._E004(_E000);
		}
		do
		{
			Hinge.localRotation = Quaternion.Slerp(Hinge.localRotation, b, num * 2f);
			num += Time.deltaTime;
			yield return null;
		}
		while (num < 1f);
		Light.enabled = _E000;
		_E005 = _E000;
		_E004 = null;
	}
}
