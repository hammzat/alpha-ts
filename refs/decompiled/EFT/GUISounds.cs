using System.Collections;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Audio;

namespace EFT;

public class GUISounds : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _E799
	{
		internal int _E000;

		internal GUISounds _E001;

		internal void _E000()
		{
			_E001._E002(this._E000);
		}
	}

	[CompilerGenerated]
	private sealed class _E79A
	{
		internal ResourceKey _E000;

		internal _E01F<_E02C>._E020[] _E001;

		internal GUISounds _E002;

		internal void _E000()
		{
			AudioClip clip = _E049<_E024>.Instance._E003<AudioClip>(this._E000.path);
			_E002.m__E000.PlayOneShot(clip);
			_E01E._E000(_E001);
		}
	}

	private AudioSource m__E000;

	private AudioSource m__E001;

	private AudioMixer m__E002;

	private Coroutine m__E003;

	internal IEnumerator _E000(AudioSource _E000)
	{
		ResourceRequest resourceRequest = Resources.LoadAsync<AudioMixer>(_E914._E000(60827));
		yield return resourceRequest;
		this.m__E002 = (AudioMixer)resourceRequest.asset;
		this.m__E000 = _E000;
		this.m__E001 = base.gameObject.AddComponent<AudioSource>();
		this.m__E000.outputAudioMixerGroup = this.m__E002.FindMatchingGroups(_E914._E000(45536)).First();
		this.m__E001.outputAudioMixerGroup = this.m__E002.FindMatchingGroups(_E914._E000(45541)).First();
		this.m__E001.playOnAwake = false;
	}

	public void _E001(string _E000, EInventorySoundType _E001)
	{
		AudioClip audioClip = _E004(_E000, _E001);
		if (audioClip == null)
		{
			Debug.LogWarning(_E914._E000(45376) + _E000 + _E914._E000(45369) + _E001);
		}
		else
		{
			this.m__E000.PlayOneShot(audioClip);
		}
	}

	internal void _E002(int _E000)
	{
		if (_E000 == 1)
		{
			_E000 = 2;
		}
		else if (_E000 == 2)
		{
			_E000 = 1;
		}
		AudioClip audioClip = Resources.Load<AudioClip>(_E914._E000(45375) + _E000);
		_E003();
		this.m__E001.clip = audioClip;
		this.m__E001.Play();
		this.m__E003 = StaticManager.Instance._E001(audioClip.length, delegate
		{
			_E002(_E000);
		});
	}

	internal void _E003()
	{
		if (this.m__E003 != null)
		{
			StopCoroutine(this.m__E003);
		}
		this.m__E001.Stop();
		this.m__E001.clip = null;
	}

	public static AudioClip _E004(string _E000, EInventorySoundType _E001)
	{
		return Resources.Load<AudioClip>(_E914._E000(45357) + _E000 + _E914._E000(45369) + _E001);
	}

	public void _E005(ResourceKey _E000)
	{
		_E01F<_E02C>._E020[] array = _E049<_E024>.Instance._E005(new string[1] { _E000.path });
		_E027._E006(array, delegate
		{
			AudioClip clip = _E049<_E024>.Instance._E003<AudioClip>(_E000.path);
			this.m__E000.PlayOneShot(clip);
			_E01E._E000(array);
		});
	}

	public void _E006()
	{
		string text = _E914._E000(45336);
		AudioClip audioClip = Resources.Load<AudioClip>(text);
		if (audioClip == null)
		{
			Debug.LogWarning(_E914._E000(45376) + text);
		}
		else
		{
			this.m__E000.PlayOneShot(audioClip);
		}
	}
}
