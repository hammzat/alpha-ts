using System;
using EFT.UGUI.DragAndDrop;
using UnityEngine;
using UnityEngine.UI;

public class ExamineCharacteristicPanel : UIElement
{
	[SerializeField]
	private Slider _examineProgressSlider;

	[SerializeField]
	private Text _examineLabel;

	private new readonly Color32 m__E000 = Color.red;

	private new readonly Color32 _E001 = new Color32(84, 193, byte.MaxValue, byte.MaxValue);

	private ItemView _E002;

	private DateTime _E003;

	private DateTime _E004;

	public void _E000(ItemView _E000)
	{
		_examineLabel.text = _E914._E000(46757)._E000();
		_examineLabel.color = this.m__E000;
		_E002 = _E000;
		_E003 = _E000.ExaminedStartTime;
		_E004 = _E000.ExaminedEndTime;
		_examineProgressSlider.maxValue = 1f;
	}

	private void Update()
	{
		if (_E002 != null && (bool)_E002.IsBeingExamined)
		{
			float num = (float)((DateTime.Now - _E003).TotalSeconds / (_E004 - _E003).TotalSeconds);
			int num2 = Mathf.Clamp((int)(_E002.Item.ExamineTime * 10f * num / (_E002.Item.ExamineTime * 10f) * 100f), 0, 100);
			_examineProgressSlider.value = num;
			_examineLabel.text = _E914._E000(46751)._E000() + _E914._E000(7270) + num2 + _E914._E000(46963);
			if (_examineLabel.color != _E001)
			{
				_examineLabel.color = _E001;
			}
		}
	}
}
