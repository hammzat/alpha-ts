using System;
using System.Runtime.CompilerServices;
using Assets.Scripts.UGUI.Utilities;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UGUI;

public class StationaryHealingWindow : MonoBehaviour
{
	[SerializeField]
	private Text _fullyRestoreTime;

	[SerializeField]
	private Text _hpToRestore;

	[SerializeField]
	private Text _healedHpTime;

	[SerializeField]
	private Text _credits;

	[SerializeField]
	private LocalizedText _attentionMessage;

	[SerializeField]
	private InventoryScreenHealthPanel _characterHealthPanel;

	[SerializeField]
	private Button _healingButton;

	[SerializeField]
	private Button _closeButton;

	private Action m__E000;

	private void Awake()
	{
		_healingButton.onClick.AddListener(delegate
		{
			this.m__E000();
		});
		_closeButton.onClick.AddListener(_E001);
	}

	public void Start()
	{
		base.gameObject.AddComponent<DragTrigger>()._E000 += delegate(PointerEventData _E000)
		{
			base.transform.localPosition = base.transform.localPosition + (Vector3)_E000.delta;
		};
	}

	public void _E000(_E494 _E000, Action _E001)
	{
		this.m__E000 = _E001;
		_characterHealthPanel._E000(_E000, null);
		base.gameObject.SetActive(value: true);
	}

	public void _E001()
	{
		base.gameObject.SetActive(value: false);
	}

	[CompilerGenerated]
	private void _E002()
	{
		this.m__E000();
	}

	[CompilerGenerated]
	private void _E003(PointerEventData _E000)
	{
		base.transform.localPosition = base.transform.localPosition + (Vector3)_E000.delta;
	}
}
