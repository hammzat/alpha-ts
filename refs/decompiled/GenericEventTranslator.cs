using System;
using EFT;
using UnityEngine;

public class GenericEventTranslator : MonoBehaviour
{
	public Action<SoundBank> OnSoundBankPlay;

	private void PlaySoundBank(UnityEngine.Object bank)
	{
		if (OnSoundBankPlay != null)
		{
			OnSoundBankPlay(bank as SoundBank);
		}
	}
}
