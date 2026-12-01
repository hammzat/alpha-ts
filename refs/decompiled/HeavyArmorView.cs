using System.Collections.Generic;
using EFT;
using UnityEngine;

public class HeavyArmorView : Dress
{
	[SerializeField]
	private SkinnedMeshInfo _bearVersion;

	[SerializeField]
	private SkinnedMeshInfo _usecVersion;

	protected override void OnSkin(Transform playerTransform, Transform meshTransform)
	{
		bool flag = PlayerBody.BodySkins[EBodyModelPart.Body].name.ToLower().Contains(_E914._E000(52560));
		_bearVersion._E001(PlayerBody.SkeletonRootJoint);
		_usecVersion._E001(PlayerBody.SkeletonRootJoint);
		_bearVersion.gameObject.SetActive(flag);
		_usecVersion.gameObject.SetActive(!flag);
	}

	public override void _E1AE()
	{
		_bearVersion._E002();
		_usecVersion._E002();
	}

	public override IEnumerable<Renderer> _E1AF()
	{
		return new SkinnedMeshRenderer[2] { _bearVersion.SkinnedMeshRenderer, _usecVersion.SkinnedMeshRenderer };
	}
}
