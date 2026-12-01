using System.Runtime.CompilerServices;
using EFT.UGUI.DragAndDrop;
using UnityEngine;
using UnityEngine.UI;

public class TradingTable : UIElement
{
	[SerializeField]
	private TradingTableGridView _tableGridView;

	[SerializeField]
	private Button _clearTableButton;

	[SerializeField]
	private CanvasGroup _canvasGroup;

	private new _E6A5._E6A9 m__E000;

	private void Awake()
	{
		_clearTableButton.onClick.AddListener(delegate
		{
			this.m__E000._E00B();
		});
	}

	public void _E000(_E6A5._E6A9 _E000)
	{
		this.m__E000 = _E000;
		UI._E003(this.m__E000.TransactionChanged, delegate
		{
			bool transactionInProgress = this.m__E000.TransactionInProgress;
			_canvasGroup.interactable = !transactionInProgress;
			_canvasGroup.alpha = ((!transactionInProgress) ? 1f : 0.3f);
			_canvasGroup.blocksRaycasts = !transactionInProgress;
		});
		base._E000();
		_tableGridView._E000(_E000.SellingTableGrid, _E000);
	}

	public override void Close()
	{
		_tableGridView._E2BA();
		this.m__E000._E00D();
		this.m__E000._E00B();
		base.Close();
	}

	[CompilerGenerated]
	private new void _E001()
	{
		this.m__E000._E00B();
	}

	[CompilerGenerated]
	private void _E002(bool _E000)
	{
		bool transactionInProgress = this.m__E000.TransactionInProgress;
		_canvasGroup.interactable = !transactionInProgress;
		_canvasGroup.alpha = ((!transactionInProgress) ? 1f : 0.3f);
		_canvasGroup.blocksRaycasts = !transactionInProgress;
	}
}
