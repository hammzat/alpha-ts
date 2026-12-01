using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

public class BaseSoundPlayer : MonoBehaviour
{
	[Serializable]
	public class SoundElement
	{
		public string EventName = string.Empty;

		public AudioClip[] SoundClips;

		public AudioClip RandomSoundClip => (SoundClips == null || SoundClips.Length <= 0) ? null : SoundClips[UnityEngine.Random.Range(0, SoundClips.Length)];
	}

	private const string UberviewPattern = "EventName 150;SoundClips 180;";

	private BetterSource _clipsSource;

	protected Transform _weaponHierarchy;

	public Player Player;

	[SerializeField]
	public List<SoundElement> AdditionalSounds = new List<SoundElement>();

	[SerializeField]
	public SoundElement[] MainSounds = new SoundElement[8]
	{
		new SoundElement
		{
			EventName = "ShellEject"
		},
		new SoundElement
		{
			EventName = "AddAmmoInChamber"
		},
		new SoundElement
		{
			EventName = "OnBoltCatch"
		},
		new SoundElement
		{
			EventName = "OffBoltCatch"
		},
		new SoundElement
		{
			EventName = "SetFiremode1"
		},
		new SoundElement
		{
			EventName = "SetFiremode0"
		},
		new SoundElement
		{
			EventName = "MagOut"
		},
		new SoundElement
		{
			EventName = "MagIn"
		}
	};

	public virtual void Init(_E49D handsController, Transform weaponHierarchy, int playerId)
	{
		_weaponHierarchy = weaponHierarchy;
		GetComponent<MecanimEventEmitter>()._E000 += EventReceiver;
	}

	public void EventReceiver(string eventName)
	{
		SoundElement soundElement = Array.Find(MainSounds, (SoundElement _E000) => _E000.EventName == eventName);
		if (soundElement != null)
		{
			PlayClip(soundElement.RandomSoundClip);
		}
		SoundElement soundElement2 = AdditionalSounds.Find((SoundElement _E000) => _E000.EventName == eventName);
		if (soundElement2 != null)
		{
			PlayClip(soundElement2.RandomSoundClip);
		}
	}

	private void PlayClip(AudioClip clip)
	{
		if (!(clip == null))
		{
			Transform transform = _weaponHierarchy ?? base.transform;
			_clipsSource = _E049<BetterAudio>.Instance._E00B(transform.position, clip, _E6C3._E00A(transform.position), BetterAudio.AudioSourceGroupType.Weaponry, 25, 1f, _E006: true);
			if (_clipsSource != null)
			{
				_clipsSource.transform.parent = transform.parent;
			}
		}
	}
}
