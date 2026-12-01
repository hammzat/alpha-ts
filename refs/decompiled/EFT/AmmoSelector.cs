using System;
using System.Collections.Generic;
using UnityEngine;

namespace EFT;

public class AmmoSelector : UIInputNode
{
	public bool IsShown;

	private new int m__E000;

	private List<_E2B6> m__E001;

	public List<AmmoPreviewer> MagsViews = new List<AmmoPreviewer>();

	public AmmoPreviewer AmmoPreviewerPrefab;

	[SerializeField]
	private AmmoPreviewer CancelView;

	private Action m__E002;

	private new int _E000
	{
		get
		{
			return this.m__E000;
		}
		set
		{
			if (value != this.m__E000)
			{
				_E000(this.m__E000, value);
				this.m__E000 = value;
			}
		}
	}

	private void _E000(int _E000, int _E001)
	{
		Debug.Log(_E000 + _E914._E000(41231) + _E001);
		MagsViews[_E000]._E001();
		MagsViews[_E001]._E000();
	}

	public void _E001()
	{
		this._E000 = (this._E000 + 1) % this.m__E001.Count;
	}

	public void _E002()
	{
		this._E000 = (this._E000 - 1 + this.m__E001.Count) % this.m__E001.Count;
	}

	public void _E003(List<_E2B6> _E000, Action _E001)
	{
		base.gameObject.SetActive(value: true);
		this.m__E002 = _E001;
		MagsViews.Add(CancelView);
		this.m__E001 = new List<_E2B6>();
		for (int i = 0; i < _E000.Count; i++)
		{
			_E2B6 obj = _E000[i];
			AmmoPreviewer ammoPreviewer = UnityEngine.Object.Instantiate(AmmoPreviewerPrefab);
			ammoPreviewer._E003();
			ammoPreviewer._E004(obj.Count.ToString());
			MagsViews.Add(ammoPreviewer);
		}
		this.m__E001.AddRange(_E000);
		for (int j = 0; j < MagsViews.Count; j++)
		{
			AmmoPreviewer ammoPreviewer2 = MagsViews[j];
			ammoPreviewer2.transform.SetParent(base.transform);
			RectTransform component = ammoPreviewer2.GetComponent<RectTransform>();
			component.localPosition = new Vector3(0f, (float)(-(j + 1)) * 64f);
			if (j > 0)
			{
				_E2B6 obj2 = _E000[j - 1];
				_E2B6 obj3 = obj2;
				component.sizeDelta = new Vector2(obj3.Height * 64, 64f);
			}
		}
		CancelView.gameObject.SetActive(value: true);
		IsShown = true;
		this.m__E000 = 0;
		this._E000(this.m__E000, 0);
	}

	public void _E004()
	{
		foreach (AmmoPreviewer magsView in MagsViews)
		{
			if (magsView != CancelView)
			{
				UnityEngine.Object.Destroy(magsView.gameObject);
			}
		}
		MagsViews.Clear();
		this.m__E001 = null;
		CancelView.gameObject.SetActive(value: false);
		IsShown = false;
		base.gameObject.SetActive(value: false);
	}

	protected override ETranslateResult TranslateCommand(ECommand command)
	{
		switch (command)
		{
		case ECommand.NextMagazine:
			_E002();
			return ETranslateResult.Block;
		case ECommand.PreviousMagazine:
			_E001();
			return ETranslateResult.Block;
		case ECommand.ReloadWeapon:
			this.m__E002();
			return ETranslateResult.Block;
		default:
			return ETranslateResult.Ignore;
		}
	}

	protected override void TranslateAxes(ref float[] axes)
	{
	}

	protected override ECursorResult ShouldLockCursor()
	{
		return ECursorResult.Ignore;
	}
}
