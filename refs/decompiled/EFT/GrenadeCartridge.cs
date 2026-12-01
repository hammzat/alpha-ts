using System;
using System.Runtime.CompilerServices;
using Systems.Effects;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT;

public class GrenadeCartridge : MonoBehaviour
{
	private const float m__E000 = 76f;

	private Player m__E001;

	private _E260 m__E002;

	private Item _E003;

	private Rigidbody _E004;

	private WeaponSounds _E005;

	private Action<Player, _E260, Item, Vector3> _E006;

	public event Action<Player, _E260, Item, Vector3> _E000
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			_E006 = (Action<Player, _E260, Item, Vector3>)Delegate.Combine(_E006, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			_E006 = (Action<Player, _E260, Item, Vector3>)Delegate.Remove(_E006, value);
		}
	}

	private void Awake()
	{
		CapsuleCollider capsuleCollider = base.gameObject.AddComponent<CapsuleCollider>();
		capsuleCollider.radius = 0.03f;
		capsuleCollider.center = new Vector3(0f, 0f, -0.005f);
		capsuleCollider.height = 0.12f;
		capsuleCollider.direction = 2;
		_E004 = base.gameObject.AddComponent<Rigidbody>();
		_E004.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
		_E005 = _E049<_E024>.Instance._E000<WeaponSounds>(_E914._E000(3041));
	}

	public void _E000(Player _E000, _E260 _E001, Item _E002)
	{
		this.m__E002 = _E001;
		_E003 = _E002;
		this.m__E001 = _E000;
	}

	public void _E001()
	{
		_E004.velocity = 76f * base.transform.forward;
	}

	private void _E002()
	{
		_E049<Effects>.Instance._E004(_E914._E000(53679), base.transform.position, Vector3.up);
		if (_E006 != null)
		{
			_E006(this.m__E001, this.m__E002, _E003, base.transform.position);
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		_E002();
		UnityEngine.Object.Destroy(base.gameObject);
		if (!collision.gameObject.name.Contains(_E914._E000(53656)))
		{
			_E049<BetterAudio>.Instance._E00C(base.transform.position, _E005.GrenadeDropSoundBank, _E6C3._E00A(base.transform.position), 1f, -1f);
		}
	}
}
