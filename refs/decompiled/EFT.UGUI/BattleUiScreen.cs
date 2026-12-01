using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.UGUI;

public class BattleUiScreen : UIElement
{
	[CompilerGenerated]
	private sealed class _E767
	{
		internal _E494 _E000;

		internal Player _E001;

		internal _E357 _E002;

		internal _E356 _E003;

		internal GamePlayerOwner _E004;

		internal BattleUiScreen _E005;

		internal void _E000()
		{
			_E005._E000();
			_E005.m__E000 = GameSettings.Instance.Shared.AlwaysShowInterfaceElements;
			_E005._characterHealthPanel._E000(this._E000);
			_E005._battleStancePanel._E000(_E001);
			_E005._quickAccessPanel._E000(_E002, _E003, null);
			_E005._actionPanel._E000(_E004);
			_E005._usingPanel._E000(this._E000, _E003);
			_E005._quickAccessPanel.GetComponent<Animator>().SetBool(_E914._E000(47390), _E005.m__E000);
			_E005._battleStancePanel.GetComponent<Animator>().SetBool(_E914._E000(47390), _E005.m__E000);
			_E005._characterHealthPanel.GetComponent<Animator>().SetBool(_E914._E000(47390), _E005.m__E000);
		}
	}

	[CompilerGenerated]
	private sealed class _E768
	{
		internal Animator _E000;

		internal void _E000()
		{
			this._E000.SetBool(_E914._E000(47390), value: false);
		}
	}

	[SerializeField]
	private CharacterHealthPanel _characterHealthPanel;

	[SerializeField]
	private BattleStancePanel _battleStancePanel;

	[SerializeField]
	private InventoryScreenQuickAccessPanel _quickAccessPanel;

	[SerializeField]
	private UsingPanel _usingPanel;

	[SerializeField]
	private ActionPanel _actionPanel;

	[SerializeField]
	public AmmoCountPanel _ammoCountPanel;

	[SerializeField]
	public AmmoSelector AmmoSelector;

	private new bool m__E000;

	private new bool m__E001;

	private Coroutine m__E002;

	private Coroutine m__E003;

	private Coroutine m__E004;

	private Action m__E005;

	public ActionPanel ActionPanel => _actionPanel;

	internal void _E000(_E494 _E000, _E357 _E001, _E356 _E002, Profile _E003, Player _E004, GamePlayerOwner _E005)
	{
		this.m__E005 = delegate
		{
			base._E000();
			this.m__E000 = GameSettings.Instance.Shared.AlwaysShowInterfaceElements;
			_characterHealthPanel._E000(_E000);
			_battleStancePanel._E000(_E004);
			_quickAccessPanel._E000(_E001, _E002, null);
			_actionPanel._E000(_E005);
			_usingPanel._E000(_E000, _E002);
			_quickAccessPanel.GetComponent<Animator>().SetBool(_E914._E000(47390), this.m__E000);
			_battleStancePanel.GetComponent<Animator>().SetBool(_E914._E000(47390), this.m__E000);
			_characterHealthPanel.GetComponent<Animator>().SetBool(_E914._E000(47390), this.m__E000);
		};
		this.m__E005();
	}

	public override void _E2B7()
	{
		base._E2B7();
		this.m__E005();
	}

	public new void _E001()
	{
		_characterHealthPanel._E001();
		_battleStancePanel._E008();
		_quickAccessPanel._E001();
		_actionPanel._E003();
		base._E001();
	}

	public void _E002()
	{
		if (base.gameObject.activeSelf && !this.m__E000)
		{
			if (this.m__E002 != null)
			{
				StopCoroutine(this.m__E002);
				this.m__E002 = null;
			}
			this.m__E002 = StartCoroutine(_E006(_quickAccessPanel.gameObject));
		}
	}

	public void _E003()
	{
		if (base.gameObject.activeSelf && !this.m__E000)
		{
			if (this.m__E003 != null)
			{
				StopCoroutine(this.m__E003);
				this.m__E003 = null;
			}
			this.m__E003 = StartCoroutine(_E006(_characterHealthPanel.gameObject));
		}
	}

	public void _E004()
	{
		if (base.gameObject.activeSelf && !this.m__E000)
		{
			if (this.m__E004 != null)
			{
				StopCoroutine(this.m__E004);
				this.m__E004 = null;
			}
			this.m__E004 = StartCoroutine(_E006(_battleStancePanel.gameObject));
		}
	}

	public void _E005(bool _E000)
	{
		if (!base.gameObject.activeSelf || this.m__E000)
		{
			return;
		}
		this.m__E001 = _E000;
		Animator component = _battleStancePanel.gameObject.GetComponent<Animator>();
		if (this.m__E004 != null)
		{
			StopCoroutine(this.m__E004);
			this.m__E004 = null;
		}
		if (!_E000)
		{
			this.m__E004 = StartCoroutine(_E007(3f, delegate
			{
				component.SetBool(_E914._E000(47390), value: false);
			}));
		}
		else
		{
			component.SetBool(_E914._E000(47390), value: true);
		}
	}

	private IEnumerator _E006(GameObject _E000)
	{
		if (!this.m__E001)
		{
			Animator component = _E000.GetComponent<Animator>();
			component.SetBool(_E914._E000(47390), value: true);
			yield return new WaitForSeconds(3f);
			component.SetBool(_E914._E000(47390), value: false);
		}
	}

	private IEnumerator _E007(float _E000, Action _E001)
	{
		yield return new WaitForSeconds(_E000);
		_E001();
	}
}
