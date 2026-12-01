using System.Collections.Generic;
using EFT.Ballistics;
using UnityEngine;

namespace Systems.Effects;

public class EffectsCommutator : MonoBehaviour
{
	private Effects.Effect[] m__E000;

	public void _E000(IEnumerable<_E457> _E000, Vector3 _E001, Vector3 _E002)
	{
		if (EFTHardSettings.Instance.PLAYER_HIT_DECALS_ENEBLED)
		{
			_E049<Effects>.Instance._E000(_E000, _E001, _E002);
		}
	}

	public void _E001(_E4DD _E000)
	{
		if (!EFTHardSettings.Instance.HIT_EFFECTS_ENABLED)
		{
			return;
		}
		float num = ((_E000.FragmentIndex <= 0) ? 1f : (0.5f / (float)_E000.FragmentIndex));
		if (_E000.HittedBallisticCollider == null)
		{
			return;
		}
		BodyPartCollider bodyPartCollider = _E000.HittedBallisticCollider as BodyPartCollider;
		if (bodyPartCollider != null)
		{
			_E002(_E000);
		}
		Vector3 vector = _E000.HitPoint + _E000.HitNormal * EFTHardSettings.Instance.DECAL_SHIFT;
		_E049<Effects>.Instance._E002(_E000.HittedBallisticCollider, vector, _E000.HitNormal, num);
		if (_E000.BulletState == _E4DD.EBulletState.RicochetHit)
		{
			_E049<BetterAudio>.Instance._E00C(vector, _E049<Effects>.Instance.AdditionalSoundEffects[0], _E6C3._E00A(vector), 1f, -1f);
		}
		_E4DD[] fragments = _E000.Fragments;
		foreach (_E4DD obj in fragments)
		{
			float num2 = obj.Speed * Time.deltaTime;
			Vector3 origin = _E000.HitPoint + obj.Direction * num2;
			RaycastHit[] array = Physics.RaycastAll(origin, -obj.Direction, num2, _E1C2.HitMask);
			if (obj.HittedBallisticCollider is BodyPartCollider)
			{
				_E002(obj);
			}
			RaycastHit[] array2 = array;
			for (int j = 0; j < array2.Length; j++)
			{
				RaycastHit raycastHit = array2[j];
				if (raycastHit.collider.gameObject == _E000.HittedBallisticCollider.gameObject)
				{
					Vector3 vector2 = raycastHit.point + raycastHit.normal * EFTHardSettings.Instance.DECAL_SHIFT;
					_E049<Effects>.Instance._E002(_E000.HittedBallisticCollider, vector2, raycastHit.normal, 0f);
					return;
				}
			}
		}
	}

	private static void _E002(_E4DD _E000)
	{
		if (Physics.Raycast(_E000.HitPoint, _E000.Direction, out var hitInfo, EFTHardSettings.Instance.DRAW_BLOOD_ON_WALLS_MAX_DISTANCE, EFTHardSettings.Instance.ENVIRONMENT_HIT_MASK))
		{
			BallisticCollider component = hitInfo.collider.gameObject.GetComponent<BallisticCollider>();
			if (component != null && !(component is BodyPartCollider))
			{
				_E049<Effects>.Instance._E001(hitInfo.point, hitInfo.normal);
			}
		}
	}

	public void _E003(_E4DC _E000)
	{
		if (!(_E000.HittedBallisticCollider == null))
		{
			Vector3 vector = _E000.HitPoint + _E000.HitNormal * EFTHardSettings.Instance.DECAL_SHIFT;
			_E049<Effects>.Instance._E002(_E000.HittedBallisticCollider, vector, _E000.HitNormal, 1f, _E004: true);
		}
	}
}
