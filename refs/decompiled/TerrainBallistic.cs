using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.Ballistics;
using UnityEngine;

[RequireComponent(typeof(Terrain))]
public class TerrainBallistic : BaseBallistic
{
	[CompilerGenerated]
	private sealed class _E1CC
	{
		internal int _E000;

		internal TerrainBallistic _E001;

		internal bool _E000(BallisticCollider _E000)
		{
			return _E000.SurfaceSound == _E001.TerrainMaterials[this._E000];
		}
	}

	[CompilerGenerated]
	private sealed class _E1CD
	{
		internal int _E000;

		internal TerrainBallistic _E001;

		internal bool _E000(BallisticCollider _E000)
		{
			return _E000.SurfaceSound == _E001.TerrainMaterials[this._E000];
		}
	}

	private new Terrain m__E000;

	private static GameObject _E001;

	private int _E002;

	private BallisticCollider[] _E003;

	public ESurfaceSound[] TerrainMaterials;

	private void Awake()
	{
		_E002++;
		if (_E001 == null)
		{
			_E001 = new GameObject(_E914._E000(4991));
			_E001.isStatic = true;
			MaterialType[] array = new MaterialType[6]
			{
				MaterialType.Asphalt,
				MaterialType.Soil,
				MaterialType.GrassHigh,
				MaterialType.Concrete,
				MaterialType.Gravel,
				MaterialType.Water
			};
			foreach (MaterialType typeOfMaterial in array)
			{
				BallisticCollider ballisticCollider = _E001.AddComponent<BallisticCollider>();
				ballisticCollider.TypeOfMaterial = typeOfMaterial;
				((BaseBallistic)ballisticCollider)._E000(ballisticCollider.TypeOfMaterial);
				_E000(ballisticCollider);
			}
		}
		BallisticCollider[] components = _E001.GetComponents<BallisticCollider>();
		_E003 = new BallisticCollider[TerrainMaterials.Length];
		int j;
		for (j = 0; j < TerrainMaterials.Length; j++)
		{
			_E003[j] = components.FirstOrDefault((BallisticCollider _E000) => _E000.SurfaceSound == TerrainMaterials[j]);
			if (_E003[j] == null)
			{
				_E003[j] = components.First();
			}
		}
		this.m__E000 = GetComponent<Terrain>();
	}

	private void OnValidate()
	{
		if (_E001 == null)
		{
			return;
		}
		BallisticCollider[] components = _E001.GetComponents<BallisticCollider>();
		_E003 = new BallisticCollider[TerrainMaterials.Length];
		int i;
		for (i = 0; i < TerrainMaterials.Length; i++)
		{
			_E003[i] = components.FirstOrDefault((BallisticCollider _E000) => _E000.SurfaceSound == TerrainMaterials[i]);
			if (_E003[i] == null)
			{
				_E003[i] = components.First();
			}
		}
	}

	private void OnDestroy()
	{
		_E002--;
		if (_E002 < 1)
		{
			UnityEngine.Object.Destroy(_E001);
		}
	}

	public override ESurfaceSound _E086(Vector3 _E000)
	{
		return _E084(_E000).SurfaceSound;
	}

	public override BallisticCollider _E084(Vector3 _E000)
	{
		int num = _E04A._E001(_E000, this.m__E000);
		return _E003[num];
	}

	public static void _E000(BallisticCollider _E000)
	{
		BallisticPreset[] colliderPresets = EFTHardSettings.Instance.ColliderPresets;
		if (colliderPresets != null && colliderPresets.Length >= Enum.GetNames(typeof(MaterialType)).Length)
		{
			BallisticPreset ballisticPreset = colliderPresets[(int)_E000.TypeOfMaterial];
			if (ballisticPreset != null)
			{
				_E000.PenetrationLevel = ballisticPreset[0];
				_E000.PenetrationChance = ballisticPreset[1];
				_E000.RicochetChance = ballisticPreset[2];
				_E000.FragmentationChance = ballisticPreset[3];
				_E000.TrajectoryDeviationChance = ballisticPreset[4];
				_E000.TrajectoryDeviation = ballisticPreset[5];
			}
		}
	}
}
