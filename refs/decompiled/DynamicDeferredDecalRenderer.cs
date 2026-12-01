using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class DynamicDeferredDecalRenderer : MonoBehaviour
{
	private Action m__E000;

	[CompilerGenerated]
	private Material m__E001;

	[CompilerGenerated]
	private Transform _E002;

	[CompilerGenerated]
	private GameObject _E003;

	[CompilerGenerated]
	private int _E004;

	public Material DecalMaterial
	{
		[CompilerGenerated]
		get
		{
			return this.m__E001;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E001 = value;
		}
	}

	public Matrix4x4 ModelMatrix => base.transform.localToWorldMatrix;

	public Vector3 Position => base.transform.position;

	public Transform TransformHelper
	{
		[CompilerGenerated]
		get
		{
			return _E002;
		}
		[CompilerGenerated]
		set
		{
			_E002 = value;
		}
	}

	public GameObject GameObjectHelper
	{
		[CompilerGenerated]
		get
		{
			return _E003;
		}
		[CompilerGenerated]
		set
		{
			_E003 = value;
		}
	}

	public int CullingGroupSphereIndex
	{
		[CompilerGenerated]
		get
		{
			return _E004;
		}
		[CompilerGenerated]
		private set
		{
			_E004 = value;
		}
	}

	public void _E000(Material _E000, Mesh _E001, Vector3 _E002, Vector4 _E003, bool _E004, int _E005, Action _E006)
	{
		DecalMaterial = ((!_E004) ? _E000 : new Material(_E000));
		CullingGroupSphereIndex = _E005;
		this.m__E000 = _E006;
		DecalMaterial.SetVector(_E914._E000(93238), _E003);
	}

	public void Update()
	{
		if (this.m__E000 != null && TransformHelper.hasChanged)
		{
			base.transform.position = TransformHelper.position;
			base.transform.rotation = TransformHelper.rotation;
			this.m__E000();
			TransformHelper.hasChanged = false;
		}
	}

	public void _E001()
	{
	}
}
