using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Systems.Effects;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.Animations;

public class ProceduralWeaponAnimation : MonoBehaviour
{
	public const string MOD_CAMERA_BONE = "mod_aim_camera";

	public const string CAMERA_BONE = "aim_camera";

	private const int m__E000 = 55;

	public _E494 HealthController;

	public PlayerSpring HandsContainer;

	public GameObject CameraContainer;

	[_E5AD(typeof(EProceduralAnimationMask))]
	public EProceduralAnimationMask Mask;

	public BreathEffector Breath;

	public WalkEffector Walk;

	public MotionEffector MotionReact;

	public ForceEffector ForceReact;

	public ShotEffector Shootingg;

	public TurnAwayEffector TurnAway;

	public CustomEffector CustomEffector;

	public List<Transform> ScopeAimTransforms = new List<Transform>();

	protected int AimIndex;

	public float CameraSmoothTime = 7f;

	private Vector3 m__E001;

	private Quaternion m__E002 = Quaternion.identity;

	private Quaternion m__E003;

	private Item m__E004;

	private bool m__E005;

	private bool m__E006;

	private Vector3 m__E007;

	private Vector3 m__E008;

	public Vector3 RotationCameraOffset;

	public float PositionWeight = 1f;

	public float RotationWeight = 1f;

	public EPointOfView _pointOfView = EPointOfView.ThirdPerson;

	private float m__E009;

	private float m__E00A;

	private float m__E00B = 0.5f;

	private OpticSight[] m__E00C = new OpticSight[0];

	private Vector3 m__E00D = Vector3.zero;

	public float AimFovDeltaZ;

	private Quaternion m__E00E = Quaternion.Euler(-180f, 0f, 0f);

	private Quaternion m__E00F;

	private int m__E010 = 2;

	private float m__E011 = 1f;

	[CompilerGenerated]
	private static Func<Slot, bool> m__E012;

	[CompilerGenerated]
	private static Func<Slot, bool> m__E013;

	[CompilerGenerated]
	private static Func<Slot, bool> m__E014;

	public bool Sprint
	{
		get
		{
			return this.m__E006;
		}
		set
		{
			this.m__E006 = value;
			if (PointOfView == EPointOfView.FirstPerson)
			{
				float statedFieldOfView = GameSettings.Instance.Shared.StatedFieldOfView;
				_E6C3._E003((!this.m__E006) ? statedFieldOfView : (statedFieldOfView - 10f), (!this.m__E006) ? 6 : 15);
			}
		}
	}

	public bool IsAiming
	{
		get
		{
			return this.m__E005;
		}
		set
		{
			this.m__E005 = value;
			_E00B();
		}
	}

	public int Pose
	{
		get
		{
			return this.m__E010;
		}
		set
		{
			this.m__E010 = value;
			_E00B();
		}
	}

	public float IntensityByPoseLevel => Mathf.Lerp(EFTHardSettings.Instance.PROCEDURAL_INTENSITY_AT_ZERO_LEVEL_POSE, 1f, (float)Pose / 2f);

	public float IntensityByAiming => (!IsAiming) ? 1f : EFTHardSettings.Instance.AIM_PROCEDURAL_INTENSITY;

	public EPointOfView PointOfView
	{
		get
		{
			return _pointOfView;
		}
		set
		{
			_pointOfView = value;
			TurnAway.PointOfView = value;
			_E001();
		}
	}

	public IEnumerator _E000(float _E000)
	{
		float num = _E000 * 0.75f;
		float num2 = _E000 * 1.2f;
		float num3 = 0.1f;
		while (num > 0f)
		{
			ForceReact._E000(UnityEngine.Random.onUnitSphere, num2 + UnityEngine.Random.Range(0f, 0.15f));
			yield return new WaitForSeconds(num3);
			num -= num3;
			num2 *= 0.75f;
			num3 *= 1.1f;
		}
	}

	private void _E001()
	{
		if (HandsContainer.Hands == null || this.m__E00C == null)
		{
			return;
		}
		for (int i = 0; i < this.m__E00C.Length; i++)
		{
			if (!this.m__E00C[i].enabled)
			{
				this.m__E00C[i]._E000();
			}
			bool flag = IsAiming && _pointOfView == EPointOfView.FirstPerson;
			this.m__E00C[i].enabled = flag;
		}
	}

