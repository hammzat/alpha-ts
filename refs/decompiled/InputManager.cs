using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

public class InputManager : MonoBehaviour
{
	private class _E229
	{
		public class _E22A
		{
			public enum PressType
			{
				Press,
				Release,
				Continuous,
				DoubleClick
			}

			public EGameKey Modifier;

			public ECommand PressCommand;

			public ECommand ReleaseCommand;

			public bool BlockModifierWhileItWontBeReleased;

			public PressType Type;

			public bool Active;

			public float LastPressTime;

			public bool WaitingForDoubleClick;
		}

		public class _E22B
		{
			public EGameKey Modifier;

			public EAxes AxisCommand;
		}

		private readonly Dictionary<EGameKey, _E22A[]> m__E000 = new Dictionary<EGameKey, _E22A[]>
		{
			{
				EGameKey.Shoot,
				new _E22A[1]
				{
					new _E22A
					{
						PressCommand = ECommand.BeginShooting,
						ReleaseCommand = ECommand.EndShooting,
						Type = _E22A.PressType.Continuous
					}
				}
			},
			{
				EGameKey.Aim,
				new _E22A[4]
				{
					new _E22A
					{
						ReleaseCommand = ECommand.EndAlternativeShooting,
						Type = _E22A.PressType.Release
					},
					new _E22A
					{
						PressCommand = ECommand.BeginAlternativeShooting
					},
					new _E22A
					{
						Modifier = EGameKey.SpecialActionModifier,
						PressCommand = ECommand.ChangeScope
					},
					new _E22A
					{
						Modifier = EGameKey.LeftAlt,
						PressCommand = ECommand.ChangeScopeMagnification
					}
				}
			},
			{
				EGameKey.Next,
				new _E22A[3]
				{
					new _E22A
					{
						Modifier = EGameKey.ReloadWeapon,
						PressCommand = ECommand.NextMagazine
					},
					new _E22A
					{
						Modifier = EGameKey.Duck,
						PressCommand = ECommand.NextWalkPose,
						BlockModifierWhileItWontBeReleased = true
					},
					new _E22A
					{
						PressCommand = ECommand.ScrollNext
					}
				}
			},
			{
				EGameKey.Previous,
				new _E22A[3]
				{
					new _E22A
					{
						Modifier = EGameKey.ReloadWeapon,
						PressCommand = ECommand.PreviousMagazine
					},
					new _E22A
					{
						Modifier = EGameKey.Duck,
						PressCommand = ECommand.PreviousWalkPose,
						BlockModifierWhileItWontBeReleased = true
					},
					new _E22A
					{
						PressCommand = ECommand.ScrollPrevious
					}
				}
			},
			{
				EGameKey.Interact,
				new _E22A[2]
				{
					new _E22A
					{
						PressCommand = ECommand.BeginInteracting,
						ReleaseCommand = ECommand.EndInteracting,
						Type = _E22A.PressType.Continuous
					},
					new _E22A
					{
						Modifier = EGameKey.SpecialActionModifier,
						PressCommand = ECommand.BeginSpecialInteracting,
						ReleaseCommand = ECommand.EndSpecialInteracting,
						Type = _E22A.PressType.Continuous
					}
				}
			},
			{
				EGameKey.ThrowGrenade,
				new _E22A[2]
				{
					new _E22A
					{
						PressCommand = ECommand.ThrowGrenade
					},
					new _E22A
					{
						Modifier = EGameKey.SpecialActionModifier,
						PressCommand = ECommand.NextGrenadeStage
					}
				}
			},
			{
				EGameKey.ReloadWeapon,
				new _E22A[2]
				{
					new _E22A
					{
						ReleaseCommand = ECommand.ReloadWeapon,
						Type = _E22A.PressType.Release
					},
					new _E22A
					{
						PressCommand = ECommand.QuickReloadWeapon,
						Type = _E22A.PressType.DoubleClick
					}
				}
			},
			{
				EGameKey.ShootingMode,
				new _E22A[1]
				{
					new _E22A
					{
						PressCommand = ECommand.ChangeWeaponMode
					}
				}
			},
			{
				EGameKey.SprintAndBreath,
				new _E22A[1]
				{
					new _E22A
					{
						PressCommand = ECommand.BeginSprinting,
						ReleaseCommand = ECommand.EndSprinting,
						Type = _E22A.PressType.Continuous
					}
				}
			},
			{
				EGameKey.ExamineWeapon,
				new _E22A[1]
				{
					new _E22A
					{
						PressCommand = ECommand.ExamineWeapon
					}
				}
			},
			{
				EGameKey.Tactical,
				new _E22A[4]
				{
					new _E22A
					{
						PressCommand = ECommand.ToggleTacticalDevice
					},
					new _E22A
					{
						PressCommand = ECommand.NextTacticalDevice,
						Modifier = EGameKey.SpecialActionModifier
					},
					new _E22A
					{
						PressCommand = ECommand.CheckAmmo,
						Modifier = EGameKey.LeftAlt
					},
					new _E22A
					{
						PressCommand = ECommand.CheckChamber,
						Modifier = EGameKey.SprintAndBreath
					}
				}
			},
			{
				EGameKey.Walk,
				new _E22A[1]
				{
					new _E22A
					{
						PressCommand = ECommand.BeginWalk,
						ReleaseCommand = ECommand.EndWalk,
						Type = _E22A.PressType.Continuous
					}
				}
			},
			{
				EGameKey.ToggleLauncher,
				new _E22A[1]
				{
					new _E22A
					{
						PressCommand = ECommand.ToggleLauncher
					}
				}
			},
			{
				EGameKey.ToggleGoggles,
				new _E22A[1]
				{
					new _E22A
					{
						PressCommand = ECommand.ToggleGoggles
					}
				}
			},
			{
				EGameKey.WatchTime,
				new _E22A[1]
				{
					new _E22A
					{
						PressCommand = ECommand.WatchTime
					}
				}
			},
			{
				EGameKey.Inventory,
				new _E22A[1]
				{
					new _E22A
					{
						PressCommand = ECommand.ToggleInventory
					}
				}
			},
			{
				EGameKey.Knife,
				new _E22A[2]
				{
					new _E22A
					{
						PressCommand = ECommand.SelectKnife
					},
					new _E22A
					{
						PressCommand = ECommand.QuickKnifeKick,
						Type = _E22A.PressType.DoubleClick
					}
				}
			},
			{
				EGameKey.Jump,
				new _E22A[1]
				{
					new _E22A
					{
						PressCommand = ECommand.Jump
					}
				}
			},
			{
				EGameKey.Nidnod,
				new _E22A[1]
				{
					new _E22A
					{
						Type = _E22A.PressType.Release,
						ReleaseCommand = ECommand.ResetLookDirection
					}
				}
			},
			{
				EGameKey.PrimaryWeaponFirst,
				new _E22A[1]
				{
					new _E22A
					{
						PressCommand = ECommand.SelectFirstPrimaryWeapon
					}
				}
			},
			{
				EGameKey.PrimaryWeaponSecond,
				new _E22A[1]
				{
					new _E22A
					{
						PressCommand = ECommand.SelectSecondPrimaryWeapon
					}
				}
			},
			{
				EGameKey.SecondaryWeapon,
				new _E22A[1]
				{
					new _E22A
					{
						PressCommand = ECommand.SelectSecondaryWeapon
					}
				}
			},
			{
				EGameKey.ChangePointOfView,
				new _E22A[1]
				{
					new _E22A
					{
						PressCommand = ECommand.ChangePointOfView
					}
				}
			},
			{
				EGameKey.Escape,
				new _E22A[1]
				{
					new _E22A
					{
						PressCommand = ECommand.Escape
					}
				}
			},
			{
				EGameKey.Duck,
				new _E22A[1]
				{
					new _E22A
					{
						PressCommand = ECommand.StartDuck,
						ReleaseCommand = ECommand.EndDuck,
						Type = _E22A.PressType.Continuous
					}
				}
			},
			{
				EGameKey.Prone,
				new _E22A[1]
				{
					new _E22A
					{
						PressCommand = ECommand.ToggleProne
					}
				}
			},
			{
				EGameKey.Slot4,
				new _E22A[1]
				{
					new _E22A
					{
						PressCommand = ECommand.SelectFastSlot4
					}
				}
			},
			{
				EGameKey.Slot5,
				new _E22A[1]
				{
					new _E22A
					{
						PressCommand = ECommand.SelectFastSlot5
					}
				}
			},
			{
				EGameKey.Slot6,
				new _E22A[1]
				{
					new _E22A
					{
						PressCommand = ECommand.SelectFastSlot6
					}
				}
			},
			{
				EGameKey.Slot7,
				new _E22A[1]
				{
					new _E22A
					{
						PressCommand = ECommand.SelectFastSlot7
					}
				}
			},
			{
				EGameKey.Slot8,
				new _E22A[1]
				{
					new _E22A
					{
						PressCommand = ECommand.SelectFastSlot8
					}
				}
			},
			{
				EGameKey.Slot9,
				new _E22A[1]
				{
					new _E22A
					{
						PressCommand = ECommand.SelectFastSlot9
					}
				}
			},
			{
				EGameKey.Slot0,
				new _E22A[1]
				{
					new _E22A
					{
						PressCommand = ECommand.SelectFastSlot0
					}
				}
			},
			{
				EGameKey.LeanLockLeft,
				new _E22A[1]
				{
					new _E22A
					{
						PressCommand = ECommand.LeanLeft,
						ReleaseCommand = ECommand.EndLeanLeft,
						Type = _E22A.PressType.Continuous
					}
				}
			},
			{
				EGameKey.LeanLockRight,
				new _E22A[1]
				{
					new _E22A
					{
						PressCommand = ECommand.LeanRight,
						ReleaseCommand = ECommand.EndLeanRight,
						Type = _E22A.PressType.Continuous
					}
				}
			},
			{
				EGameKey.Mumble,
				new _E22A[1]
				{
					new _E22A
					{
						PressCommand = ECommand.Mumble,
						Type = _E22A.PressType.Press
					}
				}
			}
		};

