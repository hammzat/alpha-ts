using System.Collections.Generic;
using EFT;
using UnityEngine;

public class TreeInteractive : MonoBehaviour
{
	private const float _E000 = 0.05f;

	private const float _E001 = 1f;

	public Terrain Terrain;

	public int InstanceIndex;

	[SerializeField]
	private SoundBank _soundBank;

	private Dictionary<Collider, BetterSource> _E002 = new Dictionary<Collider, BetterSource>();

	private Dictionary<Collider, Vector3> _E003 = new Dictionary<Collider, Vector3>();

	private void OnTriggerEnter(Collider collider)
	{
		Player component = collider.GetComponent<Player>();
		if (!(component == null) && !_E002.ContainsKey(collider))
		{
			BetterSource betterSource = MonoBehaviourSingleton<BetterAudio>.Instance._E00E(_soundBank);
			betterSource.ForceOneShot = false;
			_E002[collider] = betterSource;
			_E003[collider] = Vector3.zero;
			betterSource.transform.position = collider.transform.position;
			_soundBank._E003(betterSource, EnvironmentManager.EnvironmentType.Outdoor, 0f);
		}
	}

	private void OnTriggerExit(Collider collider)
	{
		if (_E002.ContainsKey(collider))
		{
			BetterSource betterSource = _E002[collider];
			if (!betterSource._E24E(1f, betterSource._E243))
			{
				betterSource._E243();
			}
			_E002.Remove(collider);
		}
	}

	private void OnTriggerStay(Collider collider)
	{
		if (_E002.ContainsKey(collider))
		{
			BetterSource betterSource = _E002[collider];
			if (Vector3.Distance(_E003[collider], collider.transform.position) <= 0.05f)
			{
				betterSource._E24E(1f, betterSource.source1.Stop);
			}
			else if (!betterSource.source1.isPlaying)
			{
				betterSource.transform.position = collider.transform.position;
				_soundBank._E003(betterSource, EnvironmentManager.EnvironmentType.Outdoor, 0f);
			}
			_E003[collider] = collider.transform.position;
		}
	}
}
