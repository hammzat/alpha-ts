using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class TacticalComboVisualController : MonoBehaviour
{
	public const string DISABLED_TRANSFORN_NAME = "mode_000";

	public const string LIGHT_BEAM_TRANSFORN_NAME = "mode_";

	private int m__E000 = -1;

	private readonly List<Transform> m__E001 = new List<Transform>();

	public _E28B LightMod;

	private Transform _E002;

	[CompilerGenerated]
	private static Predicate<Transform> _E003;

	private void OnEnable()
	{
		if (this.m__E001.Count == 0)
		{
			List<Transform> list = _E5BB._E018(base.transform, _E914._E000(55115), _E002: false);
			if (list == null || list.Count == 0)
			{
				Debug.LogErrorFormat(base.transform, _E914._E000(55098), _E914._E000(55115), base.transform.name);
				return;
			}
			_E002 = list.Find((Transform _E000) => _E000.name == _E914._E000(55284));
			if (_E002 == null)
			{
				Debug.LogErrorFormat(base.transform, _E914._E000(55043), _E914._E000(55284), base.transform.name);
				return;
			}
			list.Remove(_E002);
			this.m__E001.AddRange(list);
			this.m__E000 = 0;
		}
		if (this.m__E001.Count > 0)
		{
			if (this.m__E000 < 0)
			{
				this.m__E000 = this.m__E001.Count;
			}
			_E000();
		}
	}

	public void _E000()
	{
		if (LightMod != null)
		{
			if (_E002 != null)
			{
				_E002.gameObject.SetActive(!LightMod.IsActive);
			}
			for (int i = 0; i < this.m__E001.Count; i++)
			{
				this.m__E001[i].gameObject.SetActive(LightMod.IsActive && LightMod.SelectedMode == i);
			}
		}
	}

	[CompilerGenerated]
	private static bool _E001(Transform _E000)
	{
		return _E000.name == _E914._E000(55284);
	}
}
