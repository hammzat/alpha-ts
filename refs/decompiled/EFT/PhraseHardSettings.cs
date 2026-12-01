using UnityEngine;

namespace EFT;

public class PhraseHardSettings : ScriptableObject
{
	private static PhraseHardSettings _E000;

	public readonly float[] Probability = new float[114]
	{
		1f, 1f, 0.8f, 0.9f, 1f, 0.8f, 1f, 1f, 1f, 1f,
		1f, 0.9f, 1f, 0.9f, 1f, 1f, 1f, 1f, 1f, 1f,
		1f, 1f, 1f, 1f, 1f, 1f, 0.9f, 1f, 0.9f, 1f,
		0.9f, 1f, 1f, 1f, 0.7f, 1f, 1f, 0.9f, 1f, 1f,
		1f, 1f, 1f, 1f, 0.7f, 1f, 0.7f, 1f, 0.9f, 1f,
		1f, 1f, 1f, 0.9f, 1f, 1f, 1f, 0.9f, 1f, 0.9f,
		1f, 1f, 1f, 1f, 0.9f, 1f, 1f, 1f, 1f, 1f,
		1f, 1f, 1f, 0.9f, 1f, 1f, 1f, 1f, 1f, 1f,
		1f, 1f, 1f, 1f, 1f, 1f, 0.5f, 1f, 0.9f, 1f,
		0.9f, 1f, 0.9f, 1f, 0.9f, 1f, 0.9f, 0.9f, 0.9f, 0.9f,
		1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 1f, 0.8f,
		0.8f, 1f, 1f, 1f
	};

	public float LIGHT_HURT = 20f;

	public float HEAVY_HURT = 100f;

	public float LOW_HYDRATION_PERCENT = 0.1f;

	public float LOW_ENERGY_PERCENT = 0.05f;

	public static PhraseHardSettings Instance => _E000 ?? (_E000 = Resources.Load<PhraseHardSettings>(_E914._E000(55225)));
}
