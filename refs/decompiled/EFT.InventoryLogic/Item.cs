using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using JsonType;
using UnityEngine;

namespace EFT.InventoryLogic;

[Serializable]
public class Item
{
	[CompilerGenerated]
	private sealed class _E29F<_E000> where _E000 : _E34C
	{
		internal string _E000;
	}

	[CompilerGenerated]
	private sealed class _E2A0<_E000> where _E000 : _E34C
	{
		internal _E000 _E000;

		internal _E29F<_E000> _E001;

		internal float _E000()
		{
			return this._E000.value;
		}

		internal string _E001()
		{
			return Mathf.Abs(this._E000.value) + this._E001._E000;
		}
	}

	[CompilerGenerated]
	private sealed class _E2A1
	{
		internal string _E000;

		internal bool _E000(KeyValuePair<string, string> _E000)
		{
			return this._E000 == _E000.Key;
		}
	}

	[_E25E]
	[DefaultValue(1)]
	public int StackObjectsCount;

	public bool UnlimitedCount;

	public readonly string Id;

	public _E35E Parent;

	private readonly ItemTemplate _template;

	public List<_E353> Qualities = new List<_E353>();

	public string Name => _template._id + _E914._E000(1105);

	public string ShortName => _template.ShortNameLocalizationKey;

	public string Description => _template._id + _E914._E000(1115);

	public float Weight => _template.Weight;

	public bool ExaminedByDefault => _template.ExaminedByDefault;

	public float ExamineTime => _template.ExamineTime;

	public TaxonomyColor BackgroundColor => _template.BackgroundColor;

	public int Width => _template.Width;

	public int Height => _template.Height;

	public int StackMaxSize => _template.StackMaxSize;

	public string ItemSound => _template.ItemSound;

	public ResourceKey Prefab => _template.Prefab;

	public bool NotShownInSlot => _template.NotShownInSlot;

	public int LootExperience => _template.LootExperience;

	public bool HideEntrails => _template.HideEntrails;

	public int ExamineExperience => _template.ExamineExperience;

	public int RepairCost => _template.RepairCost;

	public int RepairSpeed => _template.RepairSpeed;

	public ItemTemplate Template => _template;

	public string TemplateId => _template._id;

	public float GetTotalWeight => (!(this is IContainerCollection)) ? Weight : (_E347._E004(new IContainerCollection[1] { (IContainerCollection)this }).Sum((Item _E000) => _E000.Weight * (float)_E000.StackObjectsCount) + Weight);

	public string GetTruncatedWeight => string.Format(_E914._E000(11560), GetTotalWeight);

	public virtual List<EItemInfoButton> GetItemInteractionButtons
	{
		get
		{
			List<EItemInfoButton> list = new List<EItemInfoButton>();
			list.Add(EItemInfoButton.Examine);
			list.Add(EItemInfoButton.Dispose);
			return list;
		}
	}

	public Item(string _E000, ItemTemplate _E001)
	{
		_template = _E001;
		Id = _E000;
		StackObjectsCount = _E001.StackObjectsCount;
	}

	public void _E000()
	{
		Parent._E000()._E0FC(new _E33B(this, Parent.Container));
		if (Parent.Container != null && Parent.Container.ParentItem != null)
		{
			Parent.Container.ParentItem._E000();
		}
	}

	protected T GetTemplate<T>() where T : ItemTemplate
	{
		return (T)_template;
	}

	public override string ToString()
	{
		return _E914._E000(11581) + Name._E000() + _E914._E000(11559) + Id + _E914._E000(7275);
	}

	public bool _E001(Item _E000)
	{
		return Template == _E000.Template;
	}

	public virtual void _E0CD()
	{
		foreach (_E353 quality in Qualities)
		{
			quality.Update();
		}
	}

	public Dictionary<string, _E000> _E002<_E000>(Dictionary<string, _E000> _E000) where _E000 : _E34C
	{
		Dictionary<string, _E000> dictionary = new Dictionary<string, _E000>();
		for (int i = 0; i < _E000.Values.Count; i++)
		{
			_E000 value = _E000.Values.ElementAt(i);
			string key = _E000.Keys.ElementAt(i);
			if (value.value != 0f)
			{
				dictionary.Add(key, value);
			}
		}
		return dictionary;
	}

	public void _E003<_E000>(Dictionary<string, _E000> _E000, EQualityDisplayType _E001, EQualityLabelVariations _E002, string _E003 = "") where _E000 : _E34C
	{
		Dictionary<string, _E000> dictionary = this._E002(_E000);
		for (int i = 0; i < dictionary.Count; i++)
		{
			_E000 val = dictionary.Values.ElementAt(i);
			string text = dictionary.Keys.ElementAt(i);
			_E353 obj = new _E353(text);
			obj.Name = text;
			obj.Base = () => val.value;
			obj.StringValue = () => Mathf.Abs(val.value) + _E003;
			obj.DisplayType = _E001;
			obj.LabelVariations = _E002;
			_E353 item = obj;
			Qualities.Add(item);
		}
	}

	public void _E004(_E353 _E000)
	{
		if (_E000.Base() != 0f)
		{
			Qualities.Add(_E000);
		}
	}

	public IEnumerable<Item> _E005()
	{
		List<Item> list = new List<Item>();
		_E007(this, list, (Item _E000, IContainer _E001) => !_E000.HideEntrails);
		return list;
	}

	public IEnumerable<Item> _E006(Func<Item, IContainer, bool> _E000)
	{
		List<Item> list = new List<Item>();
		_E007(this, list, _E000);
		return list;
	}

	public static void _E007(Item _E000, List<Item> _E001, Func<Item, IContainer, bool> _E002)
	{
		_E001.Add(_E000);
		if (!(_E000 is IContainerCollection))
		{
			return;
		}
		foreach (IContainer container in ((IContainerCollection)_E000).Containers)
		{
			if (!_E002(_E000, container))
			{
				continue;
			}
			foreach (Item item in container.Items)
			{
				_E007(item, _E001, _E002);
			}
		}
	}

	public void _E008(Dictionary<string, _E1A5> _E000, EQualityDisplayType _E001)
	{
		Dictionary<string, _E1A5> dictionary = _E002(_E000);
		for (int i = 0; i < dictionary.Count; i++)
		{
			string text = dictionary.Keys.ElementAt(i);
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
			dictionary2.Add(_E914._E000(11542), _E914._E000(11548));
			dictionary2.Add(_E914._E000(11762), _E914._E000(11769));
			dictionary2.Add(_E914._E000(11752), _E914._E000(11731));
			dictionary2.Add(_E914._E000(11742), _E914._E000(11716));
			dictionary2.Add(_E914._E000(11706), _E914._E000(11687));
			dictionary2.Add(_E914._E000(11668), _E914._E000(11648));
			Dictionary<string, string> source = dictionary2;
			using IEnumerator<KeyValuePair<string, string>> enumerator = source.Where((KeyValuePair<string, string> keyValuePair) => text == keyValuePair.Key).GetEnumerator();
			if (enumerator.MoveNext())
			{
				KeyValuePair<string, string> current = enumerator.Current;
				Qualities.Add(new _E353(text)
				{
					Name = current.Value,
					DisplayType = _E001
				});
			}
		}
	}

	[CompilerGenerated]
	private static float _E009(Item _E000)
	{
		return _E000.Weight * (float)_E000.StackObjectsCount;
	}

	[CompilerGenerated]
	private static bool _E00A(Item _E000, IContainer _E001)
	{
		return !_E000.HideEntrails;
	}
}