		private readonly Dictionary<EGameAxis, _E22B[]> m__E001 = new Dictionary<EGameAxis, _E22B[]>
		{
			{
				EGameAxis.MoveX,
				new _E22B[2]
				{
					new _E22B
					{
						Modifier = EGameKey.LeftAlt,
						AxisCommand = EAxes.LeanX
					},
					new _E22B
					{
						AxisCommand = EAxes.MoveX
					}
				}
			},
			{
				EGameAxis.MoveY,
				new _E22B[2]
				{
					new _E22B
					{
						Modifier = EGameKey.LeftAlt,
						AxisCommand = EAxes.LeanY
					},
					new _E22B
					{
						AxisCommand = EAxes.MoveY
					}
				}
			},
			{
				EGameAxis.LookX,
				new _E22B[2]
				{
					new _E22B
					{
						Modifier = EGameKey.Nidnod,
						AxisCommand = EAxes.LookX
					},
					new _E22B
					{
						AxisCommand = EAxes.TurnX
					}
				}
			},
			{
				EGameAxis.LookY,
				new _E22B[2]
				{
					new _E22B
					{
						Modifier = EGameKey.Nidnod,
						AxisCommand = EAxes.LookY
					},
					new _E22B
					{
						AxisCommand = EAxes.TurnY
					}
				}
			},
			{
				EGameAxis.LeanX,
				new _E22B[2]
				{
					new _E22B
					{
						AxisCommand = EAxes.LeanX
					},
					new _E22B
					{
						Modifier = EGameKey.LeftAlt,
						AxisCommand = EAxes.SideStep
					}
				}
			}
		};

