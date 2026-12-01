using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using RootMotion.FinalIK;
using UnityEngine;

public class MenuPlayerPoser : MonoBehaviour
{
	public Animator WeaponAnimator;

	public TrigonometricIK[] Limbs;

	public PlayerBones PBones;

	public Transform[] ElbowBends;

	public float _startTime;

	public TwistRelax[] Twists;

	public HandPoser LeftHandPoser;

	private float m__E000;

	private bool m__E001;

	private Transform m__E002;

	private Transform _E003;

	private bool _E004;

	private Transform[] _E005;

	[CompilerGenerated]
	private Animator _E006;

	[CompilerGenerated]
	private static Func<GripPose, bool> _E007;

	public Animator PlayerAnimatorController
	{
		[CompilerGenerated]
		get
		{
			return _E006;
		}
		[CompilerGenerated]
		set
		{
			_E006 = value;
		}
	}

	private void Start()
	{
		TrigonometricIK obj = Limbs[0];
		bool flag = false;
		Limbs[1].enabled = flag;
		obj.enabled = flag;
	}

	public void _E000(Animator _E000)
	{
		if (_E000 != null)
		{
			WeaponAnimator = _E000;
			WeaponAnimator.enabled = true;
			WeaponAnimator.SetBool(_E914._E000(52522), value: true);
			WeaponAnimator.SetBool(_E914._E000(25824), value: true);
			WeaponAnimator.Play(_E914._E000(48792));
			_E005 = new Transform[2];
			_E005[0] = PBones.Weapon_Root.Find(_E914._E000(12991));
			_E005[1] = PBones.Weapon_Root.Find(_E914._E000(12928));
		}
		this.m__E002 = PBones.Weapon_Root._E013(_E914._E000(48769));
		_E003 = PBones.Weapon_Root._E013(_E914._E000(13160));
		if (_E003 != null)
		{
			Limbs[1].solver.target = _E003;
		}
		else
		{
			Limbs[1].solver.target = PBones.IK_Target_Right_Hand;
		}
		GripPose gripPose = (from gripPose2 in PBones.Weapon_Root.GetComponentsInChildren<GripPose>()
			orderby gripPose2.GripType != GripPose.EGripType.Alternative, HandPoser._E003(gripPose2.transform, PBones.Weapon_Root) descending
			select gripPose2).FirstOrDefault();
		if (gripPose != null)
		{
			Limbs[0].solver.target = gripPose.transform;
			LeftHandPoser._E006(gripPose.transform);
			this.m__E000 = 1f;
			this.m__E001 = true;
		}
		else
		{
			if (this.m__E002 != null)
			{
				Limbs[0].solver.target = this.m__E002;
			}
			else
			{
				Limbs[0].solver.target = PBones.IK_Target_Spine;
			}
			this.m__E000 = 0f;
		}
		PBones._E002();
	}

	private void LateUpdate()
	{
		if (!(WeaponAnimator == null) && !(WeaponAnimator.runtimeAnimatorController == null))
		{
			WeaponAnimator.enabled = false;
			WeaponAnimator.Update(Time.deltaTime);
			PBones._E003(Time.deltaTime, EPointOfView.ThirdPerson, 1f);
			LeftHandPoser.weight = Mathf.Min(this.m__E000, 1f);
			float t = 0f;
			float t2 = 0f;
			if (PlayerAnimatorController != null)
			{
				t = PlayerAnimatorController.GetFloat(_E4FF.RIGHT_HAND_WEIGHT);
				t2 = PlayerAnimatorController.GetFloat(_E4FF.LEFT_HAND_WEIGHT);
			}
			if (_E003 != null && PBones.IK_Target_Right_Hand != null)
			{
				_E003.position = Vector3.Lerp(_E003.position, PBones.IK_Target_Right_Hand.position, t);
				_E003.rotation = Quaternion.Lerp(_E003.rotation, PBones.IK_Target_Right_Hand.rotation, t);
			}
			if (this.m__E002 != null && PBones.IK_Target_Spine != null)
			{
				this.m__E002.position = Vector3.Lerp(this.m__E002.position, PBones.IK_Target_Spine.position, t2);
				this.m__E002.rotation = Quaternion.Lerp(this.m__E002.rotation, PBones.IK_Target_Spine.rotation, t2);
			}
			Limbs[0].solver.bendNormal = Vector3.Cross(_E005[0].position - Limbs[0].solver.bone1.transform.position, this.m__E002.position - Limbs[0].solver.bone1.transform.position);
			Limbs[1].solver.bendNormal = Vector3.Cross(_E005[1].position - Limbs[1].solver.bone1.transform.position, _E003.position - Limbs[1].solver.bone1.transform.position);
			TrigonometricIK[] limbs = Limbs;
			foreach (TrigonometricIK trigonometricIK in limbs)
			{
				trigonometricIK.solver.Update();
			}
			if (this.m__E001)
			{
				LeftHandPoser._E009();
			}
		}
	}

	[CompilerGenerated]
	private static bool _E001(GripPose _E000)
	{
		return _E000.GripType != GripPose.EGripType.Alternative;
	}

	[CompilerGenerated]
	private int _E002(GripPose _E000)
	{
		return HandPoser._E003(_E000.transform, PBones.Weapon_Root);
	}
}
