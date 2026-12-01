using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.UI;

public class DurabilitySlider : Slider
{
	[SerializeField]
	private Image _background;

	[SerializeField]
	private Sprite _backgroundDangerZone;

	[SerializeField]
	private Sprite _backgroundDefault;

	[SerializeField]
	private Image _fill;

	[SerializeField]
	private Sprite _fillDangerZone;

	[SerializeField]
	private Sprite _fillDefault;

	[SerializeField]
	private GameObject _glow;

	[SerializeField]
	private GameObject _repairRequiredIcon;

	[CompilerGenerated]
	private float m__E000;

	private float _E000
	{
		[CompilerGenerated]
		get
		{
			return this.m__E000;
		}
		[CompilerGenerated]
		set
		{
			this.m__E000 = value;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		base.interactable = false;
	}

	internal void _E000(Weapon _E000, float _E001)
	{
		base.maxValue = _E000.MaxDurability;
		this._E000 = _E001;
		this._E001(_E000.Durability);
	}

	internal void _E001(float _E000)
	{
		value = _E000;
		bool flag = _E000 <= this._E000;
		_glow.gameObject.SetActive(flag);
		_repairRequiredIcon.gameObject.SetActive(flag);
		_background.sprite = ((!flag) ? _backgroundDefault : _backgroundDangerZone);
		_fill.sprite = ((!flag) ? _fillDefault : _fillDangerZone);
	}
}
