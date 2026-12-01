using UnityEngine;

public class TwoValueBar : MonoBehaviour
{
	[SerializeField]
	private RectTransform _baseFill;

	[SerializeField]
	private RectTransform _newFill;

	[SerializeField]
	private RectTransform _newGlow;

	[SerializeField]
	private float _spacing;

	private float m__E000;

	public void _E000(float _E000)
	{
		_baseFill.anchorMax = new Vector2(_E000, _baseFill.anchorMax.y);
		this.m__E000 = ((!(_E000 > 0f)) ? 0f : _spacing);
	}

	public void _E001(float _E000)
	{
		_newFill.anchorMin = new Vector2(_baseFill.anchorMax.x, _newFill.anchorMin.y);
		_newFill.anchorMax = new Vector2(_E000, _newFill.anchorMax.y);
		_newFill.anchoredPosition = new Vector2(this.m__E000, _newFill.anchoredPosition.y);
		_newFill.sizeDelta = new Vector2(0f - this.m__E000, _newFill.sizeDelta.y);
		if (!(_newGlow == null))
		{
			_newGlow.anchorMin = new Vector2(_E000, _newFill.anchorMin.y);
			_newGlow.anchorMax = new Vector2(_E000, _newFill.anchorMax.y);
		}
	}
}
