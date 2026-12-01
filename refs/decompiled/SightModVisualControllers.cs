using System.Collections.Generic;
using UnityEngine;

public class SightModVisualControllers : MonoBehaviour
{
	public const string MODE_TRANSFORN_NAME = "mode_";

	public const string LINZA_MODE_NAME = "linza_mode";

	private int m__E000 = -1;

	private readonly List<Transform> _E001 = new List<Transform>();

	public _E313 SightMod;

	private void OnEnable()
	{
		if (_E001.Count == 0)
		{
			List<Transform> list = _E5BB._E018(base.transform, _E914._E000(55115), _E002: false);
			if (list == null || list.Count == 0)
			{
				return;
			}
			List<Transform> list2 = _E5BB._E018(base.transform, _E914._E000(55117), _E002: false);
			_E001.AddRange(list);
			for (int i = 0; i < list2.Count; i++)
			{
				Transform item = list2[i];
				_E001.Remove(item);
			}
			this.m__E000 = 0;
		}
		if (_E001.Count > 0)
		{
			if (this.m__E000 < 0)
			{
				this.m__E000 = _E001.Count;
			}
			_E000();
		}
	}

	public void _E000()
	{
		if (SightMod != null)
		{
			int num = ((SightMod.SightModesCount > 1) ? SightMod.SelectedMode : 0);
			for (int i = 0; i < _E001.Count; i++)
			{
				_E001[i].gameObject.SetActive(num == i);
			}
		}
	}
}