		private readonly _E22A[][] m__E002;

		private readonly _E22B[][] m__E003;

		private readonly bool[] m__E004;

		public _E229()
		{
			EGameKey[] array = (EGameKey[])Enum.GetValues(typeof(EGameKey));
			this.m__E002 = new _E22A[array.Length][];
			for (int i = 0; i < array.Length; i++)
			{
				EGameKey key = array[i];
				this.m__E000.TryGetValue(key, out this.m__E002[i]);
			}
			EGameAxis[] array2 = (EGameAxis[])Enum.GetValues(typeof(EGameAxis));
			this.m__E003 = new _E22B[array2.Length][];
			for (int j = 0; j < array2.Length; j++)
			{
				EGameAxis key2 = array2[j];
				this.m__E001.TryGetValue(key2, out this.m__E003[j]);
			}
			this.m__E004 = new bool[array.Length];
		}

		public ECommand _E000(EGameKey _E000)
		{
			_E22A[] array = this.m__E002[(int)_E000];
			if (array != null)
			{
				foreach (_E22A obj in array)
				{
					if (obj.WaitingForDoubleClick)
					{
						return _E001(obj, array);
					}
				}
			}
			return ECommand.None;
		}

		private ECommand _E001(_E22A _E000, _E22A[] _E001)
		{
			if (Time.time - _E000.LastPressTime > EFTHardSettings.Instance.DoubleClickTime)
			{
				_E000.WaitingForDoubleClick = false;
				foreach (_E22A obj in _E001)
				{
					if (obj.Type == _E22A.PressType.Release && obj.Modifier == EGameKey.None)
					{
						return obj.ReleaseCommand;
					}
				}
			}
			return ECommand.None;
		}

