using System.Collections.Generic;
using UnityEngine;

namespace Systems.Effects;

public class WindPool : MonoBehaviour
{
	private class _E8A0
	{
		public WindZone WindZone;

		public Transform Transform;

		public float DeathTime;

		private float _E000;

		private float _E001;

		private float _E002;

		public void Start(float time, float radius, float intensity, Vector3 position)
		{
			_E002 = Time.time;
			DeathTime = _E002 + time;
			_E000 = intensity;
			_E001 = 1f / time;
			WindZone.radius = radius;
			Transform.position = position;
		}

		public void Update(float time)
		{
			float num = time - _E002;
			float value = _E005.IntensityCurve.Evaluate(num * _E001) * _E000;
			value = Mathf.Clamp01(value);
			WindZone.windMain = value;
			WindZone.windTurbulence = value;
		}
	}

	private const float _E000 = 20f;

	private const float _E001 = 1f;

	private const float _E002 = 1f;

	public AnimationCurve IntensityCurve;

	private static LinkedList<_E8A0> _E003 = new LinkedList<_E8A0>();

	private static LinkedList<_E8A0> _E004 = new LinkedList<_E8A0>();

	private static WindPool _E005;

	private void Awake()
	{
		_E005 = this;
		_E003.Clear();
		_E004.Clear();
	}

	private void Update()
	{
		if (_E004.Count == 0)
		{
			return;
		}
		float time = Time.time;
		LinkedListNode<_E8A0> linkedListNode = _E004.First;
		while (linkedListNode != null)
		{
			_E8A0 value = linkedListNode.Value;
			if (value.DeathTime < Time.time)
			{
				if (value.WindZone.gameObject != null)
				{
					value.WindZone.windMain = 0f;
					value.Transform.position = new Vector3(0f, -1000f, 0f);
				}
				LinkedListNode<_E8A0> node = linkedListNode;
				linkedListNode = linkedListNode.Next;
				_E004.Remove(node);
				_E003.AddLast(node);
			}
			else
			{
				linkedListNode = linkedListNode.Next;
				value.Update(time);
			}
		}
	}

	public static void Add(Vector3 position, float radius = 20f, float intensity = 1f, float time = 1f)
	{
		_E8A0 obj;
		if (_E003.Count == 0)
		{
			obj = new _E8A0();
			GameObject gameObject = new GameObject(_E914._E000(96454), typeof(WindZone));
			obj.Transform = gameObject.transform;
			obj.WindZone = gameObject.GetComponent<WindZone>();
			obj.WindZone.mode = WindZoneMode.Spherical;
			obj.WindZone.windPulseMagnitude = 0.1f;
			obj.WindZone.windPulseFrequency = 1f;
			_E004.AddLast(obj);
		}
		else
		{
			LinkedListNode<_E8A0> first = _E003.First;
			_E003.Remove(first);
			_E004.AddLast(first);
			obj = first.Value;
		}
		obj.Start(time, radius, intensity, position);
	}
}
