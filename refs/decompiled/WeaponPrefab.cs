using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.AssetsManager;
using UnityEngine;

public class WeaponPrefab : AssetPoolObject
{
	public enum EWeaponLength
	{
		None,
		Default,
		Long
	}

	private struct _E4E5
	{
		public Vector3 Position;

		public Quaternion Rotation;

		public Vector3 Scale;
	}

	public const string BONE_ALT_GRIP = "altpose";

	public const string BONE_SMOKEPORT = "smokeport";

	public const string BONE_FIREPORT = "fireport";

	public const string EXTRACTOR_GO_NAME = "extractor_smoke";

	[SerializeField]
	public GameObject _weaponObject;

	[SerializeField]
	public GameObject _weaponObjectSimple;

	[SerializeField]
	public RuntimeAnimatorController _animator;

	[SerializeField]
	public RuntimeAnimatorController _animatorSimple;

	[SerializeField]
	public MecanimEventData _eventData;

	[SerializeField]
	private Avatar _avatar;

	public EWeaponLength WeaponLength = EWeaponLength.Default;

	public GameObject DefaultMuzzlePrefab;

	public GameObject DefaultSmokeport;

	public Vector3 RecoilCenter;

	public Vector3 RotationCenter;

	[SerializeField]
	private GameObject _objectInstance;

	private new MecanimEventEmitterWithData m__E000;

	private new Transform m__E001;

	private Transform m__E002;

	private new Vector3 m__E003;

	private Quaternion m__E004;

	private Animator _E005;

	private Vector3 _E006;

	private Dictionary<Transform, _E4E5> _E007 = new Dictionary<Transform, _E4E5>();

	[CompilerGenerated]
	private static Func<Transform, Transform> _E008;

	[CompilerGenerated]
	private static Func<Transform, _E4E5> _E009;

	public GameObject WeaponObject => _weaponObject;

	public RuntimeAnimatorController Animator => _animator;

	public void _E000(Transform _E000)
	{
		_E002();
		if (_E000 != null)
		{
			_E001(_E000);
		}
	}

	public void _E001(Transform _E000)
	{
		if (this.m__E001 != null)
		{
			this.m__E001.parent = null;
			this.m__E001.SetParent(_E000, worldPositionStays: false);
			if (_objectInstance != null)
			{
				_objectInstance.SetActive(value: false);
			}
		}
		Animator componentInParent = _E000.GetComponentInParent<Animator>();
		Transform transform = componentInParent.transform;
		UnityEngine.Object.DestroyImmediate(componentInParent);
		componentInParent = transform.gameObject.AddComponent<Animator>();
		componentInParent.runtimeAnimatorController = Animator;
		componentInParent.enabled = false;
		if (_E005 != null)
		{
			if (_avatar == null)
			{
				componentInParent.avatar = _E005.avatar;
			}
			else
			{
				componentInParent.avatar = _avatar;
			}
		}
		FirearmsAnimator firearmsAnimator = base.gameObject.AddComponent<FirearmsAnimator>();
		firearmsAnimator.SetAnimator(componentInParent);
		this.m__E000 = base.gameObject.AddComponent<MecanimEventEmitterWithData>();
		this.m__E000.animator = componentInParent;
		if (componentInParent.runtimeAnimatorController is AnimatorOverrideController)
		{
			this.m__E000.animatorController = ((AnimatorOverrideController)componentInParent.runtimeAnimatorController).runtimeAnimatorController;
		}
		else
		{
			this.m__E000.animatorController = componentInParent.runtimeAnimatorController;
		}
		this.m__E000.Data = _eventData;
	}

