using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;

[ExecuteInEditMode]
public class Location : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _E431
	{
		internal Dictionary<string, _E436> _E000;

		internal _E436 _E000(KeyValuePair<string, ItemTemplate> _E000)
		{
			return this._E000[_E000.Key];
		}
	}

	public string SceneId;

	private static _E436[] m__E000;

	private static _E184 m__E001;

	[CompilerGenerated]
	private static Func<KeyValuePair<string, ItemTemplate>, string> m__E002;

	[CompilerGenerated]
	private static Func<KeyValuePair<string, ItemTemplate>, _E436> m__E003;

	[CompilerGenerated]
	private static Func<KeyValuePair<string, ItemTemplate>, bool> _E004;

	public static _E436[] TemplatesTree => Location.m__E000 ?? (Location.m__E000 = _E000(Location._E000));

	private static _E184 _E000
	{
		get
		{
			if (Location.m__E001 != null)
			{
				return Location.m__E001;
			}
			Debug.Log(_E914._E000(51386));
			if (!_E049<_E25D>.Instantiated)
			{
				_E049<_E25D>._E000(new _E25D());
			}
			if (!_E049<_E25F>.Instantiated)
			{
				_E049<_E25F>._E000(new _E25F());
			}
			Location.m__E001 = Resources.Load<TextAsset>(_E914._E000(4725)).text._E001<_E172<_E184>>().data;
			return Location.m__E001;
		}
	}

	private static _E436[] _E000(_E184 _E000)
	{
		Dictionary<string, _E436> dictionary = _E000.ToDictionary((KeyValuePair<string, ItemTemplate> keyValuePair) => keyValuePair.Key, (KeyValuePair<string, ItemTemplate> keyValuePair) => new _E436
		{
			Template = keyValuePair.Value
		});
		foreach (KeyValuePair<string, _E436> item in dictionary)
		{
			string parent = item.Value.Template._parent;
			if (!string.IsNullOrEmpty(parent))
			{
				dictionary[parent].Children.Add(item.Value);
			}
		}
		return (from keyValuePair in _E000
			where string.IsNullOrEmpty(keyValuePair.Value._parent)
			select dictionary[keyValuePair.Key]).ToArray();
	}

	[CompilerGenerated]
	private static string _E001(KeyValuePair<string, ItemTemplate> _E000)
	{
		return _E000.Key;
	}

	[CompilerGenerated]
	private static _E436 _E002(KeyValuePair<string, ItemTemplate> _E000)
	{
		return new _E436
		{
			Template = _E000.Value
		};
	}

	[CompilerGenerated]
	private static bool _E003(KeyValuePair<string, ItemTemplate> _E000)
	{
		return string.IsNullOrEmpty(_E000.Value._parent);
	}
}
