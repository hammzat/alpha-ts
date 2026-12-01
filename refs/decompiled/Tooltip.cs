using System.Runtime.CompilerServices;
using UnityEngine;

public class Tooltip : UIElement
{
	[SerializeField]
	private RectTransform _mainTransform;

	private new Coroutine m__E000;

	protected void Show(Vector2 position, float delay = 0f)
	{
		StaticManager._E004(this.m__E000);
		this.m__E000 = StaticManager.Instance._E001(delay, delegate
		{
			_E000();
			_E000(Input.mousePosition);
		});
	}

	public void _E000(Vector2 _E000)
	{
		_E000.x = Mathf.Clamp(_E000.x, 0f, (float)Screen.width - (_mainTransform.sizeDelta.x + _mainTransform.anchoredPosition.x));
		_E000.y = Mathf.Clamp(_E000.y, 0f, (float)Screen.height - ((RectTransform)base.transform).sizeDelta.y);
		((RectTransform)base.transform).anchoredPosition = _E000;
	}

	public override void Close()
	{
		base.Close();
		StaticManager._E004(this.m__E000);
	}

	private void Update()
	{
		_E000(Input.mousePosition);
	}

	[CompilerGenerated]
	private new void _E001()
	{
		_E000();
		_E000(Input.mousePosition);
	}
}
