using System;
using System.Runtime.CompilerServices;
using Systems.Effects;
using UnityEngine;

namespace EFT;

public class Grenade : MonoBehaviour
{
	private Rigidbody m__E000;

	[SerializeField]
	private float _timeLeft = 3f;

	private WeaponSounds m__E001;

	private Action<_E31D, Vector3, Grenade> m__E002;

	[CompilerGenerated]
	private Player m__E003;

	[CompilerGenerated]
	private _E31D _E004;

	public Player Player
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

	public _E31D GrenadeItem
	{
		[CompilerGenerated]
		get
		{
			return _E004;
		}
		[CompilerGenerated]
		private set
		{
			_E004 = value;
		}
	}

	public event Action<_E31D, Vector3, Grenade> _E000
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			this.m__E002 = (Action<_E31D, Vector3, Grenade>)Delegate.Combine(this.m__E002, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			this.m__E002 = (Action<_E31D, Vector3, Grenade>)Delegate.Remove(this.m__E002, value);
		}
	}

	private void Awake()
	{
		CapsuleCollider capsuleCollider = base.gameObject.AddComponent<CapsuleCollider>();
		capsuleCollider.radius = 0.03f;
		capsuleCollider.center = new Vector3(0f, -0.3921349f, 0.017f);
		capsuleCollider.height = 0.1f;
		capsuleCollider.direction = 2;
		this.m__E000 = base.gameObject.AddComponent<Rigidbody>();
		this.m__E000.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
		this.m__E001 = _E049<_E024>.Instance._E000<WeaponSounds>(_E914._E000(3041));
	}

	public void _E000(Vector3 _E000)
	{
		this.m__E000.AddForce(_E000, ForceMode.Impulse);
	}

	public void _E001(Player _E000, _E31D _E001, float _E002)
	{
		Player = _E000;
		GrenadeItem = _E001;
		_timeLeft = GrenadeItem.GetExplDelay - _E002;
	}

	private void Update()
	{
		_E002(Time.deltaTime);
	}

	private void _E002(float _E000)
	{
		_timeLeft -= _E000;
		if (_timeLeft <= 0f)
		{
			_E003();
			UnityEngine.Object.DestroyImmediate(base.gameObject);
		}
	}

	private void _E003()
	{
		_E049<Effects>.Instance._E004(_E914._E000(53679), base.transform.position, Vector3.up);
		if (this.m__E002 != null)
		{
			this.m__E002(GrenadeItem, base.transform.position, this);
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (!collision.gameObject.name.Contains(_E914._E000(53656)))
		{
			_E049<BetterAudio>.Instance._E00C(base.transform.position, this.m__E001.GrenadeDropSoundBank, _E6C3._E00A(base.transform.position), 1f, -1f);
		}
	}
}
