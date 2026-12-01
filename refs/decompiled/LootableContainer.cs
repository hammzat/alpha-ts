using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

public class LootableContainer : WorldInteractiveObject, _E573
{
	[CompilerGenerated]
	private sealed class _E234 : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal EDoorState _E000;

		internal Keyframe _E001;

		internal float _E002;

		internal float _E003;

		internal float _E004;

		internal float _E005;

		internal float _E006;

		internal int _E007;

		internal object _E008;

		internal EDoorState _E009;

		internal LootableContainer _E00A;

		private static Func<Keyframe, bool> _E00B;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return _E008;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _E008;
			}
		}

		public bool MoveNext()
		{
			uint num = (uint)_E007;
			_E007 = -1;
			switch (num)
			{
			case 0u:
				if (_E00A._handle != null && this._E000 == EDoorState.Open)
				{
					_E00A.StartCoroutine(_E00A._handle._E003());
					_E001 = _E00A._handle.OpenAnimation.keys.FirstOrDefault(_E000);
					_E008 = new WaitForSeconds(_E001.time);
					_E007 = 1;
					break;
				}
				goto case 1u;
			case 1u:
				if (_E00A.OpenSound.Length > 0)
				{
					_E049<BetterAudio>.Instance._E00B(_E00A.transform.position, _E00A.OpenSound[UnityEngine.Random.Range(0, _E00A.OpenSound.Length)], _E6C3._E00A(_E00A.transform.position), BetterAudio.AudioSourceGroupType.Impacts, 50, UnityEngine.Random.Range(0.8f, 1f));
				}
				if (_E00A.SqueakSound.Length > 0)
				{
					_E049<BetterAudio>.Instance._E00B(_E00A.transform.position, _E00A.SqueakSound[UnityEngine.Random.Range(0, _E00A.SqueakSound.Length)], _E6C3._E00A(_E00A.transform.position), BetterAudio.AudioSourceGroupType.Impacts, 50, UnityEngine.Random.Range(0.8f, 1f));
				}
				_E002 = _E00A.GetAngle(this._E000);
				_E003 = _E00A.CurrentAngle;
				_E004 = 0f;
				_E005 = Mathf.DeltaAngle(_E00A.CurrentAngle, _E002);
				goto case 2u;
			case 2u:
				if (_E004 < _E00A.ProgressCurve._E005())
				{
					_E006 = _E00A.ProgressCurve.Evaluate(_E004);
					_E00A.CurrentAngle = _E003 + _E006 * _E005;
					_E00A.transform.localPosition = ((this._E000 != EDoorState.Open) ? Vector3.Lerp(_E00A.ClosedPosition, _E00A.OpenPosition, 1f - _E006) : Vector3.Lerp(_E00A.ClosedPosition, _E00A.OpenPosition, _E006));
					_E004 += Time.deltaTime;
					_E008 = null;
					_E007 = 2;
					break;
				}
				_E00A.transform.localPosition = ((this._E000 != EDoorState.Open) ? _E00A.ClosedPosition : _E00A.OpenPosition);
				_E00A.DoorState = this._E000;
				_E00A.CurrentAngle = _E002;
				if (this._E000 == EDoorState.Shut && _E00A.ShutSound.Length > 0)
				{
					_E049<BetterAudio>.Instance._E00B(_E00A.transform.position, _E00A.ShutSound[UnityEngine.Random.Range(0, _E00A.ShutSound.Length)], _E6C3._E00A(_E00A.transform.position), BetterAudio.AudioSourceGroupType.Impacts, 50, UnityEngine.Random.Range(0.2f, 0.3f));
				}
				_E007 = -1;
				goto default;
			default:
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public void Dispose()
		{
			_E007 = -1;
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

	[SerializeField]
	public _E359 ItemOwner;

	public string Template;

	public Vector3 ClosedPosition;

	public Vector3 OpenPosition;

	public new string Id
	{
		get
		{
			return base.Id;
		}
		set
		{
			base.Id = value;
		}
	}

	[ContextMenu("Save OPEN position")]
	private void _E000()
	{
		OpenPosition = base.transform.localPosition;
	}

	[ContextMenu("Save CLOSED position")]
	private new void _E001()
	{
		ClosedPosition = base.transform.localPosition;
	}

	public override void Awake()
	{
		base.Awake();
		_E049<GameWorld>.Instance._E007(this);
	}

	public override void OnDestroy()
	{
		if (_E049<GameWorld>.Instantiated)
		{
			_E049<GameWorld>.Instance._E008(this);
		}
		base.OnDestroy();
	}

	public override void OnValidate()
	{
		base.CurrentAngle = GetAngle((DoorState != EDoorState.Open) ? EDoorState.Shut : EDoorState.Open);
		if ((ClosedPosition - OpenPosition).sqrMagnitude != 0f)
		{
			base.transform.localPosition = Vector3.Lerp(OpenPosition, ClosedPosition, (DoorState != EDoorState.Open) ? 1 : 0);
		}
	}

	protected override IEnumerator SmoothDoorOpenCoroutine(EDoorState state)
	{
		if (_handle != null && state == EDoorState.Open)
		{
			StartCoroutine(_handle._E003());
			yield return new WaitForSeconds(((IEnumerable<Keyframe>)_handle.OpenAnimation.keys).FirstOrDefault((Func<Keyframe, bool>)_E234._E000).time);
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
		float currentAngle = base.CurrentAngle;
		float num = 0f;
		float num2 = Mathf.DeltaAngle(base.CurrentAngle, angle);
		while (num < ProgressCurve._E005())
		{
			float num3 = ProgressCurve.Evaluate(num);
			base.CurrentAngle = currentAngle + num3 * num2;
			base.transform.localPosition = ((state != EDoorState.Open) ? Vector3.Lerp(ClosedPosition, OpenPosition, 1f - num3) : Vector3.Lerp(ClosedPosition, OpenPosition, num3));
			num += Time.deltaTime;
			yield return null;
		}
		base.transform.localPosition = ((state != EDoorState.Open) ? ClosedPosition : OpenPosition);
		DoorState = state;
		base.CurrentAngle = angle;
		if (state == EDoorState.Shut && ShutSound.Length > 0)
		{
			_E049<BetterAudio>.Instance._E00B(base.transform.position, ShutSound[UnityEngine.Random.Range(0, ShutSound.Length)], _E6C3._E00A(base.transform.position), BetterAudio.AudioSourceGroupType.Impacts, 50, UnityEngine.Random.Range(0.2f, 0.3f));
		}
	}
}
