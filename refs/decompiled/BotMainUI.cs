using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

public class BotMainUI : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _E769
	{
		internal _E103 _E000;

		internal bool _E000(BotGroupInfo _E000)
		{
			return _E000.Group == this._E000;
		}
	}

	[CompilerGenerated]
	private sealed class _E76A
	{
		internal BotOwner _E000;

		internal bool _E000(BotInfo _E000)
		{
			return _E000._E002(this._E000);
		}
	}

	private const string m__E000 = "UI/Bots/BotInfo";

	private const string m__E001 = "UI/Bots/BotGroupInfo";

	public GameObject MainScreen;

	private GameObject m__E002;

	private GameObject m__E003;

	private List<BotInfo> m__E004 = new List<BotInfo>();

	private List<BotGroupInfo> m__E005 = new List<BotGroupInfo>();

	private _E1FA _E006;

	private Player _E007;

	private bool _E008;

	private bool _E009;

	private bool _E00A;

	private _E207 _E00B;

	public Transform LayoutGroups;

	private void Start()
	{
		ClientApplication instance = _E049<ClientApplication>.Instance;
		if (instance != null)
		{
			_E00B = instance as _E207;
			if (_E00B != null)
			{
				this.m__E002 = Resources.Load(_E914._E000(47614)) as GameObject;
				this.m__E003 = Resources.Load(_E914._E000(47598)) as GameObject;
				instance._E000 += _E000;
			}
		}
		MainScreen.SetActive(_E008);
	}

	private void LateUpdate()
	{
		if (Input.GetKeyDown(KeyCode.F10))
		{
			_E00A = !_E00A;
		}
	}

	private void _E000()
	{
		_E001();
	}

	public void _E001()
	{
		if (_E00B.AllPlayers != null && _E00B.AllPlayers.Any())
		{
			_E007 = _E00B.AllPlayers[0];
			_E004();
			_E002();
			if (!_E009 && _E00B.AllPlayers != null && _E00B.AllPlayers.Any())
			{
				_E009 = true;
				_E006 = _E00B.BotsController.Spawner;
				_E006._E000 += _E005;
			}
		}
	}

	private void _E002()
	{
		_E1F4 botsController = _E00B.BotsController;
		Dictionary<BotZone, _E103> groups = botsController.Spawner.Groups;
		_E103 current;
		foreach (_E103 value in groups.Values)
		{
			current = value;
			if (!this.m__E005.Any((BotGroupInfo _E000) => _E000.Group == current))
			{
				_E003(current);
			}
		}
	}

	private void _E003(_E103 _E000)
	{
		BotGroupInfo component = Object.Instantiate(this.m__E003).GetComponent<BotGroupInfo>();
		component._E000(_E000);
		component.gameObject.transform.SetParent(LayoutGroups, worldPositionStays: false);
		this.m__E005.Add(component);
	}

	private void _E004()
	{
		BotOwner current;
		foreach (BotOwner bot in _E00B.BotsController.Bots)
		{
			current = bot;
			if (!this.m__E004.Any((BotInfo _E000) => _E000._E002(current)))
			{
				_E005(current);
			}
		}
	}

	private void _E005(BotOwner _E000)
	{
		BotInfo component = Object.Instantiate(this.m__E002).GetComponent<BotInfo>();
		component._E000(_E000, _E007);
		component.transform.SetParent(MainScreen.transform, worldPositionStays: false);
		this.m__E004.Add(component);
	}

	private void Update()
	{
		if (Input.GetKeyUp(KeyCode.F11))
		{
			_E008 = !_E008;
			MainScreen.SetActive(_E008);
		}
		if (!_E008)
		{
			return;
		}
		foreach (BotInfo item in this.m__E004)
		{
			item._E003(_E00A);
		}
		foreach (BotGroupInfo item2 in this.m__E005)
		{
			item2._E001();
		}
	}

	private void OnDestroy()
	{
		if (_E006 != null)
		{
			_E006._E000 += _E005;
		}
		BotInfo[] array = this.m__E004.ToArray();
		foreach (BotInfo botInfo in array)
		{
			Object.Destroy(botInfo.gameObject);
		}
		this.m__E004.Clear();
	}
}
