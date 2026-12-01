using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UGUI;
using RootMotion.FinalIK;
using UnityEngine;

namespace EFT;

internal sealed class GamePlayerOwner : PlayerOwner
{
	[CompilerGenerated]
	private sealed class _E713
	{
		internal GamePlayerOwner _E000;

		internal void _E000()
		{
			this._E000.m__E004._E001();
		}

		internal void _E001()
		{
			this._E000.m__E003._E002();
		}

		internal void _E002(float _E000)
		{
			this._E000.m__E003._E004();
		}

		internal void _E003(float _E000)
		{
			this._E000.m__E003._E004();
		}

		internal void _E004(float _E000, float _E001)
		{
			this._E000.m__E003._E004();
		}

		internal void _E005(bool _E000)
		{
			this._E000.m__E003._E005(_E000);
		}

		internal void _E006(EBodyPart _E000, float _E001, _E45F.EDamageType _E002, List<_E476> _E003)
		{
			this._E000.m__E003._E003();
		}
	}

	[CompilerGenerated]
	private sealed class _E714
	{
		internal Action _E000;

		internal GamePlayerOwner _E001;

		internal void _E000(string _E000)
		{
			_E001.m__E001.Close();
			_E001.Player._E069();
			_E6C3._E009();
			_E001.m__E003._E2B7();
			this._E000();
		}
	}

	[CompilerGenerated]
	private sealed class _E715
	{
		internal LootableContainer _E000;

		internal Action _E001;

		internal GamePlayerOwner _E002;

		internal void _E000(string _E000)
		{
			if (!string.IsNullOrEmpty(_E000))
			{
				Debug.LogError(_E000);
				return;
			}
			_E002.Player._E06A(_E000: true);
			_E002._E005(delegate
			{
				_E002.Player._E06A(_E000: false);
				this._E001();
			}, _E002.Player.HealthController, _E002.Player.Profile, _E002.Player._E003, new _E284[1] { (_E284)this._E000.ItemOwner.RootItem }, InventoryScreen.EInventoryTab.Gear);
		}

		internal void _E001()
		{
			_E002.Player._E06A(_E000: false);
			this._E001();
		}
	}

	[CompilerGenerated]
	private sealed class _E716
	{
		internal LootItem _E000;

		internal Item _E001;

		internal _E35E _E002;

		internal GamePlayerOwner _E003;

		internal void _E000()
		{
			this._E003.Player._E11B(this._E000.ItemOwner, delegate(string _E000)
			{
				if (!string.IsNullOrEmpty(_E000))
				{
					Debug.LogError(_E000);
				}
				else
				{
					this._E003.Player._E06A(_E000: true);
					this._E003._E005(delegate
					{
						this._E003.Player._E06A(_E000: false);
					}, this._E003.Player.HealthController, this._E003.Player.Profile, this._E003.Player._E003, new _E284[1] { (_E284)this._E000.ItemOwner.RootItem }, InventoryScreen.EInventoryTab.Gear);
					this._E003.Player.StatisticsManager._E21D(this._E001);
				}
			});
		}

		internal void _E001()
		{
			this._E003.Player.CurrentState._E1F7(_E000: true, delegate
			{
				this._E003.Player._E003._E000(this._E000, this._E002, _E002: false, delegate(string _E000)
				{
					if (string.IsNullOrEmpty(_E000))
					{
						this._E003.Player._E069();
					}
					this._E003.Player.CurrentState._E1F7(_E000: false, null);
				});
			});
		}

		internal void _E002()
		{
			this._E003.Player.CurrentState._E1F7(_E000: true, delegate
			{
				this._E003.Player._E003._E0D5(this._E001, _E914._E000(42134), this._E001.TemplateId, delegate(string _E000)
				{
					if (string.IsNullOrEmpty(_E000))
					{
						this._E003.Player._E069();
					}
					Debug.Log(_E914._E000(42142) + this._E001.Name._E000());
					this._E003.Player.CurrentState._E1F8(_E000: false, null);
				});
			});
		}