	internal void _E002(Weapon _E000, WeaponPrefab _E001, _E51A _E002)
	{
		this.m__E004 = _E000;
		this.m__E00B = _E000.Template.AimPlane;
		Shootingg._E001(_E000, _E002);
		HandsContainer.Recoil.ReturnSpeed = _E000.Template.Convergence;
		if (_E001 != null)
		{
			HandsContainer.RotationCenter = _E001.RotationCenter;
			HandsContainer.RecoilPivot = _E001.RecoilCenter;
		}
		_E003();
		TurnAway.Weapon = ((!(_E000 is _E30D)) ? 1 : 0);
	}

	public void _E003()
	{
		if (this.m__E004 is Weapon { GetErgonomicsTotal: var getErgonomicsTotal } weapon)
		{
			this.m__E009 = 1f / (1f + 3f * weapon.GetTotalWeight / getErgonomicsTotal);
			this.m__E00A = this.m__E009 - 1f;
			HandsContainer.HandsRotation.ReturnSpeed = 0.066f * this.m__E009;
		}
	}

	public void _E004(Transform _E000)
	{
		if (PointOfView == EPointOfView.FirstPerson && !Sprint && _E6C3.Camera != null)
		{
			float statedFieldOfView = GameSettings.Instance.Shared.StatedFieldOfView;
			_E6C3._E003(statedFieldOfView, 2f);
		}
		this.m__E00F = Quaternion.Euler(RotationCameraOffset);
		HandsContainer.CameraTransform = _E5BB._E011(CameraContainer.transform, _E914._E000(43219));
		HandsContainer.Hands = _E5BB._E011(_E000, _E914._E000(43223));
		HandsContainer.Weapon = _E000;
		MotionReact._E293(HandsContainer);
		ForceReact._E293(HandsContainer);
		Breath._E293(HandsContainer);
		Walk._E293(HandsContainer);
		Shootingg._E293(HandsContainer);
		TurnAway._E293(HandsContainer);
		CustomEffector._E293(HandsContainer);
		_E005();
		HandsContainer.CameraTransform.localPosition = HandsContainer.CameraOffset + this.m__E00D;
		Reset();
	}

	public void _E005()
	{
		Weapon weapon = this.m__E004 as Weapon;
		AimIndex = 0;
		ScopeAimTransforms.Clear();
		ContainerCollectionView component = HandsContainer.Weapon.GetComponent<ContainerCollectionView>();
		if (component == null)
		{
			return;
		}
		if (weapon == null)
		{
			Debug.LogError(_E914._E000(43206));
		}
		Slot[] source = (from _E000 in component.ContainerBones.Keys.OfType<Slot>()
			where _E000.ContainedItem is _E313
			select _E000).ToArray();
		foreach (Slot item in source.Where((Slot _E000) => !(_E000.ContainedItem is _E29D)))
		{
			Transform transform = component._E004(item);
			_E5BB._E017(transform, _E914._E000(43191), ScopeAimTransforms, _E003: true);
		}
		if (ScopeAimTransforms.Count == 0)
		{
			foreach (Slot item2 in source.Where((Slot _E000) => _E000.ContainedItem is _E29D))
			{
				Transform transform2 = component._E004(item2);
				Transform transform3 = transform2._E013(_E914._E000(43191));
				if (transform3 != null)
				{
					ScopeAimTransforms.Add(transform3);
					break;
				}
			}
		}
		if (ScopeAimTransforms.Count == 0)
		{
			Transform transform4 = _E5BB._E011(HandsContainer.Hands, _E914._E000(43191));
			if ((bool)transform4)
			{
				ScopeAimTransforms.Add(transform4);
			}
		}
		if (ScopeAimTransforms.Count == 0)
		{
			Transform transform5 = _E5BB._E011(HandsContainer.Hands, _E914._E000(43168));
			if ((bool)transform5)
			{
				ScopeAimTransforms.Add(transform5);
			}
		}
		ScopeAimTransforms = ScopeAimTransforms.Distinct().Where(_E006).ToList();
		if (ScopeAimTransforms.Count > 0)
		{
			_E00A();
			_E00F();
		}
		this.m__E00C = HandsContainer.Hands.GetComponentsInChildren<OpticSight>(includeInactive: true);
		if (PointOfView != EPointOfView.FirstPerson)
		{
			return;
		}
		OpticSight[] array = this.m__E00C;
		foreach (OpticSight opticSight in array)
		{
			if (!opticSight.enabled)
			{
				opticSight._E000();
			}
		}
	}

