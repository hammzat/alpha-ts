using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UGUI.DragAndDrop;
using UnityEngine;
using UnityEngine.UI;

public class TradingRequisitePanel : ItemOnGrid, _E780
{
	[SerializeField]
	private Text _count;

	[SerializeField]
	private GameObject _yesCheck;

	[SerializeField]
	private GameObject _noCheck;

	private new _E6A5._E6A6 m__E000;

	private new _E6A5._E6A9 m__E001;

	[CompilerGenerated]
	private static Func<_E6A5._E6A8, int> m__E002;

	public void _E000(_E6A5._E6A6 _E000, _E6A5._E6A9 _E001)
	{
		this.m__E000 = _E000;
		this.m__E001 = _E001;
		base._E000(_E000.RequiredItem);
		UI._E003(_E000.PreparedChanged, this._E001);
		UI._E003(_E001.QuantityChanged, this._E001);
	}

	private void _E001(bool _E000)
	{
		Icon.color = ((this.m__E000.PreparedItems.Count <= 0) ? new Color(1f, 1f, 1f, 0.3f) : Color.white);
		int num = this.m__E000.PreparedItems.Sum((_E6A5._E6A8 obj) => obj.Count);
		int num2 = this.m__E000.RequiredItem.StackObjectsCount * this.m__E001.CurrentQuantity;
		bool flag = num2 != 1;
		bool flag2 = num >= num2;
		_count.gameObject.SetActive(flag);
		if (flag)
		{
			_count.text = string.Format(_E914._E000(45848), num, num2, _E914._E000(45942));
		}
		_yesCheck.SetActive(flag2);
		_noCheck.SetActive(!flag2);
	}

	public void _E2C2(DraggedItemView _E000, ItemView _E001)
	{
	}

	public void _E2C3()
	{
	}

	public void _E2C4(ItemView _E000)
	{
	}

	public void _E2C5(ItemView _E000)
	{
	}

	public bool _E2C1(DraggedItemView _E000, ItemView _E001)
	{
		return this.m__E000._E000(_E000.Item);
	}

	public bool _E2BF(ItemView _E000)
	{
		return false;
	}

	public void _E2C0(DraggedItemView _E000)
	{
	}

	public void _E2BC(_E780 _E000, DraggedItemView _E001, ItemView _E002, _E8D5 _E003)
	{
		this.m__E000._E001(_E001.Item);
		_E001.OriginalItemView.IsBeingDragged.Value = false;
	}

	public void _E2BD(_E780 _E000, DraggedItemView _E001, ItemView _E002, _E8D5 _E003)
	{
		this.m__E000._E001(_E001.Item);
		_E001.OriginalItemView.IsBeingDragged.Value = false;
	}

	public void _E2BE(_E780 _E000, DraggedItemView _E001, ItemView _E002)
	{
		this.m__E000._E001(_E001.Item);
		_E001.OriginalItemView.IsBeingDragged.Value = false;
	}

	public _E35E _E2BB(Item _E000)
	{
		return null;
	}

	[CompilerGenerated]
	private static int _E002(_E6A5._E6A8 _E000)
	{
		return _E000.Count;
	}
}
