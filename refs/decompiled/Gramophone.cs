using EFT;
using UnityEngine;

public class Gramophone : MonoBehaviour
{
	public SoundBank Bank;

	private SoundBank _E000;

	public float BlendOverride = -1f;

	public EnvironmentManager.EnvironmentType Environment;

	private void Update()
	{
		if (!(Bank == null) && Input.GetKeyDown(KeyCode.KeypadEnter))
		{
			MonoBehaviourSingleton<BetterAudio>.Instance._E00C(base.transform.position, Bank, _E6C3._E00A(base.transform.position), Bank.RandomVolume, BlendOverride, Environment);
		}
	}
}
