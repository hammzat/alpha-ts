using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Systems.Effects;
using UnityEngine;

namespace EFT;

internal sealed class LocalGameWorld : GameWorld
{
	private new int m__E000;

	[CompilerGenerated]
	private new static Func<WorldInteractiveObject, bool> m__E001;

	[CompilerGenerated]
	private static Func<WorldInteractiveObject, string> m__E002;

	[CompilerGenerated]
	private static Func<WorldInteractiveObject, WorldInteractiveObject> m__E003;

	internal new int _E000 => this.m__E000++;

	internal new void _E000(IDictionary<string, _E18C._E18D._E190> _E000)
	{
		try
		{
			Dictionary<string, WorldInteractiveObject> dictionary = (from worldInteractiveObject2 in UnityEngine.Object.FindObjectsOfType<WorldInteractiveObject>()
				where !string.IsNullOrEmpty(worldInteractiveObject2.Id)
				select worldInteractiveObject2).ToDictionary((WorldInteractiveObject worldInteractiveObject2) => worldInteractiveObject2.Id, (WorldInteractiveObject result) => result);
			if (_E000 == null)
			{
				return;
			}
			foreach (KeyValuePair<string, _E18C._E18D._E190> item in _E000)
			{
				WorldInteractiveObject worldInteractiveObject = dictionary[item.Key];
				worldInteractiveObject.KeyId = item.Value.KeyId;
				worldInteractiveObject.Name = item.Value.Name;
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public override IEnumerator _E05E(_E4E1 _E000, _E5CF<_E134> _E001 = null)
	{
		yield return base._E05E(_E000, _E001);
		GameObject gameObject = _E049<_E024>.Instance._E000<GameObject>(_E914._E000(2929));
		gameObject.transform.SetParent(base.transform, worldPositionStays: true);
		gameObject.transform.position = Vector3.zero;
		gameObject.transform.rotation = Quaternion.identity;
		if (_E049<Effects>.Instantiated)
		{
			_E049<Effects>._E001(_E049<Effects>.Instance);
		}
		_E049<Effects>._E000(gameObject.GetComponent<Effects>());
	}

	internal override void _E05C(World _E000)
	{
		base._E05C(_E000);
		base._E007._E000 += _E063;
	}

	protected override IEnumerator PreloadBundles()
	{
		yield return base.PreloadBundles();
		BetterAudio betterAudio = UnityEngine.Object.FindObjectOfType<BetterAudio>();
		if (betterAudio == null)
		{
			GameObject gameObject = new GameObject(_E914._E000(44041));
			gameObject.transform.SetParent(base.gameObject.transform);
			betterAudio = gameObject.AddComponent<BetterAudio>();
		}
		_E049<BetterAudio>._E000(betterAudio);
		StartCoroutine(betterAudio._E006());
	}

	public override void _E063(string _E000, Turnable.State _E001)
	{
		if (Turnables.ContainsKey(_E000) && Turnables[_E000].LampState != _E001)
		{
			Turnables[_E000]._E0BD(_E001);
		}
	}

	public override void _E061(_E4DD _E000)
	{
		if (!_E000.IsFlyingOutOfTime)
		{
			_E4DC obj = new _E4DC(_E000);
			_E000.HittedBallisticCollider._E085(obj);
			if (_effectsCommutator == null)
			{
				_effectsCommutator = _E049<Effects>.Instance.gameObject.GetComponent<EffectsCommutator>();
			}
			_effectsCommutator._E001(_E000);
		}
	}

	public override void _E064(_E4DC _E000)
	{
		base._E064(_E000);
		if (_effectsCommutator == null)
		{
			_effectsCommutator = _E049<Effects>.Instance.gameObject.GetComponent<EffectsCommutator>();
		}
		_effectsCommutator._E003(_E000);
	}

	protected override void OnDestroy()
	{
		_E049<Effects>._E001(_E049<Effects>.Instance);
		base.OnDestroy();
	}

	[CompilerGenerated]
	private new static bool _E001(WorldInteractiveObject _E000)
	{
		return !string.IsNullOrEmpty(_E000.Id);
	}

	[CompilerGenerated]
	private static string _E002(WorldInteractiveObject _E000)
	{
		return _E000.Id;
	}

	[CompilerGenerated]
	private static WorldInteractiveObject _E003(WorldInteractiveObject _E000)
	{
		return _E000;
	}
}