		public ECommand _E002(IList<_E225> _E000, EGameKey _E001, bool _E002)
		{
			ECommand eCommand = ECommand.None;
			if (!_E002)
			{
				eCommand = _E003(_E001, eCommand);
				if (this.m__E004[(int)_E001])
				{
					this.m__E004[(int)_E001] = false;
					return ECommand.None;
				}
			}
			_E22A[] array = this.m__E002[(int)_E001];
			if (array == null)
			{
				return ECommand.None;
			}
			bool flag = false;
			foreach (_E22A obj in array)
			{
				if (obj.Modifier == EGameKey.None || (obj.Modifier != EGameKey.None && !_E000[(int)obj.Modifier]._E000()._E004()))
				{
					continue;
				}
				if (!_E002)
				{
					if (obj.Type == _E22A.PressType.Release || (obj.Type == _E22A.PressType.Continuous && obj.Active))
					{
						eCommand |= obj.ReleaseCommand;
						if (obj.BlockModifierWhileItWontBeReleased)
						{
							this.m__E004[(int)obj.Modifier] = true;
						}
					}
					obj.Active = false;
				}
				else if (obj.Type == _E22A.PressType.Continuous || obj.Type == _E22A.PressType.Press)
				{
					flag = true;
					if (obj.Type == _E22A.PressType.Continuous)
					{
						obj.Active = true;
					}
					eCommand |= obj.PressCommand;
					if (obj.BlockModifierWhileItWontBeReleased)
					{
						this.m__E004[(int)obj.Modifier] = true;
					}
				}
			}
			if (!flag)
			{
				bool flag2 = false;
				for (int j = 0; j < array.Length; j++)
				{
					if (array[j].Type == _E22A.PressType.DoubleClick)
					{
						flag2 = true;
						break;
					}
				}
				foreach (_E22A obj2 in array)
				{
					if (obj2.Modifier != EGameKey.None)
					{
						continue;
					}
					if (_E002 && (obj2.Type == _E22A.PressType.Continuous || obj2.Type == _E22A.PressType.Press))
					{
						if (obj2.Type == _E22A.PressType.Continuous)
						{
							obj2.Active = true;
						}
						eCommand |= obj2.PressCommand;
					}
					if (_E002)
					{
						continue;
					}
					if (obj2.Type == _E22A.PressType.Continuous && obj2.Active)
					{
						eCommand |= obj2.ReleaseCommand;
					}
					if (flag2 && obj2.Type == _E22A.PressType.DoubleClick)
					{
						if (obj2.WaitingForDoubleClick)
						{
							eCommand |= obj2.PressCommand;
							obj2.WaitingForDoubleClick = false;
						}
						else
						{
							obj2.LastPressTime = Time.time;
							obj2.WaitingForDoubleClick = true;
						}
					}
					else if (!flag2 && obj2.Type == _E22A.PressType.Release)
					{
						eCommand |= obj2.ReleaseCommand;
					}
					else
					{
						obj2.Active = false;
					}
				}
			}
			return eCommand;
		}

