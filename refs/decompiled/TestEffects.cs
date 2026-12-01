using System.Collections;
using Systems.Effects;
using UnityEngine;

public class TestEffects : MonoBehaviour
{
	public int ID;

	public Camera Camera;

	public Effects Effects;

	private IEnumerator Start()
	{
		if (_E049<Effects>.Instantiated)
		{
			_E049<Effects>._E001(_E049<Effects>.Instance);
		}
		_E049<Effects>._E000(Effects);
		_E6C3._E005(Camera);
		_E041<_E16C> obj = _E14B._E000(base.StartCoroutine);
		yield return obj;
		_E14A.Manager = obj.Result;
		yield return _E14A.Manager._E06C(_E914._E000(2891), _E914._E000(91872));
		BetterAudio betterAudio = Object.FindObjectOfType<BetterAudio>() ?? new GameObject(_E914._E000(44041)).AddComponent<BetterAudio>();
		if (_E049<BetterAudio>.Instantiated)
		{
			_E049<BetterAudio>._E001(_E049<BetterAudio>.Instance);
		}
		_E049<BetterAudio>._E000(betterAudio);
		betterAudio._E003();
	}

	private void Update()
	{
		if (Input.GetMouseButtonDown(0))
		{
			Ray ray = _E6C3.Camera.ScreenPointToRay(Input.mousePosition);
			if (Physics.Raycast(ray, out var hitInfo))
			{
				_E049<Effects>.Instance._E003(ID, hitInfo.point, hitInfo.normal);
			}
		}
	}
}
