using System.Runtime.CompilerServices;
using UnityEngine;

[RequireComponent(typeof(Terrain))]
public class TerrainNeighborsForStreamer : MonoBehaviour
{
	public int X;

	public int Y;

	public int ArrayWidth;

	public int ArrayHeight;

	private Terrain m__E000;

	private static TerrainNeighborsForStreamer[,] m__E001;

	[CompilerGenerated]
	private Terrain m__E002;

	[CompilerGenerated]
	private Terrain _E003;

	[CompilerGenerated]
	private Terrain _E004;

	[CompilerGenerated]
	private Terrain _E005;

	public Terrain Left
	{
		[CompilerGenerated]
		private get
		{
			return this.m__E002;
		}
		[CompilerGenerated]
		set
		{
			this.m__E002 = value;
		}
	}

	public Terrain Right
	{
		[CompilerGenerated]
		private get
		{
			return _E003;
		}
		[CompilerGenerated]
		set
		{
			_E003 = value;
		}
	}

	public Terrain Top
	{
		[CompilerGenerated]
		private get
		{
			return _E004;
		}
		[CompilerGenerated]
		set
		{
			_E004 = value;
		}
	}

	public Terrain Bottom
	{
		[CompilerGenerated]
		private get
		{
			return _E005;
		}
		[CompilerGenerated]
		set
		{
			_E005 = value;
		}
	}

	private void Awake()
	{
		if (TerrainNeighborsForStreamer.m__E001 == null)
		{
			TerrainNeighborsForStreamer.m__E001 = new TerrainNeighborsForStreamer[ArrayWidth, ArrayHeight];
		}
		this.m__E000 = GetComponent<Terrain>();
		_E000(_E000: false);
	}

	private void OnDestroy()
	{
		_E000(_E000: true);
	}

	private void _E000(bool _E000)
	{
		TerrainNeighborsForStreamer.m__E001[X, Y] = ((!_E000) ? this : null);
		TerrainNeighborsForStreamer terrainNeighborsForStreamer = _E001(X - 1, Y);
		TerrainNeighborsForStreamer terrainNeighborsForStreamer2 = _E001(X + 1, Y);
		TerrainNeighborsForStreamer terrainNeighborsForStreamer3 = _E001(X, Y + 1);
		TerrainNeighborsForStreamer terrainNeighborsForStreamer4 = _E001(X, Y - 1);
		Terrain terrain = ((!_E000) ? this.m__E000 : null);
		if (terrainNeighborsForStreamer != null)
		{
			terrainNeighborsForStreamer.Right = terrain;
			terrainNeighborsForStreamer._E002();
			Left = terrainNeighborsForStreamer.m__E000;
		}
		if (terrainNeighborsForStreamer2 != null)
		{
			terrainNeighborsForStreamer2.Left = terrain;
			terrainNeighborsForStreamer2._E002();
			Right = terrainNeighborsForStreamer2.m__E000;
		}
		if (terrainNeighborsForStreamer3 != null)
		{
			terrainNeighborsForStreamer3.Bottom = terrain;
			terrainNeighborsForStreamer3._E002();
			Top = terrainNeighborsForStreamer3.m__E000;
		}
		if (terrainNeighborsForStreamer4 != null)
		{
			terrainNeighborsForStreamer4.Top = terrain;
			terrainNeighborsForStreamer4._E002();
			Bottom = terrainNeighborsForStreamer4.m__E000;
		}
		if (!_E000)
		{
			_E002();
		}
	}

	private TerrainNeighborsForStreamer _E001(int _E000, int _E001)
	{
		if (_E000 < 0 || _E001 < 0 || _E000 >= ArrayWidth || _E001 >= ArrayHeight)
		{
			return null;
		}
		return TerrainNeighborsForStreamer.m__E001[_E000, _E001];
	}

	public void _E002()
	{
		this.m__E000.SetNeighbors(Left, Top, Right, Bottom);
	}
}
