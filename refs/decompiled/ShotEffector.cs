using System;
using System.Linq;
using EFT.Animations;
using EFT.InventoryLogic;
using UnityEngine;

[Serializable]
public class ShotEffector : IEffector
{
	[Serializable]
	public class ShotVal
	{
		public ComponentType From;

		public Target To;

		public ComponentType Component;

		public float Intensity;

		private Spring _target;

		private int _component;

		private int _from;

		public void _E000(Spring _E000, Spring _E001, Spring _E002)
		{
			switch (To)
			{
			case Target.RootRotation:
				_target = _E000;
				break;
			case Target.HandsPosition:
				_target = _E002;
				break;
			case Target.HandsRotation:
				_target = _E001;
				break;
			}
			_component = (int)Component;
			_from = (int)From;
			if (_target == null)
			{
				Debug.LogError(_E914._E000(43257));
			}
		}

		public void _E001(Vector3 _E000)
		{
			_target._E007(_component, _E000[_from] * Intensity);
		}
	}

	[_E170(0f, 100f, -1f)]
	public Vector2 RecoilStrengthXY;

	[_E170(0f, 100f, -1f)]
	public Vector2 RecoilStrengthZ;

	[_E170(-360f, 360f, -1f)]
	public Vector2 RecoilDegree;

	public Vector3 RecoilDirection;

	public Vector2 RecoilRadian;

	[_E171("From 60;To 120;Component 60;Intensity 80", false)]
	public ShotVal[] ShotVals;

	public float Intensity = 1f;

	public float Stiffness = 1f;

	public _E170 Recoil;

	public _E170 RecoilPower;

	private Weapon _weapon;

	private _E51A _skills;

	public float _E000(float _E000)
	{
		return _E000 * (7f / 60f);
	}

	public void _E293(PlayerSpring _E000)
	{
		ShotVal[] shotVals = ShotVals;
		foreach (ShotVal shotVal in shotVals)
		{
			shotVal._E000(_E000.CameraRotation, _E000.Recoil, _E000.HandsPosition);
		}
		RecoilRadian = RecoilDegree * ((float)Math.PI / 180f);
	}

	public void _E294(float _E000 = 0f)
	{
		RecoilRadian = RecoilDegree * ((float)Math.PI / 180f);
		float f = UnityEngine.Random.Range(RecoilRadian.x, RecoilRadian.y);
		float num = UnityEngine.Random.Range(RecoilStrengthXY.x, RecoilStrengthXY.y);
		float num2 = UnityEngine.Random.Range(RecoilStrengthZ.x, RecoilStrengthZ.y);
		RecoilDirection = new Vector3((0f - Mathf.Sin(f)) * num * Intensity, Mathf.Cos(f) * num * Intensity, num2 * Intensity);
		ShotVal[] shotVals = ShotVals;
		foreach (ShotVal shotVal in shotVals)
		{
			shotVal._E001(RecoilDirection);
		}
	}

	internal void _E001(Weapon _E000, _E51A _E001)
	{
		_skills = _E001;
		if (_weapon != null)
		{
			_weapon.Qualities.ElementAt(0)._E000 -= _E002;
		}
		_weapon = _E000;
		_weapon.Qualities.ElementAt(0)._E000 += _E002;
		_weapon._E0CD();
		RecoilDegree = new Vector2(_weapon.Template.RecoilAngle - _weapon.Template.RecolDispersion, _weapon.Template.RecoilAngle + _weapon.Template.RecolDispersion);
		RecoilRadian = RecoilDegree * ((float)Math.PI / 180f);
	}

	private void _E002()
	{
		WeaponTemplate template = _weapon.Template;
		float num = 1f + _weapon.GetRecoilDelta - _skills.RecoilControlImprove.Value / 100f;
		RecoilStrengthXY = new Vector2(0.85f, 1.15f) * _E000(template.RecoilForceUp * num);
		RecoilStrengthZ = new Vector2(0.65f, 1.05f) * _E000(template.RecoilForceBack * num);
		ShotVals[3].Intensity = template.CameraRecoil;
		ShotVals[4].Intensity = 0f - template.CameraRecoil;
	}

	public string _E295()
	{
		throw new NotImplementedException();
	}
}
