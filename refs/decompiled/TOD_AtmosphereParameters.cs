using System;
using UnityEngine;

[Serializable]
public class TOD_AtmosphereParameters
{
	[_E017(0f)]
	[Tooltip("Intensity of the atmospheric Rayleigh scattering.")]
	public float RayleighMultiplier = 1f;

	[_E017(0f)]
	[Tooltip("Intensity of the atmospheric Mie scattering.")]
	public float MieMultiplier = 1f;

	[_E017(0f)]
	[Tooltip("Overall brightness of the atmosphere.")]
	public float Brightness = 1.5f;

	[Tooltip("Overall contrast of the atmosphere.")]
	[_E017(0f)]
	public float Contrast = 1.5f;

	[Tooltip("Directionality factor that determines the size of the glow around the sun.")]
	[_E019(0f, 1f)]
	public float Directionality = 0.7f;

	[_E019(0f, 1f)]
	[Tooltip("Density of the fog covering the sky.")]
	public float Fogginess;
}