		internal void _E003(string _E000)
		{
			if (!string.IsNullOrEmpty(_E000))
			{
				Debug.LogError(_E000);
				return;
			}
			this._E003.Player._E06A(_E000: true);
			this._E003._E005(delegate
			{
				this._E003.Player._E06A(_E000: false);
			}, this._E003.Player.HealthController, this._E003.Player.Profile, this._E003.Player._E003, new _E284[1] { (_E284)this._E000.ItemOwner.RootItem }, InventoryScreen.EInventoryTab.Gear);
			this._E003.Player.StatisticsManager._E21D(this._E001);
		}

		internal void _E004()
		{
			this._E003.Player._E003._E000(this._E000, this._E002, _E002: false, delegate(string _E000)
			{
				if (string.IsNullOrEmpty(_E000))
				{
					this._E003.Player._E069();
				}
				this._E003.Player.CurrentState._E1F7(_E000: false, null);
			});
		}

		internal void _E005()
		{
			this._E003.Player._E003._E0D5(this._E001, _E914._E000(42134), this._E001.TemplateId, delegate(string _E000)
			{
				if (string.IsNullOrEmpty(_E000))
				{
					this._E003.Player._E069();
				}
				Debug.Log(_E914._E000(42142) + this._E001.Name._E000());
				this._E003.Player.CurrentState._E1F8(_E000: false, null);
			});
		}

		internal void _E006()
		{
			this._E003.Player._E06A(_E000: false);
		}

		internal void _E007(string _E000)
		{
			if (string.IsNullOrEmpty(_E000))
			{
				this._E003.Player._E069();
			}
			this._E003.Player.CurrentState._E1F7(_E000: false, null);
		}

		internal void _E008(string _E000)
		{
			if (string.IsNullOrEmpty(_E000))
			{
				this._E003.Player._E069();
			}
			Debug.Log(_E914._E000(42142) + this._E001.Name._E000());
			this._E003.Player.CurrentState._E1F8(_E000: false, null);
		}
	}

	[CompilerGenerated]
	private sealed class _E717
	{
		internal WorldInteractiveObject _E000;

		internal GamePlayerOwner _E001;

		internal void _E000()
		{
			this._E001.Player._E118(this._E000, EInteractionType.Unlock);
		}

		internal void _E001()
		{
			this._E001.Player._E118(this._E000, EInteractionType.Open);
			LootableContainer lootableContainer = this._E000 as LootableContainer;
			if (lootableContainer != null)
			{
				this._E001.Player._E06E(this._E001._E006);
			}
		}

		internal void _E002()
		{
			this._E001.Player._E118(this._E000, EInteractionType.Close);
		}
	}

	[CompilerGenerated]
	private sealed class _E718
	{
		internal Door _E000;

		internal GamePlayerOwner _E001;

		internal void _E000()
		{
			this._E001.Player._E118(this._E000, EInteractionType.Breach);
		}

		internal void _E001()
		{
			this._E001.Player._E118(this._E000, EInteractionType.Breach);
		}

		internal void _E002()
		{
			this._E001.Player._E118(this._E000, EInteractionType.Breach);
		}

		internal void _E003()
		{
			this._E001.Player._E118(this._E000, EInteractionType.Breach);
		}

		internal void _E004()
		{
			this._E001.Player._E118(this._E000, EInteractionType.Breach);
		}
	}

	[CompilerGenerated]
	private sealed class _E719
	{
		internal Item _E000;

		internal _E362 _E000(_E23C _E000)
		{
			return _E000._E002(this._E000);
		}
	}

	private new AmmoSelector m__E000;

	private new InventoryScreen m__E001;

	private MenuScreen m__E002;

	private BattleUiScreen m__E003;

	private TimerPanel m__E004;

	private _E49F m__E005;

	private new bool m__E006;

	private new Action m__E007;

	private Action m__E008;

	[CompilerGenerated]
	private _E447 m__E009;

	[CompilerGenerated]
	private static Action m__E00A;

	[CompilerGenerated]
	private static Func<_E362, bool> m__E00B;

	public _E447 AvailableInteractionState
	{
		[CompilerGenerated]
		get
		{
			return this.m__E009;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E009 = value;
		}
	}

