using RootMotion.FinalIK;
using UnityEngine;

namespace EFT.AssetsManager;

public class PlayerPoolObject : AssetPoolObject
{
	public GrounderFBBIK GrounderFbbik;

	public FullBodyBipedIK FullBodyBipedIk;

	public HitReaction HitReaction;

	public TrigonometricIK[] LimbIks;

	public Animator[] Animators;

	public CharacterController CharacterController;

	public Transform WeaponRoot;

	public PlayerBones PlayerBones;

	public PlayerOverlapManager PlayerOverlapManager;

	protected static int HACK_animator_number;

	public override void _E1F1<_E011>(_E129<_E011> _E000)
	{
		base._E1F1(_E000);
		this._E000();
	}

	private void _E000()
	{
		WeaponRoot = base.transform._E013(_E914._E000(13360));
		CharacterController = GetComponent<CharacterController>();
		Animators = GetComponentsInChildren<Animator>();
		PlayerOverlapManager = GetComponentInChildren<PlayerOverlapManager>();
		SetupAnimator();
		Animators[0].enabled = false;
		Animators[1].enabled = false;
		PlayerBones = GetComponentInChildren<PlayerBones>();
		GrounderFbbik = GetComponentInChildren<GrounderFBBIK>();
		FullBodyBipedIk = GetComponentInChildren<FullBodyBipedIK>();
		HitReaction = GetComponentInChildren<HitReaction>();
		LimbIks = GetComponentsInChildren<TrigonometricIK>();
	}

	protected virtual void SetupAnimator()
	{
		ResourceKey resourceKey = _E12F.PLAYER_DEFAULT_ANIMATOR_CONTROLLER_OVERRIDED;
		if (HACK_animator_number % 2 > 0)
		{
			resourceKey = _E12F.PLAYER_LONG_WEAPON_ANIMATOR_CONTROLLER_OVERRIDED;
		}
		HACK_animator_number++;
		Animators[0].runtimeAnimatorController = _E049<_E024>.Instance._E002<RuntimeAnimatorController>(resourceKey);
	}
}
