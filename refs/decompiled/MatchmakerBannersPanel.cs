using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using UnityEngine;
using UnityEngine.UI;

public class MatchmakerBannersPanel : UIElement
{
	[CompilerGenerated]
	private sealed class _E7D4
	{
		internal int _E000;

		internal MatchmakerBannersPanel _E001;

		internal void _E000(Result<Texture2D> _E000)
		{
			if (_E000.Succeed)
			{
				_E001._E002(_E001.m__E002._Id + _E914._E000(1094) + this._E000 + _E914._E000(1105), _E001.m__E002._Id + _E914._E000(1094) + this._E000 + _E914._E000(1115), _E000.Value, _E003: false);
			}
		}
	}

	[CompilerGenerated]
	private sealed class _E7D5
	{
		internal KeyValuePair<MatchmakerBanner, BannerPageToggle> _E000;

		internal MatchmakerBannersPanel _E001;

		internal void _E000(MatchmakerBanner _E000, bool _E001)
		{
			if (!this._E001.m__E001 && this._E001.m__E000.ElementAt(this._E001._E005).Key != _E000)
			{
				this._E001._E004(this._E001.m__E000.ElementAt(this._E001._E005), _E001: false);
			}
			this._E001._E004(this._E000, _E001);
			if (_E001)
			{
				this._E001.m__E001 = true;
			}
		}
	}

	[SerializeField]
	private ToggleGroup _toggleGroup;

	[SerializeField]
	private MatchmakerBanner _bannerImageTemplate;

	[SerializeField]
	private BannerPageToggle _bannerPageTemplate;

	[SerializeField]
	private Sprite _factoryImage;

	[SerializeField]
	private Sprite _defaultImage;

	[SerializeField]
	private Sprite _bigmapSprite;

	[SerializeField]
	private Text _bannerHeader;

	[SerializeField]
	private Text _bannerDescription;

	[SerializeField]
	private RectTransform _bannerPagesPlaceholder;

	[SerializeField]
	private RectTransform _bannerImagesPlaceholder;

	private new readonly Dictionary<MatchmakerBanner, BannerPageToggle> m__E000 = new Dictionary<MatchmakerBanner, BannerPageToggle>();

	private new bool m__E001;

	private _E18C._E18D m__E002;

	private float m__E003;

	private float m__E004 = 10f;

	private int _E005;

	[CompilerGenerated]
	private static Dictionary<string, int> _E006;

	private new int _E000
	{
		get
		{
			_E005++;
			_E005 %= this.m__E000.Count;
			return _E005;
		}
	}

	public void _E000(_E18C._E18D _E000, _E6A0 _E001)
	{
		this.m__E002 = _E000;
		this.m__E003 = Time.time;
		_E18C._E18D._E192[] banners = _E000.Banners;
		foreach (Transform item in _bannerPagesPlaceholder)
		{
			Object.Destroy(item.gameObject);
		}
		_E003((_E000._Id + _E914._E000(1105))._E000(), (_E000._Id + _E914._E000(1115))._E000(), this._E001(_E000), _E003: true);
		for (int i = 0; i < banners.Length; i++)
		{
			int num = i;
			_E18C._E18D._E192 obj = banners[i];
			_E001._E25C(_E914._E000(85833) + obj.pic.path, delegate(Result<Texture2D> result)
			{
				if (result.Succeed)
				{
					_E002(this.m__E002._Id + _E914._E000(1094) + num + _E914._E000(1105), this.m__E002._Id + _E914._E000(1094) + num + _E914._E000(1115), result.Value, _E003: false);
				}
			});
		}
		_bannerHeader.gameObject.SetActive(value: true);
		_bannerDescription.gameObject.SetActive(value: true);
	}

	private Sprite _E001(_E18C._E18D _E000)
	{
		string id = _E000.Id;
		if (id != null)
		{
			if (_E006 == null)
			{
				Dictionary<string, int> dictionary = new Dictionary<string, int>(2);
				dictionary.Add(_E914._E000(85878), 0);
				dictionary.Add(_E914._E000(60923), 1);
				_E006 = dictionary;
			}
			if (_E006.TryGetValue(id, out var value))
			{
				switch (value)
				{
				case 0:
					return _bigmapSprite;
				case 1:
					return _factoryImage;
				}
			}
		}
		return _defaultImage;
	}

	private void Update()
	{
		if (!(this.m__E003 + this.m__E004 > Time.time) && !this.m__E001 && this.m__E000.Count > 0)
		{
			this.m__E003 = Time.time;
			_E004(this.m__E000.ElementAt(_E005), _E001: false);
			_E004(this.m__E000.ElementAt(this._E000), _E001: true);
		}
	}

	private void _E002(string _E000, string _E001, Texture2D _E002, bool _E003)
	{
		this._E003(_E000, _E001, Sprite.Create(_E002, new Rect(0f, 0f, _E002.width, _E002.height), new Vector2(0.5f, 0.5f), 100f), _E003);
	}

	private void _E003(string _E000, string _E001, Sprite _E002, bool _E003)
	{
		MatchmakerBanner matchmakerBanner = Object.Instantiate(_bannerImageTemplate);
		(matchmakerBanner.transform as RectTransform)._E000(_bannerImagesPlaceholder);
		matchmakerBanner._E000(_E000, _E001, _E002);
		BannerPageToggle bannerPageToggle = Object.Instantiate(_bannerPageTemplate);
		KeyValuePair<MatchmakerBanner, BannerPageToggle> keyValuePair = new KeyValuePair<MatchmakerBanner, BannerPageToggle>(matchmakerBanner, bannerPageToggle);
		bannerPageToggle.transform.SetParent(_bannerPagesPlaceholder);
		bannerPageToggle._E000(_toggleGroup, matchmakerBanner, delegate(MatchmakerBanner matchmakerBanner2, bool flag)
		{
			if (!this.m__E001 && this.m__E000.ElementAt(_E005).Key != matchmakerBanner2)
			{
				_E004(this.m__E000.ElementAt(_E005), _E001: false);
			}
			_E004(keyValuePair, flag);
			if (flag)
			{
				this.m__E001 = true;
			}
		});
		_E004(keyValuePair, _E003);
		this.m__E000.Add(matchmakerBanner, bannerPageToggle);
	}

	private void _E004(KeyValuePair<MatchmakerBanner, BannerPageToggle> _E000, bool _E001)
	{
		MatchmakerBanner key = _E000.Key;
		BannerPageToggle value = _E000.Value;
		if (_E001)
		{
			_bannerHeader.text = key.BannerName._E000();
			_bannerDescription.text = key.BannerDescription._E000();
		}
		key._E001(_E001);
		value._E001(_E001);
	}
}
