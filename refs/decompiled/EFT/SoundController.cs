using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

namespace EFT;

public class SoundController : MonoBehaviour
{
	public AudioMixerGroup OccludedGroup;

	public AudioMixerGroup DirectGroup;

	public AudioMixerGroup ObstructedGroup;

	public Transform AudioListenerTransform;

	private static SoundController m__E000;

	public static SoundController Instance
	{
		get
		{
			if (SoundController.m__E000 == null)
			{
				SoundController.m__E000 = Object.FindObjectOfType<SoundController>();
			}
			if (SoundController.m__E000 == null)
			{
				GameObject gameObject = new GameObject(_E914._E000(39110));
				SoundController.m__E000 = gameObject.AddComponent<SoundController>();
				SoundController.m__E000._E002(Object.FindObjectOfType<AudioListener>());
			}
			return SoundController.m__E000;
		}
	}

	private void Start()
	{
		StartCoroutine(_E000());
	}

	private IEnumerator _E000()
	{
		while (AudioListenerTransform == null)
		{
			_E002(Object.FindObjectOfType<AudioListener>());
			yield return new WaitForSeconds(1f);
		}
	}

	public float _E001(Vector3 _E000)
	{
		return Vector3.Distance(AudioListenerTransform.position, _E000);
	}

	public void _E002(AudioListener _E000)
	{
		if (_E000 != null)
		{
			AudioListenerTransform = _E000.gameObject.transform;
		}
	}
}
