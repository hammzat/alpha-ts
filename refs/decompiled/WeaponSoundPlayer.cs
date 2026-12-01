using EFT;
using UnityEngine;
using UnityEngine.Audio;

public class WeaponSoundPlayer : BaseSoundPlayer
{
	private const int Beats = 16;

	private const float SOUND_SPEED = 340.29f;

	public SoundBank Body;

	public SoundBank Tail;

	public SoundBank BodySilenced;

	public SoundBank TailSilenced;

	private bool _isSilenced;

	private Player.FirearmController _firearm;

	private _E651 _queue;

	private bool _isFiring;

	private float _firingLoopLength;

	public bool Non_auto;

	private float _releaseTime;

	private float _pitch = 1f;

	private float _balance = 1f;

	private float _distance;

	private float _tailLn;

	private float _start;

	private float _delay;

	private bool _routineIsWorking;

	private int _playerId;

	public bool IsSilenced
	{
		get
		{
			return _isSilenced;
		}
		set
		{
			_isSilenced = value;
			if (BodySilenced == null)
			{
				BodySilenced = Body;
			}
			if (TailSilenced == null)
			{
				TailSilenced = Tail;
			}
			_firingLoopLength = ((!IsSilenced) ? Body.ClipLength : BodySilenced.ClipLength);
		}
	}

	public bool IsAutoWeapon => !Non_auto;

	public float ReleaseTime
	{
		set
		{
			_releaseTime = value + 0.1f;
		}
	}

	public float BeatLn => _firingLoopLength / 16f;

	private void OnDestroy()
	{
		if (_isFiring)
		{
			OnBreakLoopRoutine();
		}
		Release();
	}

	private void OnDisable()
	{
		if (_isFiring)
		{
			OnBreakLoopRoutine();
		}
		Release();
	}

	public override void Init(_E49D firearmController, Transform weaponHierarchy, int playerId)
	{
		_playerId = playerId;
		base.Init(firearmController, weaponHierarchy, _playerId);
		_firearm = firearmController as Player.FirearmController;
		_routineIsWorking = false;
		if (_firearm != null && IsAutoWeapon)
		{
			_firearm._E000 += OnBreakLoop;
		}
		if (!(BodySilenced == null) || !(Body == null))
		{
			_firingLoopLength = ((!IsSilenced) ? Body.ClipLength : BodySilenced.ClipLength);
		}
	}

	public void Update()
	{
		if (_queue != null)
		{
			_queue._E000(_weaponHierarchy.position);
			if (Time.time > _releaseTime)
			{
				Release();
			}
		}
	}

	private void Release()
	{
		if (_queue != null)
		{
			if (_E049<BetterAudio>.Instantiated)
			{
				_E049<BetterAudio>.Instance._E002(_queue);
			}
			_queue = null;
		}
		_routineIsWorking = false;
		StopAllCoroutines();
	}

	public void FireBullet(bool malfunctioned = false)
	{
		SoundBank soundBank = ((!IsSilenced) ? Body : BodySilenced);
		if (!(soundBank == null) && !_isFiring)
		{
			if (_queue == null)
			{
				_queue = _E049<BetterAudio>.Instance._E000(BetterAudio.AudioSourceGroupType.Gunshots);
				_queue._E000(_weaponHierarchy.position);
				_queue.AudioSources[0]._E24C(soundBank.Rolloff);
				_queue.AudioSources[1]._E24C(soundBank.Rolloff);
				_queue.AudioSources[0]._E24D(_E049<BetterAudio>.Instance.GunshotMixerGroup);
				_queue.AudioSources[1]._E24D(_E049<BetterAudio>.Instance.GunshotMixerGroup);
			}
			if (IsAutoWeapon)
			{
				_isFiring = true;
			}
			AudioClip _E000 = null;
			AudioClip _E001 = null;
			_distance = GetDistance();
			if (Player.PointOfView == EPointOfView.ThirdPerson)
			{
				AudioMixerGroup audioMixerGroup = _E049<BetterAudio>.Instance._E009(base.transform.position, _distance);
				_queue.AudioSources[0]._E24D(audioMixerGroup);
				_queue.AudioSources[1]._E24D(audioMixerGroup);
			}
			soundBank._E002(ref _E000, ref _E001, ref _balance, (int)EnvironmentManager.Environment, _distance);
			_pitch = 1f + Random.Range(-0.063f, 0.063f);
			float num = Mathf.Max((!(_E000 != null)) ? 0f : _E000.length, (!(_E001 != null)) ? 0f : _E001.length);
			_delay = _distance / 340.29f;
			_start = Time.time;
			_releaseTime = _start + 99f;
			_queue._E001(_E000, _E001, _balance, _start + _delay, (!Non_auto) ? 0f : (num / _pitch), soundBank.BaseVolume, _pitch);
			if ((!_firearm._E003 || malfunctioned) && IsAutoWeapon)
			{
				SoundBank soundBank2 = ((!IsSilenced) ? Tail : TailSilenced);
				AudioClip _E0002 = null;
				AudioClip _E0012 = null;
				soundBank2._E002(ref _E0002, ref _E0012, ref _balance, (int)EnvironmentManager.Environment, _distance);
				float num2 = Mathf.Max((!(_E0002 != null)) ? 0f : _E0002.length, (!(_E0012 != null)) ? 0f : _E0012.length);
				_queue._E001(_E0002, _E0012, _balance, _start + _delay + BeatLn / _pitch, num2 / _pitch, soundBank2.BaseVolume, _pitch);
				StopAllCoroutines();
				_routineIsWorking = false;
				_isFiring = false;
				_releaseTime = _start + _delay + BeatLn / _pitch + num2 / _pitch;
			}
		}
	}

	private void OnBreakLoop()
	{
		if (!_routineIsWorking && base.gameObject.activeSelf && _isFiring)
		{
			OnBreakLoopRoutine();
		}
	}

	private void OnBreakLoopRoutine()
	{
		_routineIsWorking = true;
		float num = Time.time - _start;
		int num2 = (int)(num / BeatLn) + 1;
		AudioClip _E000 = null;
		AudioClip _E001 = null;
		SoundBank soundBank = ((!IsSilenced) ? Tail : TailSilenced);
		soundBank._E002(ref _E000, ref _E001, ref _balance, (int)EnvironmentManager.Environment, _distance);
		float num3 = Mathf.Max((!(_E000 != null)) ? 0f : _E000.length, (!(_E001 != null)) ? 0f : _E001.length);
		if (_queue != null)
		{
			_queue._E001(_E000, _E001, _balance, _start + _delay + (float)num2 * BeatLn / _pitch, num3 / _pitch, soundBank.BaseVolume, _pitch);
		}
		_isFiring = false;
		_routineIsWorking = false;
		_releaseTime = _start + _delay + (float)num2 * BeatLn / _pitch + num3 / _pitch;
	}

	private float GetDistance()
	{
		return _E6C3._E00A(_weaponHierarchy.position);
	}
}
