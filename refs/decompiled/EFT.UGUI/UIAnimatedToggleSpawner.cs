using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class UIAnimatedToggleSpawner : UISpawner<AnimatedToggle>
{
	[SerializeField]
	private ToggleGroup _toggleGroup;

	[SerializeField]
	private bool _unavailable;

	internal bool _E000
	{
		get
		{
			return SpawnedObject.GetComponent<UISpawnableToggle>()._E000;
		}
		set
		{
			SpawnedObject.GetComponent<UISpawnableToggle>()._E000 = value;
		}
	}

	protected override AnimatedToggle SpawnObject()
	{
		AnimatedToggle animatedToggle = base.SpawnObject();
		animatedToggle.GetComponent<UISpawnableToggle>()._E000(_toggleGroup);
		animatedToggle.interactable = !_unavailable;
		return animatedToggle;
	}

	internal override void _E2D6(string _E000, int _E001, bool _E002)
	{
		UISpawnableToggle component = SpawnedObject.GetComponent<UISpawnableToggle>();
		if (_headerCaption != null && _headerFontSize != 0)
		{
			component._E000(_E000, _E001, _E002, null, null);
		}
	}
}
