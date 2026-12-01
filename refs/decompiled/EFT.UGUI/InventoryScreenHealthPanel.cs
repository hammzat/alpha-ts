using System.Collections.Generic;
using EFT.UGUI.DragAndDrop;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class InventoryScreenHealthPanel : MonoBehaviour
{
	[SerializeField]
	private Text _health;

	[SerializeField]
	private Text _healthEffect;

	[SerializeField]
	private Text _healthMax;

	[SerializeField]
	private EFT.UGUI.DragAndDrop.ContextMenu _contextMenu;

	[SerializeField]
	private HealthParametersPanel _parametersPanel;

	[SerializeField]
	private SimpleTooltip _tooltip;

	[SerializeField]
	private BodyPartView _head;

	[SerializeField]
	private BodyPartView _chest;

	[SerializeField]
	private BodyPartView _stomach;

	[SerializeField]
	private BodyPartView _leftArm;

	[SerializeField]
	private BodyPartView _rightArm;

	[SerializeField]
	private BodyPartView _leftLeg;

	[SerializeField]
	private BodyPartView _rightLeg;

	private _E494 m__E000;

	private Dictionary<EBodyPart, BodyPartView> m__E001;

	public void _E000(_E494 _E000, _E326 _E001)
	{
		base.gameObject.SetActive(value: true);
		if (this.m__E001 == null)
		{
			this.m__E001 = new Dictionary<EBodyPart, BodyPartView>(default(_E5AE<EBodyPart>))
			{
				{
					EBodyPart.Head,
					_head
				},
				{
					EBodyPart.Chest,
					_chest
				},
				{
					EBodyPart.LeftArm,
					_leftArm
				},
				{
					EBodyPart.RightArm,
					_rightArm
				},
				{
					EBodyPart.Stomach,
					_stomach
				},
				{
					EBodyPart.LeftLeg,
					_leftLeg
				},
				{
					EBodyPart.RightLeg,
					_rightLeg
				}
			};
		}
		this.m__E000 = _E000;
		this.m__E000._E01C += _E002;
		this.m__E000._E01D += _E003;
		_parametersPanel._E000(_E000, _E001);
		foreach (KeyValuePair<EBodyPart, BodyPartView> item in this.m__E001)
		{
			item.Value.EffectsPanel._E000(this.m__E000._E1B4(item.Key), _tooltip);
			item.Value.Button._E000(this.m__E000, item.Key);
		}
		_E004();
	}

	public void _E001()
	{
		this.m__E000._E01D -= _E003;
		this.m__E000._E01C -= _E002;
		foreach (KeyValuePair<EBodyPart, BodyPartView> item in this.m__E001)
		{
			item.Value.EffectsPanel._E001();
			item.Value.Button._E001();
		}
		base.gameObject.SetActive(value: false);
	}

	private void _E002(_E474 _E000)
	{
		if (_E000.BodyPart != EBodyPart.Common)
		{
			this.m__E001[_E000.BodyPart].EffectsPanel._E002(_E000.IconId);
		}
	}

	private void _E003(_E474 _E000)
	{
		if (_E000.BodyPart != EBodyPart.Common)
		{
			this.m__E001[_E000.BodyPart].EffectsPanel._E003(_E000.IconId);
		}
	}

	private void _E004()
	{
		foreach (KeyValuePair<EBodyPart, BodyPartView> item in this.m__E001)
		{
			EBodyPart key = item.Key;
			item.Value._E000(this.m__E000._E1B3(key), this.m__E000._E1B5(key));
		}
	}

	private void Update()
	{
		_E004();
	}
}
