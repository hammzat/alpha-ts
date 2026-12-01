using UnityEngine;

namespace EFT.UGUI;

public class QuestsScreen : UIElement
{
	[SerializeField]
	private QuestView _questView;

	[SerializeField]
	private QuestsListView _questsListView;

	private new _E6A1 m__E000;

	private new _E67E._E690 _E001;

	private _E549 _E002;

	private _E6A5 _E003;

	private void Awake()
	{
	}

	public void _E000(_E6A1 _E000, _E67E._E690 _E001, _E326 _E002, _E549 _E003, _E6A5 _E004)
	{
		base._E000();
		this.m__E000 = _E000;
		this._E001 = _E001;
		this._E002 = _E003;
		this._E003 = _E004;
		_questsListView.Show(this.m__E000, this._E001, _E002, this._E002, this._E003, _questView);
	}

	public override void Close()
	{
		_questsListView.HideList();
		base.Close();
	}
}
