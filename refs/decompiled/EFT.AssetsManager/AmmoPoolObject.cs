using System.Collections.Generic;
using UnityEngine;

namespace EFT.AssetsManager;

public class AmmoPoolObject : AssetPoolObject
{
	private new const float m__E000 = 100f;

	public Shell Shell;

	public Rigidbody _bulleteRigidbody;

	public BoxCollider _bulletCollider;

	public Vector3 RotationVector;

	private new List<Transform> m__E001;

	private List<Transform> m__E002;

	private new float _E003 = -100f;

	public Rigidbody BulleteRigidbody
	{
		get
		{
			if (_bulleteRigidbody == null)
			{
				_bulleteRigidbody = base.gameObject.GetComponent<Rigidbody>();
				if (_bulleteRigidbody == null)
				{
					_bulleteRigidbody = base.gameObject.AddComponent<Rigidbody>();
				}
				_bulleteRigidbody.isKinematic = true;
				_bulleteRigidbody.mass = 0.008f;
			}
			return _bulleteRigidbody;
		}
	}

	public BoxCollider BulletCollider
	{
		get
		{
			if (null == _bulletCollider)
			{
				_bulletCollider = base.gameObject.AddComponent<BoxCollider>();
				_bulletCollider.size = new Vector3(0.02f, 0.02f, 0.05f);
				_bulletCollider.center = new Vector3(0f, 0f, 0.02f);
				_bulletCollider.isTrigger = true;
			}
			return _bulletCollider;
		}
	}

	public override void _E1F1<_E011>(_E129<_E011> _E000)
	{
		base._E1F1(_E000);
		Shell = base.gameObject.AddComponent<Shell>();
		this.m__E001 = new List<Transform>();
		this.m__E002 = new List<Transform>();
		_E5BB._E017(base.transform, _E914._E000(53274), this.m__E001, _E003: true);
		_E5BB._E017(base.transform, _E914._E000(53277), this.m__E002, _E003: true);
		_E001(_E000: false);
		base.enabled = false;
		base.gameObject.layer = LayerMask.NameToLayer(_E914._E000(53255));
	}

	protected override void ReturnToPool()
	{
		_E000();
		base.gameObject.layer = LayerMask.NameToLayer(_E914._E000(53255));
		BulleteRigidbody.isKinematic = true;
		base.ReturnToPool();
	}

	private void _E000()
	{
		Shell.CollisionAction = null;
		BulleteRigidbody.isKinematic = true;
		RotationVector = Vector3.zero;
		BulletCollider.isTrigger = true;
		base.enabled = false;
	}

	public void _E001(bool _E000)
	{
		if (this.m__E002.Count == 0)
		{
			_E5BB._E017(base.transform, _E914._E000(53277), this.m__E002, _E003: false);
		}
		if (this.m__E001.Count == 0)
		{
			_E5BB._E017(base.transform, _E914._E000(53274), this.m__E001, _E003: false);
		}
		for (int i = 0; i < this.m__E002.Count; i++)
		{
			this.m__E002[i].gameObject.SetActive(_E000);
		}
		for (int j = 0; j < this.m__E001.Count; j++)
		{
			this.m__E001[j].gameObject.SetActive(!_E000);
		}
	}

	public void _E002(float _E000 = 1f)
	{
		_E003 = _E000;
		base.enabled = true;
	}

	private void Update()
	{
		if (!BulleteRigidbody.isKinematic)
		{
			base.transform.localRotation *= Quaternion.Euler(RotationVector * Time.deltaTime * 100f);
		}
		if (!(_E003 < -10f))
		{
			_E003 -= Time.deltaTime;
			if (_E003 < 0f)
			{
				_E003 = -100f;
				ReturnToPool();
			}
		}
	}
}