	private bool _E006(Transform _E000)
	{
		float num = Mathf.Abs(180f - _E5BB._E00C(HandsContainer.Hands.GetChild(0), _E000).eulerAngles.y);
		return num < 55f;
	}

	public void _E007(float _E000)
	{
		if ((bool)HandsContainer.Hands && base.enabled)
		{
			Vector3 vector = HandsContainer.HandsPosition._E000();
			HandsContainer.Hands.localPosition += vector;
			Vector3 vector2 = HandsContainer.HandsRotation._E000();
			Vector3 vector3 = HandsContainer.Hands.TransformPoint(HandsContainer.RecoilPivot);
			if (PointOfView == EPointOfView.FirstPerson)
			{
				Vector3 vector4 = ((!(HandsContainer.RotationCenter.magnitude > 0f)) ? HandsContainer.RecoilPivot : HandsContainer.RotationCenter);
				Vector3 vector5 = HandsContainer.Hands.TransformPoint((!IsAiming) ? vector4 : (vector4 + new Vector3(0f, 2f * Mathf.Abs(vector4.y) * this.m__E00A, 0f)));
				HandsContainer.Hands._E005(vector5, vector2);
				HandsContainer.Hands._E005(vector3, HandsContainer.Recoil._E001());
			}
			else
			{
				HandsContainer.Hands._E005(vector3, vector2 + HandsContainer.Recoil._E001());
			}
			this.m__E002 = Quaternion.Lerp(this.m__E002, (!IsAiming) ? Quaternion.identity : this.m__E003, CameraSmoothTime * this.m__E009 * _E000);
			HandsContainer.Hands.rotation *= this.m__E002;
			if (PointOfView == EPointOfView.FirstPerson)
			{
				_E009();
				_E008(_E000);
			}
			if (TurnAway.Rotation.sqrMagnitude > 1E-05f)
			{
				HandsContainer.Hands._E005(HandsContainer.Hands.TransformPoint(new Vector3(0f, -0.2f, 0f)), TurnAway.Rotation);
			}
			HandsContainer.Hands.localPosition += TurnAway.Position;
		}
	}

	private void _E008(float _E000)
	{
		float x = HandsContainer.CameraTransform.localPosition.x;
		float y = HandsContainer.CameraTransform.localPosition.y;
		float z = HandsContainer.CameraTransform.localPosition.z;
		x = Mathf.Lerp(x, this.m__E007.x, CameraSmoothTime * _E000 * this.m__E009);
		y = Mathf.Lerp(y, this.m__E007.y, CameraSmoothTime * _E000 * this.m__E009);
		float num = ((!IsAiming) ? this.m__E009 : (1f + HandsContainer.HandsPosition._E001().y * 100f + TurnAway.Position.y * 10f));
		z = Mathf.Lerp(z, this.m__E007.z, CameraSmoothTime * _E000 * num);
		HandsContainer.CameraTransform.localPosition = new Vector3(x, y, z) + HandsContainer.CameraPosition._E001();
		Quaternion b = HandsContainer.CameraAnimatedFP.localRotation * HandsContainer.CameraAnimatedTP.localRotation;
		HandsContainer.CameraTransform.localRotation = Quaternion.Lerp(this.m__E00E, b, GameSettings.Instance.Shared.StatedHeadbobbing) * Quaternion.Euler(HandsContainer.CameraRotation._E000()) * this.m__E00F;
	}

	private void _E009()
	{
		if ((bool)HandsContainer.Hands)
		{
			if (IsAiming && ScopeAimTransforms.Count > 0)
			{
				Vector3 vector = _E5BB._E00B(HandsContainer.Weapon.parent, ScopeAimTransforms[AimIndex]);
				vector.z = Mathf.Min(vector.z, this.m__E00B);
				this.m__E007 = vector;
				this.m__E007.z -= AimFovDeltaZ + TurnAway.Position.y;
			}
			else
			{
				this.m__E007 = HandsContainer.CameraOffset + this.m__E00D;
			}
		}
	}

