using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class CharacterHealthPanel : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _E76B
	{
		internal string _E000;

		internal bool _E000(Image _E000)
		{
			return _E000.name == this._E000;
		}
	}

	[SerializeField]
	private Image _headImage;

	[SerializeField]
	private Image _chestImage;

	[SerializeField]
	private Image _stomachImage;

	[SerializeField]
	private Image _leftHandImage;

	[SerializeField]
	private Image _rightHandImage;

	[SerializeField]
	private Image _leftLegImage;

	[SerializeField]
	private Image _rightLegImage;

	[SerializeField]
	private GameObject _effectsPanel;

	[SerializeField]
	private Image _hydrationIcon;

	[SerializeField]
	private Image _energyIcon;

	private _E494 m__E000;

	private Image[] m__E001;

	private void Awake()
	{
		this.m__E001 = new Image[Enum.GetValues(typeof(EBodyPart)).Length - 1];
		this.m__E001[0] = _headImage;
		this.m__E001[1] = _chestImage;
		this.m__E001[3] = _leftHandImage;
		this.m__E001[4] = _rightHandImage;
		this.m__E001[2] = _stomachImage;
		this.m__E001[5] = _leftLegImage;
		this.m__E001[6] = _rightLegImage;
	}

	public void _E000(_E494 _E000)
	{
		this.m__E000 = _E000;
		this.m__E000._E01C += _E002;
		this.m__E000._E01D += _E003;
		base.gameObject.SetActive(value: true);
		_E004();
		_E006();
	}

	public void _E001()
	{
		this.m__E000._E01C -= _E002;
		this.m__E000._E01D -= _E003;
		_E007();
		base.gameObject.SetActive(value: false);
	}

	private void _E002(_E474 _E000)
	{
		if (_E000.IconId != string.Empty)
		{
			_E008(_E000.IconId);
		}
	}

	private void _E003(_E474 _E000)
	{
		if (_E000.IconId != string.Empty)
		{
			_E009(_E000.IconId);
		}
	}

	private void _E004()
	{
		if (this.m__E001 != null)
		{
			for (int i = 0; i < this.m__E001.Length; i++)
			{
				_E005((EBodyPart)i);
			}
		}
	}

	private void _E005(EBodyPart _E000)
	{
		if (this.m__E000 != null)
		{
			float num = this.m__E000._E1B3(_E000)._E000();
			float num2 = 1f - num / 0.8f;
			bool flag = this.m__E000._E1B5(_E000);
			this.m__E001[(uint)_E000].color = (flag ? new Color(0f, 0f, 0f, 1f) : ((!(num > 0.8f)) ? new Color(1f, 0f, 0f, 0.2f + num2 * 0.6f) : new Color(1f, 1f, 1f, 0.1f)));
		}
	}

	private void _E006()
	{
		_E007();
		if (this.m__E001 == null)
		{
			return;
		}
		for (int i = 0; i < this.m__E001.Length; i++)
		{
			IEnumerable<_E476> enumerable = this.m__E000._E1B4((EBodyPart)i);
			foreach (_E476 item in enumerable)
			{
				_E008(item.IconId);
			}
		}
	}

	private void _E007()
	{
		Image[] componentsInChildren = _effectsPanel.GetComponentsInChildren<Image>();
		foreach (Image image in componentsInChildren)
		{
			UnityEngine.Object.DestroyImmediate(image.gameObject);
		}
	}

	private void _E008(string _E000)
	{
		Sprite sprite = Resources.Load<Sprite>(_E914._E000(48725) + _E000);
		if (!(sprite == null))
		{
			GameObject gameObject = new GameObject();
			Image image = gameObject.AddComponent<Image>();
			image.sprite = sprite;
			image.SetNativeSize();
			RectTransform component = gameObject.GetComponent<RectTransform>();
			if (component != null)
			{
				component.pivot = new Vector2(0f, 1f);
			}
			gameObject.name = _E000;
			gameObject.transform.SetParent(_effectsPanel.transform);
			gameObject.transform.localPosition = Vector3.zero;
		}
	}

	private void _E009(string _E000)
	{
		foreach (Image item in from image in GetComponentsInChildren<Image>()
			where image.name == _E000
			select image)
		{
			UnityEngine.Object.DestroyImmediate(item.gameObject);
		}
	}

	private void Update()
	{
		_E004();
	}
}
