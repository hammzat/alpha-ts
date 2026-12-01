using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace EFT.InventoryLogic;

public class Mod : _E284, _E24D
{
	[CompilerGenerated]
	private sealed class _E2C3
	{
		internal IEnumerable<Mod> _E000;

		internal Mod _E001;

		internal bool _E000(Weapon _E000)
		{
			return _E000._E004(_E001, this._E000);
		}
	}

	public int EffectiveDistance => GetTemplate<ModTemplate>().EffectiveDistance;

	public int Loudness => GetTemplate<ModTemplate>().Loudness;

	public int Accuracy => GetTemplate<ModTemplate>().Accuracy;

	public float Recoil => GetTemplate<ModTemplate>().Recoil;

	public float Ergonomics => GetTemplate<ModTemplate>().Ergonomics;

	public int Velocity => GetTemplate<ModTemplate>().Velocity;

	public bool RaidModdable => GetTemplate<ModTemplate>().RaidModdable;

	public bool ToolModdable => GetTemplate<ModTemplate>().ToolModdable;

	public override List<EItemInfoButton> GetItemInteractionButtons
	{
		get
		{
			List<EItemInfoButton> list = new List<EItemInfoButton>();
			list.Add(EItemInfoButton.Install);
			list.Add(EItemInfoButton.Unequip);
			list.Add(EItemInfoButton.Examine);
			list.Add(EItemInfoButton.Dispose);
			return list;
		}
	}

	public new ModTemplate Template => GetTemplate<ModTemplate>();

	public Mod(string _E000, ModTemplate _E001)
		: base(_E000, _E001)
	{
		Qualities.Add(new _E353(_E914._E000(14485))
		{
			Name = _E914._E000(14485),
			Base = () => RaidModdable ? 1 : 0,
			StringValue = () => (!RaidModdable) ? _E914._E000(14680)._E000().ToUpper() : _E914._E000(14676)._E000().ToUpper(),
			DisplayType = EQualityDisplayType.Compact
		});
		_E004(new _E353(_E914._E000(14464))
		{
			Name = _E914._E000(14464),
			Base = () => EffectiveDistance,
			StringValue = EffectiveDistance.ToString,
			DisplayType = EQualityDisplayType.Compact
		});
		_E004(new _E353(_E914._E000(14710))
		{
			Name = _E914._E000(14710),
			Base = () => Loudness,
			StringValue = Loudness.ToString,
			DisplayType = EQualityDisplayType.Compact
		});
		_E004(new _E353(_E914._E000(14717))
		{
			Name = _E914._E000(14717),
			Base = () => Accuracy,
			StringValue = Accuracy.ToString,
			DisplayType = EQualityDisplayType.Compact,
			LabelVariations = EQualityLabelVariations.Colored
		});
		_E004(new _E354(_E914._E000(14692))
		{
			Name = _E914._E000(14692),
			Base = () => Recoil,
			LessIsGood = true,
			StringValue = Recoil.ToString,
			DisplayType = EQualityDisplayType.Compact,
			LabelVariations = EQualityLabelVariations.Colored
		});
		_E004(new _E353(_E914._E000(11643))
		{
			Name = _E914._E000(11643),
			Base = () => Ergonomics,
			StringValue = Ergonomics.ToString,
			DisplayType = EQualityDisplayType.Compact,
			LabelVariations = EQualityLabelVariations.Colored
		});
		_E004(new _E353(_E914._E000(14701))
		{
			Name = _E914._E000(14701),
			Base = () => Velocity,
			StringValue = Velocity.ToString,
			DisplayType = EQualityDisplayType.Compact,
			LabelVariations = EQualityLabelVariations.Colored
		});
	}

	public bool _E0C5(ref _E24E _E000)
	{
		_E284 obj = _E000.TargetContainer.ParentItem as _E284;
		Slot slot = _E000.TargetContainer as Slot;
		if (obj != null && slot != null && _E000.Status == EIngameStatus.Gameplay && (!RaidModdable || slot.Required))
		{
			return false;
		}
		return true;
	}

	public IEnumerable<Weapon> _E000(_E284[] _E000)
	{
		return _E001(_E000, _E000);
	}

	public IEnumerable<Weapon> _E001(_E284[] _E000, _E284[] _E001)
	{
		IEnumerable<Item> enumerable = _E347._E004(_E001).Concat(_E001);
		IEnumerable<Weapon> source = enumerable.OfType<Weapon>();
		IEnumerable<Mod> enumerable3;
		if (_E000 != _E001)
		{
			IEnumerable<Mod> enumerable2 = enumerable.Concat(_E000).Concat(_E347._E004(_E000)).OfType<Mod>();
			enumerable3 = enumerable2;
		}
		else
		{
			enumerable3 = enumerable.OfType<Mod>();
		}
		IEnumerable<Mod> enumerable4 = enumerable3;
		return source.Where((Weapon weapon) => weapon._E004(this, enumerable4));
	}

	[CompilerGenerated]
	private float _E002()
	{
		return RaidModdable ? 1 : 0;
	}

	[CompilerGenerated]
	private string _E003()
	{
		return (!RaidModdable) ? _E914._E000(14680)._E000().ToUpper() : _E914._E000(14676)._E000().ToUpper();
	}

	[CompilerGenerated]
	private float _E004()
	{
		return EffectiveDistance;
	}

	[CompilerGenerated]
	private new float _E005()
	{
		return Loudness;
	}

	[CompilerGenerated]
	private float _E006()
	{
		return Accuracy;
	}

	[CompilerGenerated]
	private float _E007()
	{
		return Recoil;
	}

	[CompilerGenerated]
	private float _E008()
	{
		return Ergonomics;
	}

	[CompilerGenerated]
	private float _E009()
	{
		return Velocity;
	}
}
