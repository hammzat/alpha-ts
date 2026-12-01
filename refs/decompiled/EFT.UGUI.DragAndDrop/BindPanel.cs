using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI.DragAndDrop;

public class BindPanel : MonoBehaviour
{
	[SerializeField]
	private Text _hotKey;

	public void _E000(EBoundItem _E000)
	{
		_hotKey.text = GameSettings.Instance.Shared.GetBoundItemNames[_E000];
		base.gameObject.SetActive(value: true);
	}

	public void _E001()
	{
		base.gameObject.SetActive(value: false);
	}
}
