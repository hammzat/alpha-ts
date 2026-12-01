using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;
using UnityEngine.UI;

public class DressItemPanel : UIElement
{
	[CompilerGenerated]
	private sealed class _E641
	{
		internal Action<ResourceKey> _E000;

		internal ResourceKey[] _E001;

		internal void _E000(float _E000)
		{
			this._E000(_E001[(int)_E000]);
		}
	}

	[SerializeField]
	private DropDownBox _dropDown;

	[SerializeField]
	private Text _caption;

	[CompilerGenerated]
	private new static Func<ResourceKey, string> m__E000;

	public void _E000(EBodyModelPart _E000, ResourceKey _E001, Action<ResourceKey> _E002)
	{
		base._E000();
		_caption.text = string.Concat(_E000, _E914._E000(25475));
		ResourceKey[] array = DressRoomScreen.BodyParts[_E000];
		_dropDown._E002(array.Select((ResourceKey resourceKey) => resourceKey.path.Substring(resourceKey.path.LastIndexOf('/') + 1).Replace(_E914._E000(1886), string.Empty)).ToArray());
		_dropDown._E2D1(Array.IndexOf(array, _E001));
		_dropDown._E2D2(delegate(float num)
		{
			_E002(array[(int)num]);
		});
	}

	[CompilerGenerated]
	private static string _E001(ResourceKey _E000)
	{
		return _E000.path.Substring(_E000.path.LastIndexOf('/') + 1).Replace(_E914._E000(1886), string.Empty);
	}
}
