using Systems.Effects;
using UnityEngine;

public class FirearmsEffects : MonoBehaviour
{
	protected MuzzleManager _muzzleManager;

	public void _E000()
	{
		if (base.enabled && EFTHardSettings.Instance.SHOT_EFFECTS_ENABLED)
		{
			_muzzleManager._E002();
		}
	}

	public void _E001()
	{
		if (base.enabled && EFTHardSettings.Instance.SHOT_EFFECTS_ENABLED)
		{
			_muzzleManager._E001();
		}
	}

	public void _E002(Transform _E000)
	{
		_muzzleManager = base.gameObject.GetComponentInChildren<MuzzleManager>();
		if (_muzzleManager != null)
		{
			_muzzleManager.Hierarchy = _E000;
			_muzzleManager.JetMaterial = new Material(_muzzleManager.JetMaterial);
			Effects instance = _E049<Effects>.Instance;
			Transform transform = instance.transform.Find(_E914._E000(44281));
			_muzzleManager.FumeParticleSystem = transform.GetComponent<ParticleSystem>();
			Transform transform2 = instance.transform.Find(_E914._E000(44269));
			_muzzleManager.SparkParticleSystem = transform2.GetComponent<SimpleSparksRenderer>();
			Transform transform3 = instance.transform.Find(_E914._E000(44224));
			_muzzleManager.HeatParticleSystem = transform3.GetComponent<ParticleSystem>();
		}
		_E003();
	}

	public void _E003()
	{
		if (base.enabled && !(_muzzleManager == null))
		{
			_muzzleManager._E005();
			_muzzleManager._E003();
		}
	}
}
