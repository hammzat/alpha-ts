using System.Runtime.CompilerServices;
using EFT.Animations;
using UnityEngine;

namespace EFT;

public class ObjectInHands : MonoBehaviour
{
	protected EPointOfView _pointOfView;

	protected ContainerCollectionView ContainerCollectionView;

	[CompilerGenerated]
	private ProceduralWeaponAnimation _E000;

	protected ProceduralWeaponAnimation _proceduralWeaponAnimation
	{
		[CompilerGenerated]
		get
		{
			return _E000;
		}
		[CompilerGenerated]
		private set
		{
			_E000 = value;
		}
	}

	protected void Awake()
	{
		_E5BB._E01A(base.gameObject, LayerMask.NameToLayer(_E914._E000(3604)));
	}

	public virtual void _E1F2(ProceduralWeaponAnimation _E000, ContainerCollectionView _E001, bool _E002, Transform _E003 = null)
	{
		_proceduralWeaponAnimation = _E000;
		ContainerCollectionView = _E001;
	}

	public virtual void _E1F3(EPointOfView _E000)
	{
		_pointOfView = _E000;
	}
}
