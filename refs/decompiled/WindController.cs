using System;
using System.Collections.Generic;
using UnityEngine;

public class WindController : MonoBehaviour
{
	[Serializable]
	public class WiresController
	{
		public float StrengthMultiplyer = 120f;

		public float MaxValue = 0.4f;

		public float FreqDelta = 1f;

		public float WindScale = 0.08f;

		public float WindFreq = 0.8f;

		public float MaxWinFreq = 1f;

		public float DetailWindAmp = 0.05f;

		public float DetailWindScale = 0.3f;

		public float DetailWindFreq = 2f;

		public float WiresMaxWindOffsetMultiplier = 2.1f;

		public float WiresMaxWindAmplitudeMultiplier = 0.3f;

		private Vector2 _windFuncOffsetAndScale = new Vector2(0f, 1f);

		public void Update(Vector3 wind, float windMagnitude)
		{
			windMagnitude *= StrengthMultiplyer;
			if (windMagnitude > MaxValue)
			{
				windMagnitude = MaxValue;
			}
			wind = wind.normalized * windMagnitude;
			float num = 1f + windMagnitude * FreqDelta;
			float num2 = windMagnitude / MaxValue;
			Shader.SetGlobalVector(_E914._E000(94282), wind);
			Shader.SetGlobalFloat(_E914._E000(94256), Mathf.Lerp(WindFreq, MaxWinFreq, num2) * num);
			Shader.SetGlobalFloat(_E914._E000(94242), WindScale);
			Shader.SetGlobalFloat(_E914._E000(94227), DetailWindScale);
			Shader.SetGlobalFloat(_E914._E000(94214), DetailWindFreq * num);
			Shader.SetGlobalFloat(_E914._E000(94458), DetailWindAmp);
			_windFuncOffsetAndScale.x = WiresMaxWindOffsetMultiplier * num2;
			_windFuncOffsetAndScale.y = Mathf.Lerp(1f, WiresMaxWindAmplitudeMultiplier, num2);
			Shader.SetGlobalVector(_E914._E000(94447), _windFuncOffsetAndScale);
		}
	}

	[Serializable]
	public struct GrassWindParams(float _E000, float _E001, float _E002)
	{
		public float Speed = _E000;

		public float Size = _E001;

		public float Blending = _E002;
	}

	public float WindZoneMultiplyer;

	public WindZone WindZone;

	public WiresController Wires;

	public float RainWindMultiplier = 1f;

	public double CloudWindMultiplier = 1.0;

	public float BilboardTreesWindMultiplier = 0.4f;

	public GrassWindParams GrassMinWindParams = new GrassWindParams(0.2f, 2f, 0.2f);

	public GrassWindParams GrassMaxWindParams = new GrassWindParams(5f, 5f, 0.2f);

	private TerrainData[] m__E000;

	private Dictionary<TerrainData, GrassWindParams> m__E001;

	public void _E000(Vector2 _E000)
	{
		float magnitude = _E000.magnitude;
		_E000.Normalize();
		Vector3 vector = new Vector3(_E000.x, 0f, _E000.y);
		Wires.Update(vector, magnitude);
		_E002(vector, magnitude);
		_E001(magnitude);
	}

	private void _E001(float _E000)
	{
		if (!Application.isPlaying || Terrain.activeTerrains == null || Terrain.activeTerrains.Length == 0)
		{
			return;
		}
		_E000 *= WindZoneMultiplyer;
		WindZone.windMain = Mathf.Clamp(_E000, 0.01f, 0.999f);
		if (this.m__E000 == null)
		{
			Terrain[] activeTerrains = Terrain.activeTerrains;
			if (activeTerrains == null || activeTerrains.Length == 0)
			{
				return;
			}
			this.m__E000 = new TerrainData[activeTerrains.Length];
			this.m__E001 = new Dictionary<TerrainData, GrassWindParams>(activeTerrains.Length);
			for (int i = 0; i < activeTerrains.Length; i++)
			{
				this.m__E000[i] = activeTerrains[i].terrainData;
				this.m__E001.Add(this.m__E000[i], new GrassWindParams(this.m__E000[i].wavingGrassStrength, this.m__E000[i].wavingGrassSpeed, this.m__E000[i].wavingGrassAmount));
			}
		}
		if (this.m__E000 != null && this.m__E000.Length != 0)
		{
			TerrainData[] array = this.m__E000;
			foreach (TerrainData terrainData in array)
			{
				terrainData.wavingGrassSpeed = Mathf.Lerp(GrassMinWindParams.Size, GrassMaxWindParams.Size, _E000);
				terrainData.wavingGrassStrength = Mathf.Lerp(GrassMinWindParams.Speed, GrassMaxWindParams.Speed, _E000);
				terrainData.wavingGrassAmount = Mathf.Lerp(GrassMinWindParams.Blending, GrassMaxWindParams.Blending, _E000);
			}
		}
	}

	private void _E002(Vector3 _E000, float _E001)
	{
		if (_E000 != Vector3.zero)
		{
			WindZone.transform.rotation = Quaternion.LookRotation(_E000);
		}
		_E001 *= WindZoneMultiplyer;
		_E001 = Mathf.Clamp(_E001, 0.01f, 0.999f);
		if (float.IsNaN(_E001) || float.IsInfinity(_E001))
		{
			_E001 = 0.01f;
		}
		WindZone.windMain = _E001;
	}

	private void Start()
	{
		Shader.SetGlobalFloat(_E914._E000(94290), BilboardTreesWindMultiplier);
	}

	private void OnDisable()
	{
		_E003();
	}

	private void OnDestroy()
	{
		_E003();
	}

	private void _E003()
	{
		if (this.m__E001 == null)
		{
			return;
		}
		foreach (KeyValuePair<TerrainData, GrassWindParams> item in this.m__E001)
		{
			item.Key.wavingGrassSpeed = item.Value.Size;
			item.Key.wavingGrassStrength = item.Value.Speed;
			item.Key.wavingGrassAmount = item.Value.Blending;
		}
		this.m__E001 = null;
		this.m__E000 = null;
	}
}
