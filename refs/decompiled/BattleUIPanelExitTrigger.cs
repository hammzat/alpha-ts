using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BattleUIPanelExitTrigger : BattleUIPanel
{
	[SerializeField]
	public Text _extractionLabel;

	[SerializeField]
	private Image _overlapBlackImage;

	private new Coroutine m__E000;

	private new Coroutine m__E001;

	public void _E000(float _E000)
	{
		base._E000();
		_E001();
		this.m__E000 = StaticManager._E003(Co_ShowInfoPanel(1f, 0.8f));
		this.m__E001 = StaticManager._E003(_E002(_E000));
	}

	public override void Close()
	{
		base.Close();
		_E001();
	}

	private new void _E001()
	{
		StaticManager._E005(ref this.m__E000);
		StaticManager._E005(ref this.m__E001);
	}

	private IEnumerator _E002(float _E000)
	{
		float num = _E000;
		while (num > 0f)
		{
			_extractionLabel.text = string.Format(_E914._E000(47403)._E000(), num);
			num -= Time.deltaTime;
			if (num <= 0f)
			{
				Close();
				break;
			}
			yield return null;
		}
	}
}
