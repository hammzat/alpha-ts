using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Animations;
using UnityEngine;

namespace EFT;

public sealed class PlayerCameraController : MonoBehaviour
{
	private abstract class _E74C
	{
		protected readonly PlayerCameraController _E000;

		protected readonly Player _E001;

		protected readonly Camera _E002;

		protected _E74C(PlayerCameraController _E000)
		{
			this._E000 = _E000;
			_E001 = this._E000.m__E001;
			_E002 = _E000.Camera;
		}

		public abstract void _E2B4(float _E000);

		public abstract void _E2B5(float _E000);

		public abstract void _E2B6(EPointOfView _E000);
	}

	private abstract class _E74D : _E74C
	{
		protected new readonly PlayerSpring _E000;

		protected new Vector3 _E001;

		protected new Vector3 _E002 = new Vector3(0f, 1.1f, 0f);

		protected float _E003 = 0.3f;

		protected float _E004;

		protected _E74D(PlayerCameraController _E000)
			: base(_E000)
		{
			this._E000 = base._E001.ProceduralWeaponAnimation.HandsContainer;
		}

		public override void _E2B6(EPointOfView _E000)
		{
			if (_E000 == EPointOfView.FirstPerson)
			{
				base._E000._E003<_E750>();
			}
		}
	}

	private class _E74E : _E74D
	{
		public LayerMask LayerMask = -65793;

		private new Ray _E000;

		private new RaycastHit _E001;

		private new Vector3 _E002 = new Vector3(0.35f, 0.5f, -2f);

		public _E74E(PlayerCameraController _E000)
			: base(_E000)
		{
			LayerMask = LayerMask.GetMask(_E914._E000(3620), _E914._E000(48121), _E914._E000(29596));
		}

		public override void _E2B4(float _E000)
		{
			float t = Mathf.Abs(((_E74C)this)._E001.Pitch) / 90f;
			float num = Mathf.Lerp(1f, 0.75f, t);
			float num2 = Mathf.Lerp(1f, 3f, t);
			float b = ((((_E74C)this)._E001.Pose == EPlayerPose.Stand) ? 1.1f : ((((_E74C)this)._E001.Pose != EPlayerPose.Duck) ? 0.35f : 0.75f));
			base._E002.y = Mathf.Lerp(base._E002.y, b, 0.1f);
			base._E001 = Vector3.Lerp(base._E001, ((_E74C)this)._E001._animatedTransform.transform.TransformPoint(base._E002), _E003 * num2);
			((_E74C)this)._E002.transform.rotation = ((_E74C)this)._E001.HandsRotation;
			Vector3 vector = ((_E74C)this)._E002.transform.rotation * new Vector3(_E002.x, _E002.y, _E002.z * num);
			Vector3 position = base._E001 + vector;
			this._E000 = new Ray(base._E001, vector);
			if (Physics.Raycast(this._E000, out _E001, vector.magnitude, LayerMask))
			{
				vector = ((_E74C)this)._E002.transform.rotation * new Vector3(_E002.x, _E002.y, _E002.z * num / vector.magnitude * _E001.distance);
				((_E74C)this)._E002.transform.position = base._E001 + vector;
			}
			else
			{
				((_E74C)this)._E002.transform.position = position;
			}
		}

		public override void _E2B5(float _E000)
		{
			if (Input.GetMouseButtonDown(2))
			{
				_E004 = Time.time;
			}
			else if (Input.GetMouseButtonUp(2) && Time.time - _E004 < 0.3f)
			{
				_E004 = 0f;
				((_E74C)this)._E000._E003<_E74F>();
			}
		}
	}

	private class _E74F(PlayerCameraController _E000) : _E74D(_E000)
	{
		private new Vector3 _E000 = Vector3.zero;

		private new readonly float _E001 = 5f;

		private new float _E002 = -3f;

		public override void _E2B4(float _E000)
		{
			float t = Mathf.Abs(((_E74C)this)._E001.Pitch) / 90f;
			float num = Mathf.Lerp(1f, 3f, t);
			base._E001 = Vector3.Lerp(base._E001, ((_E74C)this)._E001.transform.TransformPoint(base._E002), _E003 * num);
			((_E74C)this)._E002.transform.rotation = Quaternion.Euler(this._E000);
			Vector3 vector = ((_E74C)this)._E002.transform.rotation * new Vector3(0f, 0f, _E002);
			Vector3 position = base._E001 + vector;
			((_E74C)this)._E002.transform.position = position;
		}

		public override void _E2B5(float _E000)
		{
			if (Input.GetMouseButton(2))
			{
				this._E000.y += Input.GetAxis(_E914._E000(17881)) * _E001;
				this._E000.x -= Input.GetAxis(_E914._E000(17857)) * _E001;
				_E002 += Input.GetAxis(_E914._E000(63992)) * _E001;
			}
			if (Input.GetMouseButtonDown(2))
			{
				_E004 = Time.time;
			}
			else if (Input.GetMouseButtonUp(2) && Time.time - _E004 < 0.3f)
			{
				_E004 = 0f;
				((_E74C)this)._E000._E003<_E74E>();
			}
		}
	}

	private class _E750 : _E74C
	{
		private new readonly Transform _E000;

		public _E750(PlayerCameraController _E000)
			: base(_E000)
		{
			this._E000 = _E5BB._E011(_E001.CameraContainer.transform, _E914._E000(43219));
		}

		public override void _E2B4(float _E000)
		{
		}

		public override void _E2B5(float _E000)
		{
			_E002.transform.position = this._E000.position;
			_E002.transform.rotation = this._E000.rotation;
		}

