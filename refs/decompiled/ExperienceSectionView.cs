using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class ExperienceSectionView : UIElement
{
	[SerializeField]
	private Image _icon;

	[SerializeField]
	private Text _caption;

	[SerializeField]
	private Text _value;

	[SerializeField]
	private Transform _articlesContainer;

	[SerializeField]
	private ExperienceArticleView _articleTemplate;

	[CompilerGenerated]
	private new static Action<_E7EE, ExperienceArticleView> m__E000;

	public void _E000(_E7EF _E000)
	{
		base._E000();
		_caption.text = _E000.Name;
		_value.text = _E000.Sum._E000();
		UI._E006(_E000.Articles, _articleTemplate, _articlesContainer, delegate(_E7EE obj, ExperienceArticleView _E001)
		{
			_E001._E000(obj);
		});
	}

	[CompilerGenerated]
	private static void _E001(_E7EE _E000, ExperienceArticleView _E001)
	{
		_E001._E000(_E000);
	}
}
