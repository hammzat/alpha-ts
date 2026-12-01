using EFT.Ballistics;
using UnityEngine;

public class BaseBallistic : MonoBehaviour
{
	public enum ESurfaceSound
	{
		Concrete,
		Metal,
		Wood,
		Soil,
		Grass,
		Asphalt,
		Glass,
		Gravel,
		MetalThin,
		Puddle,
		Slate,
		Tile,
		WoodThick
	}

	[HideInInspector]
	public ESurfaceSound SurfaceSound;

	public virtual ESurfaceSound _E086(Vector3 _E000)
	{
		return SurfaceSound;
	}

	public virtual BallisticCollider _E084(Vector3 _E000)
	{
		return null;
	}

	public void _E000(MaterialType _E000)
	{
		switch (_E000)
		{
		case MaterialType.Asphalt:
			SurfaceSound = ESurfaceSound.Asphalt;
			break;
		case MaterialType.Concrete:
		case MaterialType.Stone:
			SurfaceSound = ESurfaceSound.Concrete;
			break;
		case MaterialType.Tile:
			SurfaceSound = ESurfaceSound.Tile;
			break;
		case MaterialType.GarbageMetal:
		case MaterialType.MetalThin:
			SurfaceSound = ESurfaceSound.MetalThin;
			break;
		case MaterialType.Chainfence:
		case MaterialType.Grate:
		case MaterialType.MetalThick:
			SurfaceSound = ESurfaceSound.Metal;
			break;
		case MaterialType.Gravel:
			SurfaceSound = ESurfaceSound.Gravel;
			break;
		case MaterialType.Mud:
		case MaterialType.Soil:
		case MaterialType.SoilForest:
			SurfaceSound = ESurfaceSound.Soil;
			break;
		case MaterialType.Pebbles:
			SurfaceSound = ESurfaceSound.Slate;
			break;
		case MaterialType.WoodThick:
			SurfaceSound = ESurfaceSound.WoodThick;
			break;
		case MaterialType.Cardboard:
		case MaterialType.GarbagePaper:
		case MaterialType.WoodThin:
			SurfaceSound = ESurfaceSound.Wood;
			break;
		case MaterialType.GrassHigh:
		case MaterialType.GrassLow:
			SurfaceSound = ESurfaceSound.Grass;
			break;
		case MaterialType.Glass:
		case MaterialType.GlassShattered:
			SurfaceSound = ESurfaceSound.Glass;
			break;
		case MaterialType.Water:
		case MaterialType.WaterPuddle:
			SurfaceSound = ESurfaceSound.Puddle;
			break;
		case MaterialType.Body:
		case MaterialType.Fabric:
		case MaterialType.GenericSoft:
		case MaterialType.Plastic:
			break;
		}
	}
}
