using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

public class WorldInteractiveObject : InteractableObject
{
	public struct _E235(string _E000, EDoorState _E001)
	{
		public string Id = _E000;

		public byte State = (byte)_E001;
	}

	public enum EDoorAxis
	{
		X,
		Y,
		Z,
		XNegative,
		YNegative,
		ZNegative
	}

	public enum EInteractionAction
	{
		Pull,
		Push
	}

	public struct _E236
	{
		public EDoorState InitialState;

		public EInteractionAction Action;

		public Vector3 ViewTarget;

		public Vector3 InteractionPosition;

		public Transform Grip;

		public int AnimationId;

		public bool Snap;

		public bool ZeroPitch;
	}

	[Flags]
	public enum EDoorState : byte
	{
		Locked = 1,
		Shut = 2,
		Open = 4,
		Interacting = 8
	}

	[CompilerGenerated]
	private sealed class _E237 : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal EDoorState _E000;

		internal Keyframe _E001;

		internal float _E002;

		internal float _E003;

		internal float _E004;

		internal float _E005;

		internal int _E006;

		internal object _E007;

		internal EDoorState _E008;

		internal WorldInteractiveObject _E009;

		private static Func<Keyframe, bool> _E00A;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return _E007;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _E007;
			}
		}

		public bool MoveNext()
		{
			uint num = (uint)_E006;
			_E006 = -1;
			switch (num)
			{
			case 0u:
				if (_E009._handle != null && this._E000 == EDoorState.Open)
				{
					_E009.StartCoroutine(_E009._handle._E003());
					_E001 = _E009._handle.OpenAnimation.keys.FirstOrDefault(_E000);
					_E007 = new WaitForSeconds(_E001.time);
					_E006 = 1;
					break;
				}
				goto case 1u;
			case 1u:
				if (_E009.OpenSound.Length > 0)
				{
					_E049<BetterAudio>.Instance._E00B(_E009.transform.position, _E009.OpenSound[UnityEngine.Random.Range(0, _E009.OpenSound.Length)], _E6C3._E00A(_E009.transform.position), BetterAudio.AudioSourceGroupType.Impacts, 50, UnityEngine.Random.Range(0.8f, 1f));
				}
				if (_E009.SqueakSound.Length > 0)
				{
					_E049<BetterAudio>.Instance._E00B(_E009.transform.position, _E009.SqueakSound[UnityEngine.Random.Range(0, _E009.SqueakSound.Length)], _E6C3._E00A(_E009.transform.position), BetterAudio.AudioSourceGroupType.Impacts, 50, UnityEngine.Random.Range(0.8f, 1f));
				}
				_E002 = _E009.GetAngle(this._E000);
				_E003 = _E009.CurrentAngle;
				_E004 = 0f;
				_E005 = Mathf.DeltaAngle(_E009.CurrentAngle, _E002);
				goto case 2u;
			case 2u:
				if (_E004 < _E009.ProgressCurve._E005())
				{
					_E009.CurrentAngle = _E003 + _E009.ProgressCurve.Evaluate(_E004) * _E005;
					_E004 += Time.deltaTime;
					_E007 = null;
					_E006 = 2;
					break;
				}
				_E009.DoorState = this._E000;
				_E009.CurrentAngle = _E002;
				if (this._E000 == EDoorState.Shut && _E009.ShutSound.Length > 0)
				{
					_E049<BetterAudio>.Instance._E00B(_E009.transform.position, _E009.ShutSound[UnityEngine.Random.Range(0, _E009.SqueakSound.Length)], _E6C3._E00A(_E009.transform.position), BetterAudio.AudioSourceGroupType.Impacts, 50, UnityEngine.Random.Range(0.2f, 0.3f));
				}
				_E006 = -1;
				goto default;
			default:
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public void Dispose()
		{
			_E006 = -1;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		private static bool _E000(Keyframe _E000)
		{
			return _E000.value >= 1f;
		}
	}

	[CompilerGenerated]
	private sealed class _E239
	{
		internal Vector3 _E000;

		internal WorldInteractiveObject _E001;

		internal bool _E000(GripPose _E000)
		{
			return (_E000.DoorState & this._E001.DoorState) != 0;
		}

		internal float _E001(GripPose _E000)
		{
			return Vector3.Distance(this._E000, _E000.transform.position);
		}
	}

	[Header("States that take control of a player")]
	[_E5AD(typeof(EDoorState))]
	public EDoorState Snap = EDoorState.Locked | EDoorState.Shut | EDoorState.Open | EDoorState.Interacting;

	public string KeyId;

	public string Id;

	[SerializeField]
	private float _currentAngle;

	public Vector3 interactPosition1;

	public Vector3 interactPosition2;

	public Vector3 viewTarget1;

	public DoorHandle LockHandle;

	public float OpenAngle = 60f;

	public float CloseAngle;

	public EDoorAxis DoorAxis = EDoorAxis.Z;

	public EDoorAxis DoorForward = EDoorAxis.Z;

	public AnimationCurve ProgressCurve;

	[Header("Animations")]
	public int PushID;

	public int CloseID;

	public AudioClip[] ShutSound;

	public AudioClip[] SqueakSound;

	public AudioClip[] OpenSound;

	protected static float Pivot2Lock = 0.1f;

	protected NavMeshObstacle Obstacle;

	[SerializeField]
	protected EDoorState _doorState;

	[SerializeField]
	protected EDoorState _initialDoorState;

	[SerializeField]
	protected DoorHandle _handle;

	protected GripPose[] Grips;

	[Space(10f)]
	[Header("Actions")]
	public bool Operatable = true;

	[CompilerGenerated]
	private string m__E000;

	[CompilerGenerated]
	private EDoorState m__E001;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return this.m__E000;
		}
		[CompilerGenerated]
		set
		{
			this.m__E000 = value;
		}
	}

	public EDoorState FallbackState
	{
		[CompilerGenerated]
		get
		{
			return this.m__E001;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E001 = value;
		}
	}

	public virtual EDoorState DoorState
	{
		get
		{
			return _doorState;
		}
		set
		{
			_doorState = value;
		}
	}

	public EDoorState InitialDoorState => _initialDoorState;

	public float CurrentAngle
	{
		get
		{
			return _currentAngle;
		}
		protected set
		{
			_currentAngle = value;
			base.transform.rotation = GetDoorRotation(_currentAngle) * base.transform.parent.rotation;
		}
	}

	public Transform Handle => _handle.transform;

	public virtual bool NeedsApproaching => (DoorState & Snap) != 0;

	public virtual void Awake()
	{
		Grips = GetComponentsInChildren<GripPose>();
		_initialDoorState = DoorState;
		GripPose[] grips = Grips;
		foreach (GripPose gripPose in grips)
		{
			Transform parent = gripPose.transform.parent;
			gripPose.transform.parent = null;
			gripPose.transform.localScale = Vector3.one;
			gripPose.transform.parent = parent;
		}
	}

	public virtual void OnDestroy()
	{
	}

	protected virtual void Start()
	{
		if (DoorState != EDoorState.Locked)
		{
			_E002(DoorState, _E001: true);
		}
	}

	public virtual Transform _E0BE(Vector3 _E000)
	{
		GripPose gripPose = (from gripPose2 in Grips
			where (gripPose2.DoorState & DoorState) != 0
			orderby Vector3.Distance(_E000, gripPose2.transform.position)
			select gripPose2).FirstOrDefault();
		return (!(gripPose != null)) ? null : gripPose.transform;
	}

	public Vector3 _E000(Vector3 _E000)
	{
		Vector3 normalized = Vector3.Cross(GetRotationAxis(DoorForward, base.transform), GetRotationAxis(DoorAxis, base.transform)).normalized;
		Vector3 vector = ((!(LockHandle != null)) ? base.transform.position : Vector3.Lerp(LockHandle.transform.position, base.transform.position, Pivot2Lock));
		Vector3 vector2 = ((DoorState != EDoorState.Locked) ? (base.transform.parent.rotation * interactPosition1 + base.transform.position) : (vector + normalized * 0.8f));
		vector2 = new Vector3(vector2.x, _E000.y, vector2.z);
		Vector3 lhs = vector - vector2;
		Vector3 lhs2 = vector - _E000;
		if ((Vector3.Dot(lhs2, normalized) > 0f) ^ (Vector3.Dot(lhs, normalized) > 0f))
		{
			vector2 = ((DoorState != EDoorState.Locked) ? (base.transform.parent.rotation * interactPosition2 + base.transform.position) : (vector - normalized * 0.8f));
			return new Vector3(vector2.x, _E000.y, vector2.z);
		}
		return vector2;
	}

	public void _E001()
	{
		FallbackState = DoorState;
		DoorState = EDoorState.Interacting;
	}

	private void _E002(EDoorState _E000, bool _E001 = false)
	{
		if (_E001)
		{
			float angle = GetAngle(_E000);
			CurrentAngle = angle;
			DoorState = _E000;
		}
		else if (DoorState != _E000)
		{
			StartCoroutine(SmoothDoorOpenCoroutine(_E000));
		}
	}

	public virtual void OnValidate()
	{
		CurrentAngle = GetAngle((DoorState != EDoorState.Open) ? EDoorState.Shut : EDoorState.Open);
	}

	protected Quaternion GetDoorRotation(float currentAngle)
	{
		return Quaternion.AngleAxis(currentAngle, GetRotationAxis(DoorAxis, base.transform.parent));
	}

	protected static Vector3 GetRotationAxis(EDoorAxis doorAxis, Transform objectTransform)
	{
		return doorAxis switch
		{
			EDoorAxis.X => objectTransform.right, 
			EDoorAxis.Y => objectTransform.up, 
			EDoorAxis.Z => objectTransform.forward, 
			EDoorAxis.XNegative => -objectTransform.right, 
			EDoorAxis.YNegative => -objectTransform.up, 
			EDoorAxis.ZNegative => -objectTransform.forward, 
			_ => Vector3.zero, 
		};
	}

	private static Vector3 _E003(EDoorAxis _E000, Transform _E001)
	{
		return _E000 switch
		{
			EDoorAxis.X => _E001.forward, 
			EDoorAxis.Y => _E001.right, 
			EDoorAxis.Z => _E001.up, 
			_ => Vector3.zero, 
		};
	}

	protected virtual IEnumerator SmoothDoorOpenCoroutine(EDoorState state)
	{
		if (_handle != null && state == EDoorState.Open)
		{
			StartCoroutine(_handle._E003());
			yield return new WaitForSeconds(((IEnumerable<Keyframe>)_handle.OpenAnimation.keys).FirstOrDefault((Func<Keyframe, bool>)_E237._E000).time);
		}
		if (OpenSound.Length > 0)
		{
			_E049<BetterAudio>.Instance._E00B(base.transform.position, OpenSound[UnityEngine.Random.Range(0, OpenSound.Length)], _E6C3._E00A(base.transform.position), BetterAudio.AudioSourceGroupType.Impacts, 50, UnityEngine.Random.Range(0.8f, 1f));
		}
		if (SqueakSound.Length > 0)
		{
			_E049<BetterAudio>.Instance._E00B(base.transform.position, SqueakSound[UnityEngine.Random.Range(0, SqueakSound.Length)], _E6C3._E00A(base.transform.position), BetterAudio.AudioSourceGroupType.Impacts, 50, UnityEngine.Random.Range(0.8f, 1f));
		}
		float angle = GetAngle(state);
		float currentAngle = CurrentAngle;
		float num = 0f;
		float num2 = Mathf.DeltaAngle(CurrentAngle, angle);
		while (num < ProgressCurve._E005())
		{
			CurrentAngle = currentAngle + ProgressCurve.Evaluate(num) * num2;
			num += Time.deltaTime;
			yield return null;
		}
		DoorState = state;
		CurrentAngle = angle;
		if (state == EDoorState.Shut && ShutSound.Length > 0)
		{
			_E049<BetterAudio>.Instance._E00B(base.transform.position, ShutSound[UnityEngine.Random.Range(0, SqueakSound.Length)], _E6C3._E00A(base.transform.position), BetterAudio.AudioSourceGroupType.Impacts, 50, UnityEngine.Random.Range(0.2f, 0.3f));
		}
	}

	protected float GetAngle(EDoorState state)
	{
		return state switch
		{
			EDoorState.Shut => CloseAngle, 
			EDoorState.Open => OpenAngle, 
			_ => _currentAngle, 
		};
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.red;
		Gizmos.DrawRay(base.transform.position, GetDoorRotation(GetAngle(EDoorState.Shut)) * GetRotationAxis(DoorForward, base.transform));
		Gizmos.color = Color.green;
		Gizmos.DrawRay(base.transform.position, GetDoorRotation(GetAngle(EDoorState.Open)) * GetRotationAxis(DoorForward, base.transform));
		Gizmos.color = Color.blue;
		Gizmos.DrawCube(base.transform.parent.rotation * interactPosition1 + base.transform.position, Vector3.one * 0.1f);
		Gizmos.DrawCube(base.transform.parent.rotation * interactPosition2 + base.transform.position, Vector3.one * 0.1f);
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(base.transform.TransformPoint(viewTarget1), 0.05f);
	}

	public _E236 _E004(Vector3 _E000)
	{
		Vector3 vector = this._E000(_E000);
		int animationId = 99;
		if (DoorState == EDoorState.Locked)
		{
			animationId = 50;
		}
		else if (DoorState == EDoorState.Shut)
		{
			Vector3 vector2 = base.transform.TransformPoint(viewTarget1) - vector;
			Vector3 vector3 = GetDoorRotation(GetAngle(EDoorState.Shut)) * GetRotationAxis(DoorForward, base.transform);
			Vector3 vector4 = GetDoorRotation(GetAngle(EDoorState.Open)) * GetRotationAxis(DoorForward, base.transform);
			Vector3 vector5 = vector3 + vector4;
			float num = Vector2.Dot(new Vector2(vector2.x, vector2.z).normalized, new Vector2(vector5.x, vector5.z).normalized);
			animationId = ((!(num > 0f)) ? (PushID + 1) : PushID);
		}
		return new _E236
		{
			InteractionPosition = vector,
			Grip = _E0BE(_E000),
			AnimationId = animationId,
			ViewTarget = _E0C0(_E000),
			Snap = ((DoorState & Snap) != 0),
			InitialState = DoorState,
			ZeroPitch = false
		};
	}

	public virtual void _E0BF(EInteractionType _E000)
	{
		switch (_E000)
		{
		case EInteractionType.Open:
			Open();
			break;
		case EInteractionType.Close:
			Close();
			break;
		case EInteractionType.Unlock:
			Unlock();
			break;
		}
	}

	protected void Unlock()
	{
		StartCoroutine(_E005());
	}

	private IEnumerator _E005()
	{
		if (DoorState == EDoorState.Locked)
		{
			UnityEngine.Debug.LogErrorFormat(_E914._E000(10747), Id);
		}
		if ((bool)LockHandle)
		{
			yield return LockHandle._E003();
		}
		DoorState = EDoorState.Shut;
		CurrentAngle = GetAngle(DoorState);
	}

	protected void Open()
	{
		if (DoorState == EDoorState.Open)
		{
			UnityEngine.Debug.LogErrorFormat(_E914._E000(10563), Id);
		}
		_E002(EDoorState.Open);
	}

	protected void Close()
	{
		if (DoorState == EDoorState.Shut)
		{
			UnityEngine.Debug.LogErrorFormat(_E914._E000(10543), Id);
		}
		_E002(EDoorState.Shut);
	}

	public virtual Vector3 _E0C0(Vector3 _E000)
	{
		if (DoorState == EDoorState.Locked && LockHandle != null)
		{
			return Vector3.Lerp(LockHandle.transform.position, new Vector3(base.transform.position.x, LockHandle.transform.position.y, base.transform.position.z), Pivot2Lock);
		}
		return base.transform.TransformPoint(viewTarget1);
	}

	public _E235 _E006()
	{
		return new _E235(Id, DoorState);
	}

	public void _E007(_E235 _E000)
	{
		_E002((EDoorState)_E000.State, _E001: true);
	}
}