	public new event Action _E000
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			this.m__E007 = (Action)Delegate.Combine(this.m__E007, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			this.m__E007 = (Action)Delegate.Remove(this.m__E007, value);
		}
	}

	public new event Action _E001
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			this.m__E008 = (Action)Delegate.Combine(this.m__E008, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			this.m__E008 = (Action)Delegate.Remove(this.m__E008, value);
		}
	}

	internal static GamePlayerOwner _E000(Player _E000, _E228 _E001, CommonUI _E002, PreloaderUI _E003, GameUI _E004)
	{
		GamePlayerOwner gamePlayerOwner = PlayerOwner._E001<GamePlayerOwner>(_E000, _E001);
		_E000.POM._E000();
		gamePlayerOwner.m__E001 = _E002.InventoryScreen;
		gamePlayerOwner.m__E002 = _E002.MenuScreen;
		gamePlayerOwner.m__E003 = _E004.BattleUiScreen;
		gamePlayerOwner.m__E004 = _E004.TimerPanel;
		gamePlayerOwner.m__E000 = _E004.AmmoSelector;
		gamePlayerOwner._children.Add(_E002.MenuScreen);
		gamePlayerOwner._children.Add(_E002.ReconnectionScreen);
		gamePlayerOwner._children.Add(_E002.InventoryScreen);
		gamePlayerOwner._children.Add(_E002.InventoryScreen._weaponModdingScreen);
		gamePlayerOwner._children.Add(_E002.SettingsScreen);
		gamePlayerOwner._children.Add(_E004.ExitScreen);
		gamePlayerOwner._children.Add(_E004.AmmoSelector);
		gamePlayerOwner._children.Add(_E003.Console);
		gamePlayerOwner._children.Add(_E004.BattleUiScreen.ActionPanel);
		((InputNode)_E002.InventoryScreen)._E000();
		_E000.OnTimeBeingWatched = (Action)Delegate.Combine(_E000.OnTimeBeingWatched, (Action)delegate
		{
			gamePlayerOwner.m__E004._E001();
		});
		_E000._E001 += delegate
		{
			gamePlayerOwner.m__E003._E002();
		};
		_E000.OnPoseChangedEvent = (Action<float>)Delegate.Combine(_E000.OnPoseChangedEvent, (Action<float>)delegate
		{
			gamePlayerOwner.m__E003._E004();
		});
		_E000.OnSpeedChangedEvent = (Action<float>)Delegate.Combine(_E000.OnSpeedChangedEvent, (Action<float>)delegate
		{
			gamePlayerOwner.m__E003._E004();
		});
		_E4FB movementContext = _E000.MovementContext;
		movementContext.OnMaxSpeedChangedEvent = (Action<float, float>)Delegate.Combine(movementContext.OnMaxSpeedChangedEvent, (Action<float, float>)delegate
		{
			gamePlayerOwner.m__E003._E004();
		});
		_E4E6 physical = _E000.Physical;
		physical.OnSprintStateChangedEvent = (Action<bool>)Delegate.Combine(physical.OnSprintStateChangedEvent, (Action<bool>)delegate(bool flag)
		{
			gamePlayerOwner.m__E003._E005(flag);
		});
		_E000.HealthController._E014 += delegate
		{
			gamePlayerOwner.m__E003._E003();
		};
		_E000._E003 += gamePlayerOwner._E007;
		_E000.HealthController._E019 += gamePlayerOwner._E002;
		_E000.Grounder.solver.quality = Grounding.Quality.Best;
		_E002.MenuScreen._E002(_E000: false);
		EnvironmentManager.PlayerCollider = _E000.GetComponent<Collider>();
		return gamePlayerOwner;
	}

	internal override void _E211()
	{
		if (this.m__E005 == null)
		{
			Debug.Log(this.m__E005);
		}
		if (this.m__E000 == null)
		{
			Debug.Log(this.m__E000);
		}
		this.m__E003._E000(base.Player.HealthController, base.Player._E003, base.Player._E003, base.Player.Profile, base.Player, this);
		base.Player.HealthController._E019 += delegate
		{
			foreach (UIInputNode item in _children.OfType<UIInputNode>())
			{
				if (item.gameObject.activeSelf)
				{
					item.Close();
				}
			}
			if (this.m__E002.gameObject.activeSelf)
			{
				this.m__E002._E007();
			}
			if (this.m__E000 != null)
			{
				this.m__E000._E004();
			}
			this.m__E003._E001();
		};
		base._E211();
	}

	internal override void _E212()
	{
		this.m__E003._E001();
		base._E212();
	}

	protected override void Update()
	{
		base.Player._E120();
	}

	protected override ETranslateResult TranslateCommand(ECommand command)
	{
		if (!base.Player.HealthController.IsAlive)
		{
			return ETranslateResult.BlockAll;
		}
		if (_E001(command))
		{
			return ETranslateResult.BlockAll;
		}
		if (_E003(command))
		{
			return ETranslateResult.BlockAll;
		}
		if (_E004(command))
		{
			return ETranslateResult.BlockAll;
		}
		base.TranslateCommand(command);
		return ETranslateResult.Ignore;
	}

	private bool _E001(ECommand _E000)
	{
		if (_E000 != ECommand.ToggleInventory || this.m__E002.isActiveAndEnabled)
		{
			return false;
		}
		_E005(delegate
		{
			base.Player._E06A(_E000: false);
		}, base.Player.HealthController, base.Player.Profile, base.Player._E003, new _E284[0], InventoryScreen.EInventoryTab.Unchanged);
		base.Player._E06A(_E000: true);
		return true;
	}

	private void _E002(_E494 _E000)
	{
		if (this.m__E001.gameObject.activeSelf)
		{
			this.m__E001._E000(null);
		}
	}

	private bool _E003(ECommand _E000)
	{
		if (_E000 == ECommand.Escape)
		{
			if (!this.m__E002.isActiveAndEnabled)
			{
				this.m__E003._E001();
				this.m__E002._E005(_E000: true);
				this.m__E002._E002(_E000: true);
				this.m__E002._E003(delegate
				{
					this.m__E002._E002(_E000: false);
					this.m__E003._E2B7();
				});
			}
			return true;
		}
		return false;
	}

	private bool _E004(ECommand _E000)
	{
		return false;
	}

	private void _E005(Action _E000, _E494 _E001, Profile _E002, _E32E _E003, _E284[] _E004, InventoryScreen.EInventoryTab _E005)
	{
		this.m__E003._E001();
		_E6C3._E008();
		this.m__E001._E009(delegate
		{
			this.m__E001.Close();
			base.Player._E069();
			_E6C3._E009();
			this.m__E003._E2B7();
			_E000();
		}, _E001, _E002, _E003, _E004, _E005, EIngameStatus.Gameplay, null);
	}

	private void _E006(LootableContainer _E000, Action _E001)
	{
		if (_E000.ItemOwner == null)
		{
			Debug.Log(_E000.name + _E914._E000(42040));
			return;
		}
		base.Player._E11B(_E000.ItemOwner, delegate(string text)
		{
			if (!string.IsNullOrEmpty(text))
			{
				Debug.LogError(text);
			}
			else
			{
				base.Player._E06A(_E000: true);
				_E005(delegate
				{
					base.Player._E06A(_E000: false);
					_E001();
				}, base.Player.HealthController, base.Player.Profile, base.Player._E003, new _E284[1] { (_E284)_E000.ItemOwner.RootItem }, InventoryScreen.EInventoryTab.Gear);
			}
		});
	}

	private void _E007(InteractableObject _E000)
	{
		if (base.Player.CurrentState.Name == EPlayerState.Loot)
		{
			return;
		}
		if (_E000 is LootItem)
		{
			LootItem lootItem = (LootItem)_E000;
			AvailableInteractionState = new _E448();
			Item rootItem = lootItem.ItemOwner.RootItem;
			_E35E obj = _E00A(rootItem);
			if (rootItem is _E2E3 || rootItem is _E2D3 || rootItem is _E343 || rootItem is _E2B2)
			{
				AvailableInteractionState.Actions.Add(new _E446
				{
					Name = _E914._E000(42030),
					TargetName = ((!base.Player._E003._E0D6(lootItem.ItemOwner.RootItem) && !(rootItem is _E343)) ? _E914._E000(42007)._E000() : lootItem.Name),
					Action = delegate
					{
						base.Player._E11B(lootItem.ItemOwner, delegate(string text)
						{
							if (!string.IsNullOrEmpty(text))
							{
								Debug.LogError(text);
							}
							else
							{
								base.Player._E06A(_E000: true);
								_E005(delegate
								{
									base.Player._E06A(_E000: false);
								}, base.Player.HealthController, base.Player.Profile, base.Player._E003, new _E284[1] { (_E284)lootItem.ItemOwner.RootItem }, InventoryScreen.EInventoryTab.Gear);
								base.Player.StatisticsManager._E21D(rootItem);
							}
						});
					}
				});
			}
			if (!(rootItem is _E343) && obj != null)
			{
				AvailableInteractionState.Actions.Add(new _E446
				{
					Name = _E914._E000(41986),
					TargetName = ((!base.Player._E003._E0D6(lootItem.ItemOwner.RootItem)) ? _E914._E000(42007)._E000() : lootItem.Name),
					Action = delegate
					{
						base.Player.CurrentState._E1F7(_E000: true, delegate
						{
							base.Player._E003._E000(lootItem, obj, _E002: false, delegate(string value)
							{
								if (string.IsNullOrEmpty(value))
								{
									base.Player._E069();
								}
								base.Player.CurrentState._E1F7(_E000: false, null);
							});
						});
					}
				});
			}
			if (!(rootItem is _E343) && !base.Player._E003._E0D6(rootItem))
			{
				AvailableInteractionState.Actions.Add(new _E446
				{
					Name = _E914._E000(39273),
					TargetName = _E914._E000(42007)._E000(),
					Action = delegate
					{
						base.Player.CurrentState._E1F7(_E000: true, delegate
						{
							base.Player._E003._E0D5(rootItem, _E914._E000(42134), rootItem.TemplateId, delegate(string value)
							{
								if (string.IsNullOrEmpty(value))
								{
									base.Player._E069();
								}
								Debug.Log(_E914._E000(42142) + rootItem.Name._E000());
								base.Player.CurrentState._E1F8(_E000: false, null);
							});
						});
					}
				});
			}
			AvailableInteractionState.Error = ((AvailableInteractionState.Actions.Count != 0) ? null : string.Format(_E914._E000(41989)._E000(), lootItem.Name._E000()));
		}
		else if (_E000 is WorldInteractiveObject)
		{
			WorldInteractiveObject worldInteractiveObject = (WorldInteractiveObject)_E000;
			if (worldInteractiveObject.DoorState == WorldInteractiveObject.EDoorState.Interacting)
			{
				AvailableInteractionState = null;
			}
			else
			{
				AvailableInteractionState = new _E449();
				if (worldInteractiveObject.DoorState == WorldInteractiveObject.EDoorState.Locked && (bool)worldInteractiveObject)
				{
					if (!string.IsNullOrEmpty(worldInteractiveObject.KeyId) && _E006(worldInteractiveObject))
					{
						AvailableInteractionState.Actions.Add(new _E446
						{
							Name = _E914._E000(42230),
							Action = delegate
							{
								base.Player._E118(worldInteractiveObject, EInteractionType.Unlock);
							},
							Disabled = !worldInteractiveObject.Operatable
						});
					}
					if (base._E007(worldInteractiveObject))
					{
						AvailableInteractionState.Actions.Add(new _E446
						{
							Name = _E914._E000(42239),
							Action = delegate
							{
							},
							Disabled = !worldInteractiveObject.Operatable
						});
					}
					AvailableInteractionState.Error = ((AvailableInteractionState.Actions.Count != 0) ? null : _E914._E000(42214)._E000());
				}
				else if (worldInteractiveObject.DoorState == WorldInteractiveObject.EDoorState.Shut)
				{
					AvailableInteractionState.Actions.Add(new _E446
					{
						Name = ((!(worldInteractiveObject is LootableContainer)) ? _E914._E000(42223) : _E914._E000(42030)),
						Action = delegate
						{
							base.Player._E118(worldInteractiveObject, EInteractionType.Open);
							LootableContainer lootableContainer = worldInteractiveObject as LootableContainer;
							if (lootableContainer != null)
							{
								base.Player._E06E(_E006);
							}
						},
						Disabled = !worldInteractiveObject.Operatable
					});
				}
				else if (worldInteractiveObject.DoorState == WorldInteractiveObject.EDoorState.Open)
				{
					AvailableInteractionState.Actions.Add(new _E446
					{
						Name = _E914._E000(42198),
						Action = delegate
						{
							base.Player._E118(worldInteractiveObject, EInteractionType.Close);
						},
						Disabled = !worldInteractiveObject.Operatable
					});
				}
				if (worldInteractiveObject is Door)
				{
					Door door = (Door)worldInteractiveObject;
					if (door.DoorState == WorldInteractiveObject.EDoorState.Locked || door.DoorState == WorldInteractiveObject.EDoorState.Shut)
					{
						AvailableInteractionState.Actions.Add(new _E446
						{
							Name = _E914._E000(42204),
							Action = delegate
							{
								base.Player._E118(door, EInteractionType.Breach);
							}
						});
						AvailableInteractionState.Actions.Add(new _E446
						{
							Name = _E914._E000(42181),
							Action = delegate
							{
								base.Player._E118(door, EInteractionType.Breach);
							},
							Disabled = true
						});
						AvailableInteractionState.Actions.Add(new _E446
						{
							Name = _E914._E000(42160),
							Action = delegate
							{
								base.Player._E118(door, EInteractionType.Breach);
							},
							Disabled = true
						});
						AvailableInteractionState.Actions.Add(new _E446
						{
							Name = _E914._E000(42146),
							Action = delegate
							{
								base.Player._E118(door, EInteractionType.Breach);
							},
							Disabled = true
						});
						AvailableInteractionState.Actions.Add(new _E446
						{
							Name = _E914._E000(42158),
							Action = delegate
							{
								base.Player._E118(door, EInteractionType.Breach);
							},
							Disabled = true
						});
					}
				}
			}
		}
		else
		{
			AvailableInteractionState = null;
		}
		if (AvailableInteractionState != null)
		{
			AvailableInteractionState._E000();
		}
		if (this.m__E008 != null)
		{
			this.m__E008();
		}
	}

	private void _E008()
	{
		AvailableInteractionState = null;
		if (this.m__E008 != null)
		{
			this.m__E008();
		}
	}

	private _E362 _E009(Item _E000)
	{
		return (from obj in base.Player._E003.Inventory.Equipment._E000(_E000)
			select obj._E002(_E000)).FirstOrDefault((_E362 obj) => obj != null);
	}

	private _E35E _E00A(Item _E000)
	{
		return (_E35E)(((object)_E347._E001(base.Player._E003, _E000)) ?? ((object)_E009(_E000)));
	}

	protected override void SetHandsController(_E49F controller)
	{
		base.SetHandsController(controller);
		this.m__E005 = controller;
		base.Player._E06A(this.m__E001.isActiveAndEnabled);
	}

	protected override void SetHandsController(_E4A0 grenadeController)
	{
		base.SetHandsController(grenadeController);
		base.Player._E06A(this.m__E001.isActiveAndEnabled);
	}

	protected override void SetHandsController(_E49E controller)
	{
		base.SetHandsController(controller);
		this.m__E005 = null;
	}

	protected override void ResetHands()
	{
		this.m__E005 = null;
	}

	[CompilerGenerated]
	private void _E00B(_E494 _E000)
	{
		foreach (UIInputNode item in _children.OfType<UIInputNode>())
		{
			if (item.gameObject.activeSelf)
			{
				item.Close();
			}
		}
		if (this.m__E002.gameObject.activeSelf)
		{
			this.m__E002._E007();
		}
		if (this.m__E000 != null)
		{
			this.m__E000._E004();
		}
		this.m__E003._E001();
	}

	[CompilerGenerated]
	private void _E00C()
	{
		base.Player._E06A(_E000: false);
	}

	[CompilerGenerated]
	private void _E00D()
	{
		this.m__E002._E002(_E000: false);
		this.m__E003._E2B7();
	}

	[CompilerGenerated]
	private static void _E00E()
	{
	}

	[CompilerGenerated]
	private static bool _E00F(_E362 _E000)
	{
		return _E000 != null;
	}
}
