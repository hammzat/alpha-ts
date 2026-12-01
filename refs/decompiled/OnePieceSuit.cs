using System.Collections.Generic;
using UnityEngine;

public class OnePieceSuit : Dress
{
	[SerializeField]
	private SkinnedMeshInfo _mainPart;

	protected override void OnSkin(Transform playerTransform, Transform meshTransform)
	{
		_mainPart._E001(PlayerBody.SkeletonRootJoint);
	}

	public override void _E1AE()
	{
		_mainPart._E002();
	}

	public override IEnumerable<Renderer> _E1AF()
	{
		yield return _mainPart.GetComponent<Renderer>();
	}
}
