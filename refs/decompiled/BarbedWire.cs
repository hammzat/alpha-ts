using System.Collections.Generic;
using EFT;
using UnityEngine;

public class BarbedWire : MonoBehaviour
{
	private class _E22E
	{
		public BodyPartCollider bodyPart;

		public float sliceLength;

		public Vector3 lastPosition;
	}

	private const float m__E000 = 0.5f;

	private const float m__E001 = 1f;

	private const float m__E002 = 0.15f;

	private const float _E003 = 0.5f;

	private float _E004;

	[SerializeField]
	private SoundBank _soundBank;

	private Dictionary<Collider, _E22E> _E005 = new Dictionary<Collider, _E22E>();

	private Dictionary<_E495, int> _E006 = new Dictionary<_E495, int>();

	private void OnTriggerEnter(Collider colliderPart)
	{
		BodyPartCollider component = colliderPart.GetComponent<BodyPartCollider>();
		if (!(component == null))
		{
			_E005[colliderPart] = new _E22E
			{
				bodyPart = component,
				lastPosition = colliderPart.transform.position
			};
			if (!_E006.ContainsKey(component.Health))
			{
				_E006[component.Health] = 0;
				component.Health._E115(_E000: false);
				component.Health._E110(0.15f, Player.ESpeedLimit.BarbedWire);
			}
			Dictionary<_E495, int> dictionary2;
			Dictionary<_E495, int> dictionary = (dictionary2 = _E006);
			_E495 health;
			_E495 key = (health = component.Health);
			int num = dictionary2[health];
			dictionary[key] = num + 1;
			_E002();
		}
	}

	private void OnTriggerExit(Collider colliderPart)
	{
		if (!_E005.ContainsKey(colliderPart))
		{
			return;
		}
		_E22E obj = _E005[colliderPart];
		_E000(colliderPart, obj);
		if (_E006.ContainsKey(obj.bodyPart.Health))
		{
			Dictionary<_E495, int> dictionary2;
			Dictionary<_E495, int> dictionary = (dictionary2 = _E006);
			_E495 health;
			_E495 key = (health = obj.bodyPart.Health);
			int num = dictionary2[health];
			dictionary[key] = num - 1;
			if (_E006[obj.bodyPart.Health] == 0)
			{
				obj.bodyPart.Health._E111(Player.ESpeedLimit.BarbedWire);
				_E006.Remove(obj.bodyPart.Health);
			}
		}
		_E005.Remove(colliderPart);
	}

	private void OnTriggerStay(Collider colliderPart)
	{
		if (!_E005.ContainsKey(colliderPart))
		{
			return;
		}
		_E22E obj = _E005[colliderPart];
		_E000(colliderPart, obj);
		foreach (_E495 key in _E006.Keys)
		{
			if (key.IsSprintEnabled)
			{
				key._E115(_E000: false);
			}
		}
	}

	private void _E000(Collider _E000, _E22E _E001)
	{
		if (!(_E001.lastPosition == _E000.transform.position))
		{
			_E001.sliceLength += (_E000.transform.position - _E001.lastPosition).magnitude;
			if (_E001.sliceLength >= 0.5f)
			{
				this._E001(_E001.sliceLength, _E000, _E001.bodyPart);
				_E001.sliceLength = 0f;
			}
			_E001.lastPosition = _E000.transform.position;
		}
	}

	private void _E001(float _E000, Collider _E001, BodyPartCollider _E002)
	{
		float damage = _E000 / 0.5f * 1f;
		_E4DC obj = new _E4DC
		{
			Damage = damage,
			Direction = Vector3.zero,
			HitCollider = _E001,
			HitNormal = Vector3.zero,
			HitPoint = Vector3.zero,
			HittedBallisticCollider = _E002,
			Player = null
		};
		_E002._E000(obj);
		this._E002();
	}

	private void _E002()
	{
		if (Time.time - _E004 >= 0.5f)
		{
			MonoBehaviourSingleton<BetterAudio>.Instance._E00C(base.transform.position, _soundBank, _E6C3._E00A(base.transform.position), 1f, -1f, EnvironmentManager.EnvironmentType.Outdoor, _E006: true);
			_E004 = Time.time;
		}
	}
}
