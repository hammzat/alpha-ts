using System;
using UnityEngine;

namespace EFT.Ballistics;

public class BallisticCollider : BaseBallistic
{
	[SerializeField]
	[HideInInspector]
	private MaterialType _typeOfMaterial;

	public float PenetrationLevel;

	[Range(0f, 1f)]
	public float PenetrationChance;

	[Range(0f, 1f)]
	public float RicochetChance;

	[Range(0f, 1f)]
	public float FragmentationChance;

	[Range(0f, 1f)]
	public float TrajectoryDeviationChance;

	[Range(0f, 1f)]
	public float TrajectoryDeviation;

	public MaterialType TypeOfMaterial
	{
		get
		{
			return _typeOfMaterial;
		}
		set
		{
			_typeOfMaterial = value;
		}
	}

	public new event Action<_E4DC> _E000;

	public virtual void Awake()
	{
		base._E000(TypeOfMaterial);
	}

	public override BallisticCollider _E084(Vector3 _E000)
	{
		return this;
	}

	public virtual void _E085(_E4DC _E000)
	{
		if (this._E000 != null)
		{
			this._E000(_E000);
		}
	}
}
