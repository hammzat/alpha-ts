using System;
using UnityEngine;

namespace TerrainSlicingKit;

[AddComponentMenu("Terrain Slicing Kit/Tileable Terrain Maker")]
public class TileableTerrainMaker : MonoBehaviour
{
	[NonSerialized]
	public _E016 backupAlphaMap;

	public int effectedRegionWidth = 1;

	public int columns = 1;

	public int rows = 1;

	public Terrain[,] terrains = new Terrain[1, 1];

	public bool showFoldout = true;

	public bool onlyTileInner;

	public bool onlyTileOuter;

	public bool emptyLocations;

	public bool smoothEdges = true;

	public bool makeAlphaTileable = true;

	private void Awake()
	{
		UnityEngine.Object.Destroy(this);
	}
}
