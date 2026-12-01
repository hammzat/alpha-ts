using System;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.UGUI;

[Serializable]
public class SpriteMap
{
	[Serializable]
	public class Data
	{
		public string Id;

		public Sprite Sprite;
	}

	[CompilerGenerated]
	private sealed class _E829
	{
		internal string _E000;

		internal bool _E000(Data _E000)
		{
			return _E000.Id == this._E000;
		}
	}

	[SerializeField]
	private Data[] _sprites;

	public Sprite this[string key] => (from _E000 in _sprites
		where _E000.Id == key
		select _E000.Sprite).FirstOrDefault();

	public Sprite this[Enum key] => this[key.ToString()];

	[CompilerGenerated]
	private static Sprite _E000(Data _E000)
	{
		return _E000.Sprite;
	}
}
