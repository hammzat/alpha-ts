using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class ActionPanel : UIInputNode
{
	public enum PanelType
	{
		Error,
		Take,
		Taking,
		Change,
		Changing,
		OpenDoor,
		CloseDoor,
		Using,
		Loot,
		Looting,
		Open,
		Opening,
		NoSpace,
		Swap,
		Unlock,
		Hack,
		Hacking,
		Locked
	}

	public sealed class _E76C
	{
		public bool? ShowNormalOrErrorCursor;

		public string Caption;

		public string ErrorMessage;

		public string ItemName;

		public bool ShowLoadingCircle;

		public bool ShowProgressBar;

		public float ProgressBarDelay;
	}

	[SerializeField]
	private Text _caption;

	[SerializeField]
	private Text _itemName;

	[SerializeField]
	private Image _progressBarImage;

	[SerializeField]
	private Image _loadingImage;

	[SerializeField]
	private GameObject _captionPanel;

	[SerializeField]
	private GameObject _itemPanel;

	[SerializeField]
	private GameObject _errorPanel;

	[SerializeField]
	private Text _errorText;

	[SerializeField]
	private Image _cursorImage;

	[SerializeField]
	private Image _errorCursorImage;

	[SerializeField]
	private Image _progressBar;

	[SerializeField]
	private InteractionButton _interactionButtonTemplate;

	[SerializeField]
	private Transform _interactionButtonsContainer;

	private new _E833<_E446, InteractionButton> m__E000;

	private GamePlayerOwner m__E001;

	private DateTime m__E002;

	private DateTime m__E003;

	internal void _E000(GamePlayerOwner _E000)
	{
		base.gameObject.SetActive(value: true);
		this.m__E001 = _E000;
		_E000._E001 += _E001;
		_E001();
	}

	private void _E001()
	{
		if (this.m__E000 != null)
		{
			this.m__E000.Dispose();
			this.m__E000 = null;
		}
		_itemPanel.SetActive(this.m__E001.AvailableInteractionState != null && this.m__E001.AvailableInteractionState.SelectedAction != null && this.m__E001.AvailableInteractionState.SelectedAction.TargetName != null);
		bool flag = this.m__E001.AvailableInteractionState != null && this.m__E001.AvailableInteractionState.Actions.Count == 0 && !string.IsNullOrEmpty(this.m__E001.AvailableInteractionState.Error);
		_errorPanel.SetActive(flag);
		if (flag)
		{
			_errorText.text = this.m__E001.AvailableInteractionState.Error.ToUpper();
		}
		_progressBar.gameObject.SetActive(value: false);
		_interactionButtonsContainer.gameObject.SetActive(this.m__E001.AvailableInteractionState != null && this.m__E001.AvailableInteractionState.Actions.Count > 0);
		if (this.m__E001.AvailableInteractionState != null)
		{
			this.m__E000 = new _E833<_E446, InteractionButton>(this.m__E001.AvailableInteractionState.Actions, _interactionButtonTemplate, _interactionButtonsContainer, delegate(_E446 _E000, InteractionButton _E001)
			{
				_E001._E000(this.m__E001.AvailableInteractionState, _E000);
			});
			if (this.m__E001.AvailableInteractionState.SelectedAction != null && !string.IsNullOrEmpty(this.m__E001.AvailableInteractionState.SelectedAction.TargetName))
			{
				_itemName.text = this.m__E001.AvailableInteractionState.SelectedAction.TargetName._E000().ToUpper();
			}
		}
	}

	protected override void TranslateAxes(ref float[] axes)
	{
	}

	protected override ETranslateResult TranslateCommand(ECommand command)
	{
		if (this.m__E001.AvailableInteractionState != null)
		{
			switch (command)
			{
			case ECommand.ScrollNext:
				this.m__E001.AvailableInteractionState._E001();
				return ETranslateResult.Block;
			case ECommand.ScrollPrevious:
				this.m__E001.AvailableInteractionState._E002();
				return ETranslateResult.Block;
			case ECommand.BeginInteracting:
				if (this.m__E001.AvailableInteractionState.SelectedAction == null)
				{
					break;
				}
				this.m__E001.AvailableInteractionState.SelectedAction.Action();
				return ETranslateResult.Block;
			}
		}
		return ETranslateResult.Ignore;
	}

	protected override ECursorResult ShouldLockCursor()
	{
		return ECursorResult.Ignore;
	}

	private void _E002(_E76C _E000)
	{
		base.gameObject.SetActive(value: true);
		_caption.text = _E000.Caption;
		_itemName.text = _E000.ItemName;
		_errorPanel.SetActive(!string.IsNullOrEmpty(_E000.ErrorMessage));
		_captionPanel.SetActive(!string.IsNullOrEmpty(_E000.Caption));
		_itemPanel.SetActive(!string.IsNullOrEmpty(_E000.ItemName));
		_progressBar.gameObject.SetActive(_E000.ShowProgressBar);
		_loadingImage.gameObject.SetActive(_E000.ShowLoadingCircle);
		_progressBarImage.fillAmount = 1f;
		_cursorImage.gameObject.SetActive(_E000.ShowNormalOrErrorCursor == true);
		_errorCursorImage.gameObject.SetActive(_E000.ShowNormalOrErrorCursor == false);
		if (_E000.ShowProgressBar)
		{
			StartCoroutine(_E004(_E000.ProgressBarDelay));
		}
	}

	public void _E003()
	{
		if (this.m__E000 != null)
		{
			this.m__E000.Dispose();
			this.m__E000 = null;
		}
		StopAllCoroutines();
		this.m__E001._E001 -= _E001;
		base.gameObject.SetActive(value: false);
	}

	private IEnumerator _E004(float _E000)
	{
		this.m__E002 = DateTime.Now;
		this.m__E003 = this.m__E002.AddSeconds(_E000);
		while (DateTime.Now < this.m__E003)
		{
			_progressBarImage.fillAmount = (float)((DateTime.Now - this.m__E002).TotalSeconds / (this.m__E003 - this.m__E002).TotalSeconds);
			if (_loadingImage != null)
			{
				_loadingImage.transform.Rotate(new Vector3(0f, 0f, -10f));
			}
			yield return null;
		}
	}

	[CompilerGenerated]
	private void _E005(_E446 _E000, InteractionButton _E001)
	{
		_E001._E000(this.m__E001.AvailableInteractionState, _E000);
	}
}
