using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

public class ThreePieceSuit : Dress
{
	public enum EWidth
	{
		Thin,
		Normal,
		Thick
	}

	[SerializeField]
	private SkinnedMeshInfo _thin;

	[SerializeField]
	private SkinnedMeshInfo _normal;

	[SerializeField]
	private SkinnedMeshInfo _thick;

	private new Dictionary<EWidth, SkinnedMeshInfo> m__E000;

	[CompilerGenerated]
	private new static Func<SkinnedMeshInfo, Renderer> m__E001;

	private void Awake()
	{
		this.m__E000 = new Dictionary<EWidth, SkinnedMeshInfo>
		{
			{
				EWidth.Thin,
				_thin
			},
			{
				EWidth.Normal,
				_normal
			},
			{
				EWidth.Thick,
				_thick
			}
		};
	}

	public void _E000(EWidth _E000)
	{
		foreach (KeyValuePair<EWidth, SkinnedMeshInfo> item in this.m__E000)
		{
			item.Value.gameObject.SetActive(item.Key == _E000);
		}
	}

	protected override void OnSkin(Transform playerTransform, Transform meshTransform)
	{
		foreach (SkinnedMeshInfo value in this.m__E000.Values)
		{
			value._E001(PlayerBody.SkeletonRootJoint);
		}
	}

	public override void _E1AE()
	{
		foreach (SkinnedMeshInfo value in this.m__E000.Values)
		{
			value._E002();
		}
	}

	public override IEnumerable<Renderer> _E1AF()
	{
		return this.m__E000.Values.Select((SkinnedMeshInfo _E000) => _E000.GetComponent<Renderer>());
	}

	[CompilerGenerated]
	private static Renderer _E001(SkinnedMeshInfo _E000)
	{
		return _E000.GetComponent<Renderer>();
	}
}
