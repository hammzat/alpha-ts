using System;
using UnityEngine;

namespace EFT.UGUI;

[Serializable]
public class ColorMap
{
	[Serializable]
	public class Data
	{
		public string Id;

		public Color Item;
	}

	[SerializeField]
	private Data[] _items;

	public Color this[string key]
	{
		get
		{
			Data[] items = _items;
			foreach (Data data in items)
			{
				if (data.Id == key)
				{
					return data.Item;
				}
			}
			return Color.black;
		}
	}

	public Color this[Enum key] => this[key.ToString()];
}
