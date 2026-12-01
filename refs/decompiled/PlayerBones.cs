using EFT;
using UnityEngine;

public class PlayerBones : MonoBehaviour
{
	public struct _E4E9
	{
		public ETransitionType type;

		public AnimationCurve c;

		public bool executed;
	}

	public enum ETransitionType
	{
		In,
		Out,
		None
	}

	public Player Player;

	public Transform Weapon_Root_Third;

	public Transform Weapon_Root_Anim;

	public Transform Weapon_Root;

	public Transform[] HeadBones;

	public Vector3 R_Neck;

	public Vector3 R_Head;

	public Transform[] Shoulders;

	public Transform[] Shoulders_Anim;

	public Transform[] Upperarms;

	public Transform Current_IK_Target;

	public Transform IK_Target_Spine;

	public Transform IK_Target_Right_Hand;

	public Transform LootRaycastOrigin;

	public Transform[] Holsters;

	public Transform[] BendGoals;

	public Transform KickingFoot;

	public Transform Ribcage;

	public BodyPartCollider[] BodyPartColliders;

	public float ThirdPersonAuthority;

	private AnimationCurve m__E000;

	private float m__E001;

	private float m__E002;

	private ETransitionType m__E003 = ETransitionType.None;

	public AnimationCurve HeadRotationCurve;

	private _E4E9 m__E004;

	public void _E000(float _E000)
	{
		if (!(_E000 <= 0f))
		{
			float t = HeadRotationCurve.Evaluate(_E000);
			HeadBones[0].transform.localRotation *= Quaternion.Lerp(Quaternion.identity, Quaternion.Euler(R_Neck), t);
			HeadBones[1].transform.localRotation *= Quaternion.Lerp(Quaternion.identity, Quaternion.Euler(R_Head), t);
		}
	}

	public void Awake()
	{
		this.m__E004.executed = true;
	}

	public void _E001(Transform _E000)
	{
		if (Holsters.Length >= 3)
		{
			Holsters[2].transform.localPosition = _E000.localPosition;
			Holsters[2].transform.localRotation = _E000.localRotation;
		}
	}

	public void _E002()
	{
		if (Weapon_Root.transform.childCount > 0)
		{
			Weapon_Root_Anim = Weapon_Root.GetChild(0);
		}
	}

	public void _E003(float _E000, EPointOfView _E001, float _E002)
	{
		ThirdPersonAuthority = _E002;
		if (_E001 == EPointOfView.FirstPerson)
		{
			if (Weapon_Root_Anim != null)
			{
				Weapon_Root_Anim.position = Vector3.Lerp(Weapon_Root_Anim.position, Weapon_Root_Third.position, ThirdPersonAuthority);
			}
		}
		else
		{
			if (Shoulders.Length == Shoulders_Anim.Length)
			{
				for (int i = 0; i < Shoulders.Length; i++)
				{
					Shoulders[i].rotation = Shoulders_Anim[i].rotation;
					Shoulders[i].position = Shoulders_Anim[i].position;
				}
			}
			if (Weapon_Root_Anim != null && Weapon_Root_Third != null)
			{
				Vector3 position = Vector3.Lerp(Weapon_Root_Anim.position, Weapon_Root_Third.position, ThirdPersonAuthority);
				position.y = Weapon_Root_Third.position.y;
				Weapon_Root_Anim.position = position;
			}
		}
		if (Weapon_Root_Anim != null)
		{
			Weapon_Root_Anim.rotation = Quaternion.Lerp(Weapon_Root_Anim.rotation, Weapon_Root_Third.rotation, ThirdPersonAuthority);
		}
	}

	public void _E004(ref _E4E9 _E000)
	{
		_E000.executed = true;
		ETransitionType type = _E000.type;
		AnimationCurve c = _E000.c;
		if (this.m__E000 == null || (this.m__E001 == this.m__E002 && type != this.m__E003))
		{
			this.m__E001 = 0f;
		}
		else if (type != this.m__E003)
		{
			this.m__E001 = 1f - this.m__E001 / this.m__E002;
			this.m__E001 = c[c.length - 1].time * this.m__E001;
		}
		this.m__E003 = type;
		this.m__E002 = c[c.length - 1].time;
		this.m__E000 = c;
	}

	public void _E005(AnimationCurve _E000, ETransitionType _E001)
	{
		if (!this.m__E004.executed)
		{
			Debug.Log(string.Format(_E914._E000(54361), _E000[0].value, _E000[1].value, _E001.ToString()));
		}
		this.m__E004.c = _E000;
		this.m__E004.type = _E001;
		this.m__E004.executed = false;
	}

	public void _E006(ETransitionType _E000, IKAuthority.ECopyType _E001, float _E002 = 4f)
	{
		Player.ThirdIkWeight.Target = ((_E000 == ETransitionType.In) ? 1 : 0);
		Transform iK_Target_Spine = IK_Target_Spine;
		if (!(Current_IK_Target == iK_Target_Spine))
		{
			Current_IK_Target = iK_Target_Spine;
			Player.HandPosers[0]._E006(Current_IK_Target);
		}
	}
}
