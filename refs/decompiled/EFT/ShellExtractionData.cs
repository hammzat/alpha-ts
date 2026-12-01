using System;
using UnityEngine;

namespace EFT;

public sealed class ShellExtractionData : MonoBehaviour
{
	[Serializable]
	public struct ExtractionSettings
	{
		public Vector2 ShellsForceXRange;

		public Vector2 ShellsForceYRange;

		public Vector2 ShellsForceZRange;

		public Vector2 ShellsRotationRangeX;

		public Vector2 ShellsRotationRangeY;

		public Vector2 ShellsRotationRangeZ;

		public float ShellForceMultiplier;

		public Vector3 _E000()
		{
			return new Vector3(UnityEngine.Random.Range(ShellsForceXRange.x, ShellsForceXRange.y), UnityEngine.Random.Range(ShellsForceYRange.x, ShellsForceYRange.y), UnityEngine.Random.Range(ShellsForceZRange.x, ShellsForceZRange.y));
		}

		public Vector3 _E001()
		{
			return new Vector3(UnityEngine.Random.Range(ShellsRotationRangeX.x, ShellsRotationRangeX.y), UnityEngine.Random.Range(ShellsRotationRangeY.x, ShellsRotationRangeY.y), UnityEngine.Random.Range(ShellsRotationRangeZ.x, ShellsRotationRangeZ.y));
		}
	}

	public ExtractionSettings ShotSettings;

	public ExtractionSettings MisfireSettings;

	public ExtractionSettings JamSettings;

	public Vector3 _E000()
	{
		return MisfireSettings._E001();
	}

	public Vector3 _E001()
	{
		return MisfireSettings._E000();
	}

	public float _E002()
	{
		return MisfireSettings.ShellForceMultiplier;
	}

	public Vector3 _E003()
	{
		return ShotSettings._E001();
	}

	public Vector3 _E004()
	{
		return ShotSettings._E000();
	}

	public float _E005()
	{
		return ShotSettings.ShellForceMultiplier;
	}

	public Vector3 _E006()
	{
		return JamSettings._E001();
	}

	public Vector3 _E007()
	{
		return JamSettings._E000();
	}

	public float _E008()
	{
		return JamSettings.ShellForceMultiplier;
	}
}
