using UnityEngine;

public class PhotoSensorGroup : MonoBehaviour
{
	public float SunHeihgtThreshold = 0.1f;

	public Turnable[] Items;

	private bool _E000;

	private void Awake()
	{
		if (!(TOD_Sky.Instance == null))
		{
			_E000 = TOD_Sky.Instance.SunDirection.y > SunHeihgtThreshold;
		}
	}

	private void Update()
	{
		if (TOD_Sky.Instance == null)
		{
			return;
		}
		bool flag = TOD_Sky.Instance.SunDirection.y < SunHeihgtThreshold;
		if (flag != _E000)
		{
			_E000 = flag;
			Turnable[] items = Items;
			foreach (Turnable turnable in items)
			{
				turnable._E0BD((!flag) ? Turnable.State.Off : Turnable.State.On);
			}
		}
	}
}
