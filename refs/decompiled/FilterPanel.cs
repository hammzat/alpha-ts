using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Assets.Scripts.UGUI.Utilities;
using EFT.InventoryLogic;
using EFT.UGUI.DragAndDrop;
using UnityEngine;
using UnityEngine.EventSystems;

public class FilterPanel : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _E796
	{
		internal List<Type> _E000;

		internal int _E001;

		internal FilterPanel _E002;

		internal void _E000()
		{
			this._E002.CurrentFilter = this._E000;
			if (this._E002.m__E003 != null)
			{
				this._E002.m__E003();
			}
		}

		internal void _E001(PointerEventData _E000)
		{
			this._E002._tooltip._E000(this._E002.m__E000.Keys.ElementAt(this._E001).ToString()._E000(), _E000.position, 0.25f, this._E002._filterTabs[this._E001].Interactable);
		}

		internal void _E002(PointerEventData _E000)
		{
			this._E002._tooltip.Close();
		}
	}

	[CompilerGenerated]
	private sealed class _E797
	{
		internal Type _E000;

		internal bool _E000(ItemView _E000)
		{
			return _E003(_E000, this._E000);
		}
	}

	[SerializeField]
	private Tab[] _filterTabs;

	[SerializeField]
	private SimpleTooltip _tooltip;

	private readonly Dictionary<EItemType, List<Type>> m__E000 = new Dictionary<EItemType, List<Type>>
	{
		{
			EItemType.All,
			new List<Type> { typeof(object) }
		},
		{
			EItemType.Weapon,
			new List<Type> { typeof(Weapon) }
		},
		{
			EItemType.Magazine,
			new List<Type> { typeof(_E2B6) }
		},
		{
			EItemType.Ammo,
			new List<Type>
			{
				typeof(_E260),
				typeof(AmmoBox)
			}
		},
		{
			EItemType.Meds,
			new List<Type> { typeof(_E2BF) }
		},
		{
			EItemType.Food,
			new List<Type> { typeof(_E28D) }
		},
		{
			EItemType.Knife,
			new List<Type> { typeof(_E2AC) }
		},
		{
			EItemType.Mod,
			new List<Type> { typeof(Mod) }
		},
		{
			EItemType.Grenade,
			new List<Type> { typeof(_E31D) }
		},
		{
			EItemType.Barter,
			new List<Type> { typeof(_E26A) }
		},
		{
			EItemType.Rig,
			new List<Type> { typeof(_E31F) }
		},
		{
			EItemType.Goggles,
			new List<Type> { typeof(_E321) }
		},
		{
			EItemType.Container,
			new List<Type>
			{
				typeof(_E2D3),
				typeof(_E2D9)
			}
		},
		{
			EItemType.Armor,
			new List<Type> { typeof(_E2ED) }
		},
		{
			EItemType.Info,
			new List<Type> { typeof(_E301) }
		},
		{
			EItemType.Keys,
			new List<Type> { typeof(_E2AA) }
		},
		{
			EItemType.Special,
			new List<Type> { typeof(_E2DB) }
		}
	};

	private _E80D m__E001;

	private readonly List<ItemView> m__E002 = new List<ItemView>();

	private Action m__E003;

	[CompilerGenerated]
	private List<Type> m__E004;

	[CompilerGenerated]
	private static Action m__E005;

	public List<Type> CurrentFilter
	{
		[CompilerGenerated]
		get
		{
			return this.m__E004;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E004 = value;
		}
	}

	public event Action _E000
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			this.m__E003 = (Action)Delegate.Combine(this.m__E003, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			this.m__E003 = (Action)Delegate.Remove(this.m__E003, value);
		}
	}

	private void Awake()
	{
		this.m__E001 = new _E80D(_filterTabs, _filterTabs[0], _E002: false);
		for (int i = 0; i < this.m__E000.Values.Count; i++)
		{
			int num = i;
			List<Type> currentFilter = this.m__E000.Values.ElementAt(num);
			this.m__E001._E000((Action)delegate
			{
				CurrentFilter = currentFilter;
				if (this.m__E003 != null)
				{
					this.m__E003();
				}
			}, (Action)delegate
			{
			}, _filterTabs[num]);
			if (_filterTabs.Length != this.m__E000.Count || _tooltip == null)
			{
				Debug.LogError(_E914._E000(45417));
				continue;
			}
			HoverTrigger hoverTrigger = _filterTabs[num].gameObject.AddComponent<HoverTrigger>();
			hoverTrigger._E000 += delegate(PointerEventData _E000)
			{
				_tooltip._E000(this.m__E000.Keys.ElementAt(num).ToString()._E000(), _E000.position, 0.25f, _filterTabs[num].Interactable);
			};
			hoverTrigger._E001 += delegate
			{
				_tooltip.Close();
			};
		}
	}

	public void _E000()
	{
		if (this.m__E001 == null)
		{
			Awake();
		}
		this.m__E001._E002(_filterTabs[0]);
		_E005();
	}

	public void _E001(ItemView _E000)
	{
		this.m__E002.Add(_E000);
		_E005();
	}

	public void _E002(ItemView _E000)
	{
		this.m__E002.Remove(_E000);
		_E005();
	}

	private static bool _E003(ItemView _E000, Type _E001)
	{
		return _E000.Item.GetType().IsSubclassOf(_E001) || _E000.Item.GetType() == _E001;
	}

	private bool _E004(Type _E000)
	{
		return this.m__E002.Any((ItemView itemView) => _E003(itemView, _E000));
	}

	public void _E005()
	{
		for (int i = 1; i < this.m__E000.Values.Count; i++)
		{
			_filterTabs[i]._E2D0(this.m__E000.Values.ElementAt(i).Any(_E004));
		}
	}

	public void _E006()
	{
		this.m__E001._E004();
	}

	[CompilerGenerated]
	private static void _E007()
	{
	}
}