		private ECommand _E003(EGameKey _E000, ECommand _E001)
		{
			for (int i = 0; i < this.m__E002.Length; i++)
			{
				_E22A[] array = this.m__E002[i];
				if (array == null)
				{
					continue;
				}
				foreach (_E22A obj in array)
				{
					if (obj.Modifier == _E000 && obj.Type == _E22A.PressType.Continuous && obj.Active)
					{
						_E001 |= obj.ReleaseCommand;
						obj.Active = false;
					}
				}
			}
			return _E001;
		}

		public void _E004(IList<_E225> _E000, int _E001, _E227 _E002, IList<float> _E003)
		{
			_E22B[] array = this.m__E003[_E001];
			bool flag = false;
			foreach (_E22B obj in array)
			{
				if (obj.Modifier != EGameKey.None)
				{
					if (!flag && _E000[(int)obj.Modifier] != null && _E000[(int)obj.Modifier]._E000()._E004())
					{
						_E003[(int)obj.AxisCommand] = _E002._E000();
						flag = true;
					}
					else
					{
						_E003[(int)obj.AxisCommand] = 0f;
					}
				}
			}
			foreach (_E22B obj2 in array)
			{
				if (obj2.Modifier == EGameKey.None && !flag)
				{
					float num = _E002._E000();
					if (Mathf.Abs(_E003[(int)obj2.AxisCommand]) < Mathf.Abs(num))
					{
						_E003[(int)obj2.AxisCommand] = num;
					}
				}
			}
		}
	}

	private bool m__E000;

	private Texture2D m__E001;

	private Texture2D m__E002;

	public bool SuperSmooth;

	private bool m__E003;

	private readonly List<ECommand> m__E004 = new List<ECommand>(256);

	private readonly _E229 m__E005 = new _E229();

	public readonly float[] AxesList = new float[Enum.GetValues(typeof(EAxes)).Length];

	private static readonly _E225[] m__E006;

	private static readonly _E227[] m__E007;

	private static readonly ECommand[] m__E008;

	private ECursorResult _E009;

	[CompilerGenerated]
	private _E8E1 _E00A;

	[CompilerGenerated]
	private static Converter<GameSettings.InputSource, _E221> _E00B;

	[CompilerGenerated]
	private static Converter<GameSettings.AxisPair, _E226> _E00C;

	public _E8E1 TranslateDelegate
	{
		[CompilerGenerated]
		get
		{
			return _E00A;
		}
		[CompilerGenerated]
		set
		{
			_E00A = value;
		}
	}

	public List<ECommand> CommandsList => this.m__E004;

	public Vector2 LookAxes => new Vector2(AxesList[4], AxesList[5]);

	public Vector2 TurnAxes => new Vector2(AxesList[2], AxesList[3]);

	public Vector2 MoveAxes => new Vector2(AxesList[0], AxesList[1]);