	protected override void ReturnToPool()
	{
		UnityEngine.Object.DestroyImmediate(this.m__E000);
		UnityEngine.Object.DestroyImmediate(GetComponent<Firearms>());
		FirearmsAnimator component = GetComponent<FirearmsAnimator>();
		if (null != component)
		{
			UnityEngine.Object.DestroyImmediate(component);
		}
		if (this.m__E001 != null)
		{
			this.m__E001.SetParent(null);
			this.m__E001.SetParent(this.m__E002);
			this.m__E001.localPosition = this.m__E003;
			this.m__E001.localRotation = this.m__E004;
			this.m__E001.localScale = _E006;
			if (_objectInstance != null)
			{
				_objectInstance.SetActive(value: true);
			}
		}
		foreach (KeyValuePair<Transform, _E4E5> item in _E007)
		{
			Transform key = item.Key;
			_E4E5 value = item.Value;
			key.localPosition = value.Position;
			key.localRotation = value.Rotation;
			key.localScale = value.Scale;
		}
		base.ReturnToPool();
	}

	public override void _E1F1<_E011>(_E129<_E011> _E000)
	{
		base._E1F1(_E000);
		_E002();
	}

	private void _E002()
	{
		if (_objectInstance == null)
		{
			if (WeaponObject == null)
			{
				Debug.LogError(_E914._E000(55267) + base.name);
				return;
			}
			_objectInstance = UnityEngine.Object.Instantiate(WeaponObject);
			Transform transform = _objectInstance.transform._E013(_E914._E000(55259));
			if (transform != null && DefaultSmokeport != null)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(DefaultSmokeport);
				gameObject.name = _E914._E000(55233);
				gameObject.transform.SetParent(transform, worldPositionStays: false);
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
			}
			Transform transform2 = _objectInstance.transform._E013(_E914._E000(13871));
			if (transform2 != null && (bool)DefaultMuzzlePrefab)
			{
				GameObject gameObject2 = UnityEngine.Object.Instantiate(DefaultMuzzlePrefab);
				gameObject2.transform.SetParent(transform2, worldPositionStays: false);
				gameObject2.transform.localPosition = Vector3.zero;
				gameObject2.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
			}
			Transform transform3 = _objectInstance.transform._E013(_E914._E000(55217));
			if (transform3 != null)
			{
				transform3.gameObject.AddComponent<GripPose>().GripType = GripPose.EGripType.Alternative;
			}
			base.transform.position = _objectInstance.transform.position;
			base.transform.rotation = _objectInstance.transform.rotation;
			base.transform.localScale = _objectInstance.transform.localScale;
			_objectInstance.transform.SetParent(base.transform);
			_objectInstance.transform.localPosition = Vector3.zero;
			_objectInstance.transform.localRotation = Quaternion.identity;
			_E007 = _objectInstance.GetComponentsInChildren<Transform>(includeInactive: true).ToDictionary((Transform _E000) => _E000, (Transform _E000) => new _E4E5
			{
				Position = _E000.localPosition,
				Rotation = _E000.localRotation,
				Scale = _E000.localScale
			});
		}
		if (this.m__E002 == null)
		{
			this.m__E002 = _objectInstance.transform._E013(_E914._E000(13360));
		}
		if (this.m__E001 == null && this.m__E002 != null && this.m__E002.childCount > 0)
		{
			this.m__E001 = this.m__E002.GetChild(0);
			this.m__E003 = this.m__E001.localPosition;
			this.m__E004 = this.m__E001.localRotation;
			_E006 = this.m__E001.localScale;
		}
		if (_E005 == null)
		{
			_E005 = this.m__E002.parent.GetComponent<Animator>();
			if (_E005 == null)
			{
				_E005 = this.m__E002.gameObject.AddComponent<Animator>();
			}
			_E005.runtimeAnimatorController = Animator;
			_E005.enabled = false;
		}
	}

	[CompilerGenerated]
	private static Transform _E003(Transform _E000)
	{
		return _E000;
	}

	[CompilerGenerated]
	private static _E4E5 _E004(Transform _E000)
	{
		return new _E4E5
		{
			Position = _E000.localPosition,
			Rotation = _E000.localRotation,
			Scale = _E000.localScale
		};
	}
}
