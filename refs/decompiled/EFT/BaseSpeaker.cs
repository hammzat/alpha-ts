using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT;

public class BaseSpeaker : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _E65B
	{
		internal EPhraseTrigger _E000;

		internal bool _E000(TagBank _E000)
		{
			return _E000 != null && _E000.Trigger == this._E000;
		}
	}

	public Dictionary<EPhraseTrigger, TagBank> PhrasesBanks = new Dictionary<EPhraseTrigger, TagBank>();

	public EPointOfView Pov = EPointOfView.ThirdPerson;

	private int m__E000;

	public float ReleaseTime;

	private BetterSource m__E001;

	public EPhraseTrigger QueuedEvent;

	public ETagStatus QueuedTags;

	public float QueuedDelay;

	public ETagStatus BreathStatus;

	public bool BreathIsOn;

	private bool m__E002;

	[CompilerGenerated]
	private int m__E003;

	[CompilerGenerated]
	private _E65D[] m__E004;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return this.m__E003;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E003 = value;
		}
	}

	public _E65D[] Phrases
	{
		[CompilerGenerated]
		get
		{
			return this.m__E004;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E004 = value;
		}
	}

	public bool Busy => Time.time < ReleaseTime;

	public BetterSource Source
	{
		get
		{
			if (this.m__E001 != null)
			{
				return this.m__E001;
			}
			this.m__E001 = _E049<BetterAudio>.Instance._E010(BetterAudio.AudioSourceGroupType.Speech);
			this.m__E001.transform.SetParent(base.transform, worldPositionStays: false);
			this.m__E001.transform.localPosition = Vector3.zero;
			return this.m__E001;
		}
	}

	private void OnDestroy()
	{
		if (this.m__E001 != null)
		{
			this.m__E001._E243();
			this.m__E001 = null;
		}
		_E65E.Instance._E001(this);
	}

	public void _E000(EPhraseTrigger _E000, ETagStatus _E001, float _E002)
	{
		QueuedEvent = _E000;
		QueuedTags = _E001;
		QueuedDelay = _E002;
	}

	public void _E001(ETagStatus _E000, bool _E001)
	{
		if (BreathIsOn != _E001)
		{
			BreathIsOn = _E001;
			if (BreathIsOn)
			{
				StartCoroutine(_E002());
			}
		}
	}

	public IEnumerator _E002()
	{
		while (BreathIsOn)
		{
			_E004(EPhraseTrigger.OnBreath, BreathStatus);
			yield return new WaitForSeconds((!Busy) ? 1f : (ReleaseTime - Time.time));
		}
	}

	public void _E003()
	{
		this.m__E002 = true;
	}

	public TagBank _E004(EPhraseTrigger _E000, ETagStatus _E001)
	{
		TagBank tagBank = PhrasesBanks[_E000];
		if (tagBank == null)
		{
			return null;
		}
		if (Busy && tagBank.Importance <= this.m__E000)
		{
			return null;
		}
		if (Busy)
		{
			QueuedEvent = EPhraseTrigger.None;
		}
		TaggedClip taggedClip = tagBank._E001((int)_E001);
		if (taggedClip == null)
		{
			return null;
		}
		float num = _E6C3._E00A(Source.transform.position);
		if (num < (float)(taggedClip.Falloff + 5))
		{
			Source.source1.spatialBlend = ((Pov == EPointOfView.ThirdPerson) ? 1 : 0);
			Source._E24C(taggedClip.Falloff);
			_E005(num);
			if (taggedClip.Clip == null)
			{
				Debug.Log(tagBank.name + _E914._E000(39094));
				return null;
			}
			Source._E248(taggedClip.Clip, null, 1f, taggedClip.Volume);
			ReleaseTime = Time.time + taggedClip.Clip.length + 0.1f;
			this.m__E000 = tagBank.Importance;
			return tagBank;
		}
		return null;
	}

	private void _E005(float _E000)
	{
		if (Pov == EPointOfView.FirstPerson)
		{
			Source._E24D(_E049<BetterAudio>.Instance.VeryStandartMixerGroup);
		}
		else
		{
			Source._E24D(_E049<BetterAudio>.Instance._E00A(Source.transform.position, _E000));
		}
	}

	public virtual void _E250(EPlayerSide _E000, int _E001)
	{
		TagBank[] source = _E049<_E024>.Instance._E003<PhraseSounds>(_E914._E000(3001))._E000(_E000);
		string[] names = Enum.GetNames(typeof(EPhraseTrigger));
		string[] array = names;
		foreach (string value in array)
		{
			EPhraseTrigger ePhraseTrigger = (EPhraseTrigger)(int)Enum.Parse(typeof(EPhraseTrigger), value);
			PhrasesBanks.Add(ePhraseTrigger, source.FirstOrDefault((TagBank tagBank) => tagBank != null && tagBank.Trigger == ePhraseTrigger));
		}
		Id = _E001;
		_E65E.Instance._E000(this);
	}

	public void Update()
	{
		if (Busy)
		{
			return;
		}
		if (QueuedEvent == EPhraseTrigger.None)
		{
			if (this.m__E002)
			{
				UnityEngine.Object.Destroy(this);
			}
			if ((bool)this.m__E001)
			{
				this.m__E001._E243();
				this.m__E001 = null;
			}
		}
		else if (QueuedDelay > 0f)
		{
			QueuedDelay -= Time.deltaTime;
		}
		else
		{
			_E004(QueuedEvent, QueuedTags);
			QueuedEvent = EPhraseTrigger.None;
		}
	}
}