	static InputManager()
	{
		InputManager.m__E006 = new _E225[Enum.GetValues(typeof(EGameKey)).Length];
		InputManager.m__E007 = new _E227[Enum.GetValues(typeof(EGameAxis)).Length];
		InputManager.m__E008 = (ECommand[])Enum.GetValues(typeof(ECommand));
	}

	public static InputManager _E000(IEnumerable<GameSettings.KeyGroup> _E000, IEnumerable<GameSettings.AxisGroup> _E001)
	{
		GameObject gameObject = new GameObject(_E914._E000(11174));
		return InputManager._E001(gameObject, _E000, _E001);
	}

	public static InputManager _E001(GameObject _E000, IEnumerable<GameSettings.KeyGroup> _E001, IEnumerable<GameSettings.AxisGroup> _E002)
	{
		InputManager inputManager = _E000.AddComponent<InputManager>();
		inputManager.Init(_E001, _E002);
		return inputManager;
	}

	private static _E222 _E002(GameSettings.InputSource _E000)
	{
		object result;
		if (_E000.isAxis)
		{
			_E222 obj = new _E223(_E000.axisName, _E000.positiveAxis, _E000.deadZone, _E000.sensitivity);
			result = obj;
		}
		else
		{
			result = new _E224(_E000.keyCode, _E000.sensitivity);
		}
		return (_E222)result;
	}

	public static void _E003(IEnumerable<GameSettings.KeyGroup> _E000, IEnumerable<GameSettings.AxisGroup> _E001)
	{
		if (_E000 != null)
		{
			Array.Clear(InputManager.m__E006, 0, InputManager.m__E006.Length);
			foreach (GameSettings.KeyGroup item in _E000)
			{
				InputManager.m__E006[(int)item.keyName] = new _E225(item.variants.ConvertAll(delegate(GameSettings.InputSource inputSource)
				{
					object result;
					if (inputSource.isAxis)
					{
						_E221 obj = new _E223(inputSource.axisName, inputSource.positiveAxis, inputSource.deadZone, inputSource.sensitivity);
						result = obj;
					}
					else
					{
						result = new _E224(inputSource.keyCode, inputSource.sensitivity);
					}
					return (_E221)result;
				}));
			}
		}
		if (_E001 == null)
		{
			return;
		}
		foreach (GameSettings.AxisGroup item2 in _E001)
		{
			InputManager.m__E007[(int)item2.axisName] = new _E227(item2.axisName, item2.pairs.ConvertAll((GameSettings.AxisPair axisPair) => new _E226
			{
				Positive = _E002(axisPair.positive),
				Negative = _E002(axisPair.negative)
			}), item2.isInverted, item2.gravity, item2.snapToZero);
		}
	}

	protected void Init(IEnumerable<GameSettings.KeyGroup> keyBindings, IEnumerable<GameSettings.AxisGroup> axisBindings)
	{
		_E003(keyBindings, axisBindings);
	}

	private void _E004(bool _E000, bool _E001 = false)
	{
		if (this.m__E000 != _E000 || _E001)
		{
			this.m__E000 = _E000;
			_E005(this.m__E000);
			CursorLockMode lockState = ((!this.m__E000) ? CursorLockMode.Locked : (GameSettings.Instance.Local.IsFullscreen ? CursorLockMode.Confined : CursorLockMode.None));
			Cursor.lockState = lockState;
			Cursor.visible = this.m__E000;
		}
	}

	private void _E005(bool _E000)
	{
		Texture2D texture2D = null;
		if (_E000)
		{
			if (this.m__E001 == null)
			{
				this.m__E001 = Resources.Load<Texture2D>(_E914._E000(11181));
			}
			texture2D = this.m__E001;
		}
		else
		{
			if (this.m__E002 == null)
			{
				this.m__E002 = Resources.Load<Texture2D>(_E914._E000(11161));
			}
			texture2D = this.m__E002;
		}
		_E77A._E002(texture2D);
	}