	private void _E00A()
	{
		if (ScopeAimTransforms.Count < 1)
		{
			AimFovDeltaZ = 0f;
			return;
		}
		Transform transform = ScopeAimTransforms[AimIndex];
		if ((bool)transform)
		{
			Transform transform2 = transform.transform.parent._E013(_E914._E000(43181));
			if (transform2 != null)
			{
				float num = Mathf.Abs(transform2.localPosition.z - transform.localPosition.z);
				float num2 = num * this.m__E011;
				AimFovDeltaZ = ((!(num < 10f)) ? 0f : Mathf.Clamp(num - num2, 0f, 0.03f));
				transform2.localScale = new Vector3(1f, Mathf.Clamp(1f / this.m__E011, 1f, 1.33f), 1f);
			}
			else
			{
				AimFovDeltaZ = 0f;
			}
		}
		else
		{
			AimFovDeltaZ = 0f;
		}
	}

	private void _E00B()
	{
		CustomEffector.Aim = IsAiming;
		if (PointOfView == EPointOfView.FirstPerson)
		{
			_E6C3._E007(!IsAiming);
			if (!Sprint)
			{
				float statedFieldOfView = GameSettings.Instance.Shared.StatedFieldOfView;
				_E6C3._E003((!IsAiming) ? statedFieldOfView : (statedFieldOfView - 15f), 1f);
			}
		}
		_E001();
		Shootingg.Intensity = IntensityByPoseLevel * IntensityByAiming;
		Breath.Intensity = IntensityByPoseLevel * IntensityByAiming;
		HandsContainer.HandsRotation.InputIntensity = (HandsContainer.HandsPosition.InputIntensity = IntensityByAiming * IntensityByAiming);
		Walk.Pose = (EPlayerPose)this.m__E010;
		Walk._E000();
	}

	public void _E00C(float _E000)
	{
		if (!(HandsContainer.Hands == null) && base.enabled)
		{
			if ((Mask & EProceduralAnimationMask.MotionReaction) != 0)
			{
				MotionReact._E000(_E000);
				MotionReact._E294(_E000);
			}
			if ((Mask & EProceduralAnimationMask.ForceReaction) != 0)
			{
				ForceReact._E294(_E000);
			}
			if ((Mask & EProceduralAnimationMask.Breathing) != 0)
			{
				Breath._E294(_E000);
			}
			if ((Mask & EProceduralAnimationMask.Walking) != 0)
			{
				Walk._E294(_E000);
			}
			if ((Mask & EProceduralAnimationMask.DrawDown) == 0)
			{
				TurnAway.Overlap = 0f;
			}
			TurnAway._E294(_E000);
			CustomEffector._E294((PointOfView != EPointOfView.ThirdPerson) ? 0.5f : 1f);
			HandsContainer._E000(_E000);
			if (PointOfView == EPointOfView.FirstPerson)
			{
				HandsContainer._E001(_E000);
			}
		}
	}

	public void _E00D(float _E000)
	{
		float returnSpeed = 2f + -1.5f * _E000;
		float damping = 0.04f + 0.06f * _E000;
		HandsContainer.Recoil.ReturnSpeed = returnSpeed;
		HandsContainer.Recoil.Damping = damping;
	}

	public void _E00E()
	{
		if ((Mask & EProceduralAnimationMask.Shooting) != 0)
		{
			Shootingg._E294(0f);
		}
	}

	public void Reset()
	{
		HandsContainer.HandsRotation.Reset();
		HandsContainer.HandsPosition.Reset();
		TurnAway.Overlap = 0f;
	}

	private void _E00F()
	{
		Transform transform = ScopeAimTransforms[AimIndex];
		if ((bool)transform)
		{
			float num = 180f - _E5BB._E00C(HandsContainer.Hands.GetChild(0), transform).eulerAngles.y;
			if (Mathf.Abs(num) < 1f)
			{
				num = 0f;
			}
			this.m__E003 = Quaternion.Euler(0f, num, 0f);
		}
		else
		{
			this.m__E003 = Quaternion.identity;
		}
	}

	public void _E010(float _E000, float _E001)
	{
		this.m__E00D = new Vector3(0f, 0f, _E001 * 0.03f);
		this.m__E011 = _E000;
		_E00A();
	}

	internal void _E011()
	{
		AimIndex++;
		if (AimIndex >= ScopeAimTransforms.Count)
		{
			AimIndex = 0;
		}
		_E00F();
		_E00A();
	}

	[CompilerGenerated]
	private static bool _E012(Slot _E000)
	{
		return _E000.ContainedItem is _E313;
	}

	[CompilerGenerated]
	private static bool _E013(Slot _E000)
	{
		return !(_E000.ContainedItem is _E29D);
	}

	[CompilerGenerated]
	private static bool _E014(Slot _E000)
	{
		return _E000.ContainedItem is _E29D;
	}
}
