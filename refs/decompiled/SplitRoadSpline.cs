using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[ExecuteInEditMode]
public class SplitRoadSpline : MonoBehaviour
{
	[SerializeField]
	private int _roadQueue;

	private Renderer m__E000;

	private static Action<SplitRoadSpline> m__E001;

	private static Action<SplitRoadSpline> _E002;

	[CompilerGenerated]
	private Mesh _E003;

	[CompilerGenerated]
	private Material _E004;

	[CompilerGenerated]
	private Matrix4x4 _E005;

	[CompilerGenerated]
	private Vector3 _E006;

	[CompilerGenerated]
	private bool _E007;

	public Mesh RoadMesh
	{
		[CompilerGenerated]
		get
		{
			return _E003;
		}
		[CompilerGenerated]
		private set
		{
			_E003 = value;
		}
	}

	public Material RoadlMaterial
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

	public Matrix4x4 ModelMatrix
	{
		[CompilerGenerated]
		get
		{
			return _E005;
		}
		[CompilerGenerated]
		private set
		{
			_E005 = value;
		}
	}

	public Vector3 RoadPosition
	{
		[CompilerGenerated]
		get
		{
			return _E006;
		}
		[CompilerGenerated]
		private set
		{
			_E006 = value;
		}
	}

	public int RoadQueue
	{
		get
		{
			return _roadQueue;
		}
		set
		{
			_roadQueue = value;
		}
	}

	public bool IsCulled
	{
		[CompilerGenerated]
		get
		{
			return _E007;
		}
		[CompilerGenerated]
		set
		{
			_E007 = value;
		}
	}

	public static event Action<SplitRoadSpline> _E000
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			SplitRoadSpline.m__E001 = (Action<SplitRoadSpline>)Delegate.Combine(SplitRoadSpline.m__E001, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			SplitRoadSpline.m__E001 = (Action<SplitRoadSpline>)Delegate.Remove(SplitRoadSpline.m__E001, value);
		}
	}

	public static event Action<SplitRoadSpline> _E001
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			_E002 = (Action<SplitRoadSpline>)Delegate.Combine(_E002, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			_E002 = (Action<SplitRoadSpline>)Delegate.Remove(_E002, value);
		}
	}

	public void _E000(int _E000, Mesh _E001, Material _E002, Matrix4x4 _E003, Vector3 _E004)
	{
		_roadQueue = _E000;
		RoadMesh = _E001;
		RoadlMaterial = _E002;
		ModelMatrix = _E003;
		RoadPosition = _E004;
		IsCulled = false;
		this.m__E000 = GetComponent<Renderer>();
		if (SplitRoadSpline.m__E001 != null)
		{
			SplitRoadSpline.m__E001(this);
		}
	}

	public void Update()
	{
		if (this.m__E000 != null)
		{
			IsCulled = !this.m__E000.isVisible;
		}
	}

	private void OnDisable()
	{
		if (_E002 != null)
		{
			_E002(this);
		}
	}

	public void _E001()
	{
		if (SplitRoadSpline.m__E001 != null)
		{
			SplitRoadSpline.m__E001(this);
		}
	}
}