		public override void _E2B6(EPointOfView _E000)
		{
			if (_E000 == EPointOfView.ThirdPerson)
			{
				base._E000._E003<_E74E>();
			}
		}
	}

	private delegate _E74C _E751(PlayerCameraController _E000);

	[CompilerGenerated]
	private sealed class _E752
	{
		internal NightVision _E000;

		internal void _E000(bool _E000)
		{
			if (!_E000 && this._E000._on)
			{
				this._E000._E004(_E000: false);
			}
		}
	}

	private List<Action<bool>> m__E000 = new List<Action<bool>>();

	private Player m__E001;

	private _E74C m__E002;

	private readonly Dictionary<Type, _E74C> m__E003 = new Dictionary<Type, _E74C>();

	private Dictionary<Type, _E751> m__E004;

	[CompilerGenerated]
	private Camera m__E005;

	[CompilerGenerated]
	private static _E751 m__E006;

	[CompilerGenerated]
	private static _E751 m__E007;

	[CompilerGenerated]
	private static _E751 m__E008;

	public Camera Camera
	{
		[CompilerGenerated]
		get
		{
			return this.m__E005;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E005 = value;
		}
	}

	public static PlayerCameraController _E000(Player _E000)
	{
		return _E000.gameObject.AddComponent<PlayerCameraController>()._E001(_E000);
	}

	private PlayerCameraController _E001(Player _E000)
	{
		this.m__E001 = _E000;
		LevelSettings levelSettings = UnityEngine.Object.FindObjectOfType<LevelSettings>();
		GameObject gameObject;
		if (levelSettings != null && levelSettings.CameraPrefab != null)
		{
			gameObject = UnityEngine.Object.Instantiate(levelSettings.CameraPrefab.gameObject);
			SceneCameraFollow component = gameObject.GetComponent<SceneCameraFollow>();
			if (component != null)
			{
				UnityEngine.Object.Destroy(component);
			}
			Debug.Log(_E914._E000(47879));
		}
		else
		{
			gameObject = _E049<_E024>.Instance._E000<GameObject>(_E914._E000(2721));
		}
		gameObject.tag = _E914._E000(34087);
		gameObject.name = _E914._E000(34092);
		Camera = gameObject.GetComponent<Camera>();
		Camera.fieldOfView = 50f;
		LightShafts[] array = UnityEngine.Object.FindObjectsOfType<LightShafts>();
		foreach (LightShafts lightShafts in array)
		{
			lightShafts.m_Cameras = new Camera[1] { Camera };
		}
		gameObject.GetComponent<EffectsController>()._player = _E000;
		gameObject.GetComponent<EffectsController>()._E001();
		_E6C3._E005(Camera);
		if (_E000.PointOfView == EPointOfView.FirstPerson)
		{
			_E003<_E750>();
		}
		else
		{
			_E003<_E74E>();
		}
		RainScreenDrops component2 = gameObject.GetComponent<RainScreenDrops>();
		if (component2 != null)
		{
			this.m__E000.Add(component2._E000);
		}
		BloodOnScreen component3 = gameObject.GetComponent<BloodOnScreen>();
		if (component3 != null)
		{
			this.m__E000.Add(component3._E001);
		}
		ScreenWater component4 = gameObject.GetComponent<ScreenWater>();
		if (component4 != null)
		{
			this.m__E000.Add(component4._E001);
		}
		NightVision component5 = gameObject.GetComponent<NightVision>();
		if (component5 != null)
		{
			this.m__E000.Add(delegate(bool flag)
			{
				if (!flag && component5._on)
				{
					component5._E004(_E000: false);
				}
			});
		}
		_E000.GlassesChangedEvent._E002(_E002);
		_E005();
		_E005();
		return this;
	}

	public void _E002(bool _E000)
	{
		foreach (Action<bool> item in this.m__E000)
		{
			item(this.m__E001.HasGlasses);
		}
	}

	private void _E003<_E021>() where _E021 : _E74C
	{
		if (this.m__E004 == null)
		{
			this.m__E004 = _E004();
		}
		Type typeFromHandle = typeof(_E021);
		if (!this.m__E003.ContainsKey(typeFromHandle))
		{
			this.m__E003[typeFromHandle] = this.m__E004[typeFromHandle](this);
		}
		this.m__E002 = this.m__E003[typeFromHandle];
	}

	private Dictionary<Type, _E751> _E004()
	{
		Dictionary<Type, _E751> dictionary = new Dictionary<Type, _E751>();
		dictionary.Add(typeof(_E74E), (PlayerCameraController _E000) => new _E74E(_E000));
		dictionary.Add(typeof(_E74F), (PlayerCameraController _E000) => new _E74F(_E000));
		dictionary.Add(typeof(_E750), (PlayerCameraController _E000) => new _E750(_E000));
		return dictionary;
	}

	public void _E005()
	{
		this.m__E002._E2B6(this.m__E001.PointOfView);
	}

	private void LateUpdate()
	{
		this.m__E002._E2B5(Time.deltaTime);
	}

	private void FixedUpdate()
	{
		this.m__E002._E2B4(Time.fixedDeltaTime);
	}

	private void OnDestroy()
	{
		this.m__E001.GlassesChangedEvent._E003(_E002);
	}

	[CompilerGenerated]
	private static _E74C _E006(PlayerCameraController _E000)
	{
		return new _E74E(_E000);
	}

	[CompilerGenerated]
	private static _E74C _E007(PlayerCameraController _E000)
	{
		return new _E74F(_E000);
	}

	[CompilerGenerated]
	private static _E74C _E008(PlayerCameraController _E000)
	{
		return new _E750(_E000);
	}
}
