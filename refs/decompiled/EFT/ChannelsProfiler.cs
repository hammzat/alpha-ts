using System.Collections.Generic;
using UnityEngine;

namespace EFT;

internal sealed class ChannelsProfiler : MonoBehaviourSingleton<ChannelsProfiler>
{
	private readonly Dictionary<string, _E441> m__E000 = new Dictionary<string, _E441>();

	internal _E441 _E000(Channel _E000, _E21A _E001)
	{
		_E441 obj = new _E441(_E000, _E001);
		string text = _E000._E000;
		this.m__E000.Add(text, obj);
		Debug.Log(_E914._E000(52970) + text + _E914._E000(52927));
		return obj;
	}

	internal void _E001(Channel _E000)
	{
		this.m__E000.Remove(_E000._E000);
	}

	public void OnGUI()
	{
		GUILayout.BeginArea(new Rect(0f, 0f, 1200f, 800f));
		GUILayout.BeginHorizontal();
		foreach (KeyValuePair<string, _E441> item in this.m__E000)
		{
			_E441 value = item.Value;
			GUILayout.Space(150f);
			GUILayout.BeginVertical();
			GUILayout.Label(_E914._E000(52887) + item.Key);
			for (int i = 0; i < value._E001.Length; i++)
			{
				_E440 obj = value._E001[i];
				if (obj.Active)
				{
					string text = string.Format(_E914._E000(52892), obj.SenderIndex, obj.ChannelId, obj._E001, obj._E003, obj._E002, obj._E004);
					GUILayout.Label(text);
					text = string.Format(_E914._E000(53098), obj._E005, obj._E007, obj._E006, obj._E008);
					GUILayout.Label(text);
				}
			}
			GUILayout.Space(10f);
			GUILayout.EndVertical();
		}
		GUILayout.EndHorizontal();
		GUILayout.EndArea();
	}
}
