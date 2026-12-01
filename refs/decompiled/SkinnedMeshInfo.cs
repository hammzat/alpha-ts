using System;
using System.Collections.Generic;
using UnityEngine;

public class SkinnedMeshInfo : MonoBehaviour
{
	[SerializeField]
	[HideInInspector]
	private SkinnedMeshRenderer _skinnedMeshRenderer;

	[HideInInspector]
	[SerializeField]
	private string[] _bonePaths;

	[SerializeField]
	[HideInInspector]
	private string _rootBonePath;

	public SkinnedMeshRenderer SkinnedMeshRenderer => _skinnedMeshRenderer;

	public void _E000(SkinnedMeshRenderer _E000, string[] _E001, string _E002)
	{
		_skinnedMeshRenderer = _E000;
		_bonePaths = _E001;
		_rootBonePath = _E002;
	}

	public void _E001(Skeleton _E000)
	{
		int num = _bonePaths.Length;
		Transform[] array = new Transform[num];
		Dictionary<string, Transform> bones = _E000.Bones;
		SkinnedMeshRenderer skinnedMeshRenderer = _skinnedMeshRenderer;
		for (int i = 0; i < num; i++)
		{
			if (!bones.ContainsKey(_bonePaths[i]))
			{
				throw new Exception(_E914._E000(60131) + _bonePaths[i] + _E914._E000(60112) + _E000);
			}
			array[i] = bones[_bonePaths[i]];
		}
		skinnedMeshRenderer.rootBone = bones[_rootBonePath];
		skinnedMeshRenderer.bones = array;
		if (!skinnedMeshRenderer.updateWhenOffscreen)
		{
			skinnedMeshRenderer.updateWhenOffscreen = true;
			skinnedMeshRenderer.updateWhenOffscreen = false;
		}
	}

	public void _E002()
	{
		SkinnedMeshRenderer skinnedMeshRenderer = _skinnedMeshRenderer;
		skinnedMeshRenderer.bones = new Transform[_bonePaths.Length];
		skinnedMeshRenderer.rootBone = null;
		if (!skinnedMeshRenderer.updateWhenOffscreen)
		{
			skinnedMeshRenderer.updateWhenOffscreen = true;
			skinnedMeshRenderer.updateWhenOffscreen = false;
		}
	}
}