	private void _E006(ECommand _E000)
	{
		for (int i = 0; i < InputManager.m__E008.Length; i++)
		{
			if ((_E000 & InputManager.m__E008[i]) != ECommand.None)
			{
				this.m__E004.Add(_E000);
			}
		}
	}

	private void Start()
	{
		foreach (object value in Enum.GetValues(typeof(EAxes)))
		{
			AxesList[(int)value] = 0f;
		}
		bool flag = _E009 != ECursorResult.LockCursor;
		_E004(flag, _E001: true);
	}

	protected virtual void Update()
	{
		if (!this.m__E003)
		{
			this.m__E004.Clear();
		}
		for (int i = 0; i < InputManager.m__E006.Length; i++)
		{
			_E225 obj = InputManager.m__E006[i];
			if (obj != null)
			{
				EGameKey eGameKey = (EGameKey)i;
				obj.Update();
				switch (obj._E000())
				{
				case EPress.DownThenUp:
					_E006(this.m__E005._E002(InputManager.m__E006, eGameKey, _E002: true));
					_E006(this.m__E005._E002(InputManager.m__E006, eGameKey, _E002: false));
					break;
				case EPress.UpThenDown:
					_E006(this.m__E005._E002(InputManager.m__E006, eGameKey, _E002: false));
					_E006(this.m__E005._E002(InputManager.m__E006, eGameKey, _E002: true));
					break;
				case EPress.Down:
					_E006(this.m__E005._E002(InputManager.m__E006, eGameKey, _E002: true));
					break;
				case EPress.Up:
					_E006(this.m__E005._E002(InputManager.m__E006, eGameKey, _E002: false));
					break;
				}
				_E006(this.m__E005._E000(eGameKey));
			}
		}
		for (int j = 0; j < InputManager.m__E007.Length; j++)
		{
			InputManager.m__E007[j]?.Update();
		}
		for (int k = 0; k < AxesList.Length; k++)
		{
			AxesList[k] = 0f;
		}
		for (int l = 0; l < InputManager.m__E007.Length; l++)
		{
			_E227 obj2 = InputManager.m__E007[l];
			if (obj2 != null)
			{
				this.m__E005._E004(InputManager.m__E006, l, obj2, AxesList);
			}
		}
		bool flag = _E009 != ECursorResult.LockCursor;
		_E004(flag);
		if (SuperSmooth)
		{
			DispatchInput(new List<ECommand>(), AxesList);
		}
		this.m__E003 = true;
	}

	protected virtual void FixedUpdate()
	{
		if (!this.m__E003)
		{
			this.m__E004.Clear();
		}
		this.m__E003 = false;
		DispatchInput(CommandsList, AxesList);
	}

	protected virtual void DispatchInput(List<ECommand> commandsList, float[] axesList)
	{
		_E009 = ECursorResult.Ignore;
		if (TranslateDelegate != null)
		{
			float[] array = axesList;
			TranslateDelegate(commandsList, ref array, ref _E009);
		}
	}

	protected virtual void OnDestroy()
	{
		Resources.UnloadAsset(this.m__E001);
		this.m__E001 = null;
		Resources.UnloadAsset(this.m__E002);
		this.m__E002 = null;
	}

	[CompilerGenerated]
	private static _E221 _E007(GameSettings.InputSource _E000)
	{
		object result;
		if (_E000.isAxis)
		{
			_E221 obj = new _E223(_E000.axisName, _E000.positiveAxis, _E000.deadZone, _E000.sensitivity);
			result = obj;
		}
		else
		{
			result = new _E224(_E000.keyCode, _E000.sensitivity);
		}
		return (_E221)result;
	}

	[CompilerGenerated]
	private static _E226 _E008(GameSettings.AxisPair _E000)
	{
		return new _E226
		{
			Positive = _E002(_E000.positive),
			Negative = _E002(_E000.negative)
		};
	}
}
