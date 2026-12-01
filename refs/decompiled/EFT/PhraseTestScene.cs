using System.Collections;
using UnityEngine;

namespace EFT;

public class PhraseTestScene : MonoBehaviour
{
	public const string BEAR_SASHA_PHRASE_BUNDLE = "assets/content/audio/prefabs/phrases/bear/bearsashaphrasesounds.bundle";

	[SerializeField]
	private Camera _camera;

	private void Awake()
	{
		StartCoroutine(_E000());
	}

	private IEnumerator _E000()
	{
		_E6C3._E005(_camera);
		_E041<_E16C> obj = _E14B._E000(base.StartCoroutine);
		yield return obj;
		if (obj.Failed)
		{
			Debug.Log(_E914._E000(87348));
			yield break;
		}
		_E14A.Manager = obj.Result;
		StartCoroutine(_E001());
	}

	private IEnumerator _E001()
	{
		yield return _E14A.Manager._E06F(new string[1] { _E914._E000(87321) });
		if (_E049<BetterAudio>.Instantiated)
		{
			_E049<BetterAudio>._E001(_E049<BetterAudio>.Instance);
		}
		_E049<BetterAudio>._E000(new GameObject(_E914._E000(44041)).AddComponent<BetterAudio>());
		StartCoroutine(_E049<BetterAudio>.Instance._E006());
	}
}
