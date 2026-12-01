using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;
using UnityEngine.UI;

public class BattleStancePanel : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _E760
	{
		internal float _E000;

		internal bool _E000(BattleStance _E000)
		{
			return _E000.PoseFactor == this._E000;
		}
	}

	[CompilerGenerated]
	private sealed class _E761
	{
		internal int _E000;

		internal int _E001;

		internal bool _E002;

		internal BattleStancePanel _E003;

		internal void _E000()
		{
			_E003._E002(this._E000, _E001, _E002);
		}
	}

	[CompilerGenerated]
	private sealed class _E762
	{
		internal float _E000;

		internal float _E000(float _E000)
		{
			return Math.Abs(this._E000 - _E000);
		}
	}

	[SerializeField]
	private List<BattleStance> _battleStances;

	[SerializeField]
	private BattleStanceNotch _battleStanceNotchTemplate;

	[SerializeField]
	private BattleStanceNotch _finalNotch;

	[SerializeField]
	private RectTransform _notchesPlaceholder;

	[SerializeField]
	private Slider _stanceSlider;

	[SerializeField]
	private Slider _speedSlider;

	[SerializeField]
	private Image _sprintFillImage;

	[SerializeField]
	private Sprite _defaultFillSprite;

	[SerializeField]
	private Sprite _exhaustedFillSprite;

	private Player m__E000;

	private int m__E001;

	private Coroutine m__E002;

	private float m__E003;

	private readonly Dictionary<BattleStanceNotch, float> m__E004 = new Dictionary<BattleStanceNotch, float>();

	[CompilerGenerated]
	private static Func<BattleStance, float> m__E005;

	private void Awake()
	{
		_E001(1f);
		_E005(1f);
		this.m__E001 = 0;
		for (int i = 0; i < 20; i++)
		{
			BattleStanceNotch battleStanceNotch = UnityEngine.Object.Instantiate(_battleStanceNotchTemplate);
			battleStanceNotch._E000(_notchesPlaceholder);
			this.m__E004.Add(battleStanceNotch, 0.05f * (float)i);
		}
		this.m__E004.Add(_finalNotch, 1f);
	}

	private void Update()
	{
		if (!(this.m__E000 == null))
		{
			_sprintFillImage.fillAmount = this.m__E000.Physical.Sprinting.Current / 100f;
			_sprintFillImage.sprite = ((!(this.m__E000.Physical.Sprinting.Current < this.m__E000.Physical.Sprinting.Threshold)) ? _defaultFillSprite : _exhaustedFillSprite);
		}
	}

	public void _E000(Player _E000)
	{
		this.m__E000 = _E000;
		Player player = this.m__E000;
		player.OnPoseChangedEvent = (Action<float>)Delegate.Remove(player.OnPoseChangedEvent, new Action<float>(_E001));
		Player player2 = this.m__E000;
		player2.OnSpeedChangedEvent = (Action<float>)Delegate.Remove(player2.OnSpeedChangedEvent, new Action<float>(_E005));
		_E4FB movementContext = this.m__E000.MovementContext;
		movementContext.OnMaxSpeedChangedEvent = (Action<float, float>)Delegate.Remove(movementContext.OnMaxSpeedChangedEvent, new Action<float, float>(_E006));
		Player player3 = this.m__E000;
		player3.OnPoseChangedEvent = (Action<float>)Delegate.Combine(player3.OnPoseChangedEvent, new Action<float>(_E001));
		Player player4 = this.m__E000;
		player4.OnSpeedChangedEvent = (Action<float>)Delegate.Combine(player4.OnSpeedChangedEvent, new Action<float>(_E005));
		_E4FB movementContext2 = this.m__E000.MovementContext;
		movementContext2.OnMaxSpeedChangedEvent = (Action<float, float>)Delegate.Combine(movementContext2.OnMaxSpeedChangedEvent, new Action<float, float>(_E006));
		_E006(_E000.MovementContext.StateSpeedLimit, _E000.MovementContext.ClampedSpeed);
	}

	private void _E001(float _E000)
	{
		if (this.m__E003 == _E000)
		{
			return;
		}
		this.m__E003 = _E000;
		foreach (BattleStance battleStance2 in _battleStances)
		{
			battleStance2.StanceObject.SetActive(value: false);
		}
		float num = _E007(_battleStances.Select((BattleStance battleStance2) => battleStance2.PoseFactor), _E000);
		BattleStance battleStance = _battleStances.FirstOrDefault((BattleStance battleStance2) => battleStance2.PoseFactor == num);
		int num2 = _battleStances.IndexOf(battleStance);
		if (battleStance != null)
		{
			_E003();
			_E002(this.m__E001, num2, this.m__E001 < num2);
			_stanceSlider.value = num;
		}
		else
		{
			Debug.LogError(_E914._E000(47441) + _E000 + _E914._E000(47454));
		}
	}

	private void _E002(int _E000, int _E001, bool _E002)
	{
		if (_E000 != _E001)
		{
			_battleStances.ElementAt(_E000).StanceObject.SetActive(value: false);
			_E000 += (_E002 ? 1 : (-1));
			_battleStances.ElementAt(_E000).StanceObject.SetActive(value: true);
			this.m__E002 = StartCoroutine(_E004(0.002f, delegate
			{
				this._E002(_E000, _E001, _E002);
			}));
			return;
		}
		foreach (BattleStance battleStance in _battleStances)
		{
			battleStance.StanceObject.SetActive(value: false);
		}
		_E003();
		_battleStances.ElementAt(_E000).StanceObject.SetActive(value: true);
		this.m__E001 = _E001;
	}

	private void _E003()
	{
		if (this.m__E002 != null)
		{
			StopCoroutine(this.m__E002);
			this.m__E002 = null;
		}
	}

	private IEnumerator _E004(float _E000, Action _E001)
	{
		yield return new WaitForSeconds(_E000);
		_E001();
	}

	private void _E005(float _E000)
	{
		_speedSlider.value = _E000;
	}

	private void _E006(float _E000, float _E001)
	{
		foreach (KeyValuePair<BattleStanceNotch, float> item in this.m__E004)
		{
			item.Key._E001(Math.Round(item.Value - _E000, 2) <= (double)Mathf.Epsilon);
		}
		_E005(_E001);
	}

	private static float _E007(IEnumerable<float> _E000, float _E001)
	{
		return _E000.OrderBy((float num) => Math.Abs(_E001 - num)).FirstOrDefault();
	}

	public void _E008()
	{
	}

	[CompilerGenerated]
	private static float _E009(BattleStance _E000)
	{
		return _E000.PoseFactor;
	}
}
