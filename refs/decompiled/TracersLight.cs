using System.Collections.Generic;
using EFT;
using EFT.Ballistics;
using UnityEngine;

public class TracersLight : MonoBehaviour
{
	public ParticleSystem ParticleSystemObject;

	[ColorUsage(true, true, 0f, 8f, 0.125f, 3f)]
	public Color Color;

	public float MaxDistance = 20f;

	private TracerParticleSystemAdapter m__E000;

	private List<BallisticCalculator> m__E001;

	private readonly HashSet<_E4DD> _E002 = new HashSet<_E4DD>();

	private void Awake()
	{
		if (this.m__E000 == null)
		{
			this.m__E000 = GetComponent<TracerParticleSystemAdapter>();
		}
		if (this.m__E001 == null)
		{
			GameWorld gameWorld = Object.FindObjectOfType<GameWorld>();
			if (!(gameWorld == null))
			{
				this.m__E001 = gameWorld.BallisticCalculatorsCachedList;
			}
		}
	}

	private void Update()
	{
		float deltaTime = Time.deltaTime;
		float num = MaxDistance / deltaTime;
		if (this.m__E001 == null)
		{
			return;
		}
		foreach (BallisticCalculator item in this.m__E001)
		{
			List<_E4DD> shots = item.Shots;
			foreach (_E4DD item2 in shots)
			{
				List<Vector3> positionHistory = item2.PositionHistory;
				bool flag = (float)positionHistory.Count * item2.Speed > num;
				float sqrMagnitude = (item2.PositionHistory[0] - item2.PositionHistory[item2.PositionHistory.Count - 1]).sqrMagnitude;
				if ((flag || item2.BulletState != _E4DD.EBulletState.Flying) && sqrMagnitude > Mathf.Epsilon)
				{
					if (!_E002.Contains(item2))
					{
						_E000(item2);
						_E002.Add(item2);
					}
					else if (item2.IsShotFinished)
					{
						_E002.Remove(item2);
					}
				}
			}
		}
	}

	private void _E000(_E4DD _E000)
	{
		_E260 obj = (_E260)_E000.Ammo;
		if (!obj.Tracer)
		{
			return;
		}
		bool flag = _E000.BulletState == _E4DD.EBulletState.DeviationHit || _E000.BulletState == _E4DD.EBulletState.RicochetHit;
		List<Vector3> positionHistory = _E000.PositionHistory;
		Vector3 vector = positionHistory[0];
		Vector3 vector2 = positionHistory[positionHistory.Count - 1];
		Vector3 vector3 = vector2 - vector;
		float magnitude = vector3.magnitude;
		float num = magnitude * 60f / _E000.Speed;
		float num2 = obj.TracerDistance / magnitude;
		float num3 = ((_E000.FragmentIndex != 0) ? num : 0f);
		Color = obj.TracerColor._E000();
		this.m__E000._E000(vector, vector3.normalized, _E000.Speed, num, num3, Color, _E001(_E000, num2));
		if (flag && _E000.Fragments != null)
		{
			_E4DD[] fragments = _E000.Fragments;
			foreach (_E4DD obj2 in fragments)
			{
				this._E000(obj2);
			}
		}
	}

	private AnimationCurve _E001(_E4DD _E000, float _E001)
	{
		List<Keyframe> list = new List<Keyframe>();
		Keyframe item = new Keyframe
		{
			time = _E001,
			value = 0f,
			inTangent = 0f,
			outTangent = 1.5708f
		};
		list.Add(item);
		Keyframe item2 = new Keyframe
		{
			time = _E001 + 0.001f,
			value = 1f,
			inTangent = -1.5708f,
			outTangent = 0f
		};
		list.Add(item2);
		if (_E000.BulletState == _E4DD.EBulletState.Flying)
		{
			Keyframe item3 = new Keyframe
			{
				time = 0.8f,
				value = 1f,
				inTangent = 0f
			};
			list.Add(item3);
			Keyframe item4 = new Keyframe
			{
				time = 0.95f,
				value = 0f
			};
			list.Add(item4);
		}
		return new AnimationCurve(list.ToArray());
	}
}
