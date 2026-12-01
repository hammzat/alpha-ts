using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace EFT;

internal sealed class ObservedGrenadeController : NetworkPlayer.NetworkGrenadeController, ObservedPlayer._E727
{
	private class _E722 : _E3BB
	{
		private new readonly ObservedGrenadeController _E000;

		public _E722(Player.GrenadeController _E000)
			: base(_E000)
		{
			this._E000 = _E000 as ObservedGrenadeController;
		}

		public override void Update(float deltaTime)
		{
			Queue<_E4D8> queue = _E000.m__E000;
			if (queue.Count != 0)
			{
				_E4D8 obj = queue.Dequeue();
				if (obj.ExamineWeapon)
				{
					_E138();
				}
				if (obj.PullRingForHighThrow)
				{
					_E190();
				}
				if (obj.PullRingForLowThrow)
				{
					_E192();
				}
			}
			base.Update(deltaTime);
		}
	}

	private class _E723 : _E3BC
	{
		private new readonly ObservedGrenadeController _E000;

		public _E723(Player.GrenadeController _E000)
			: base(_E000)
		{
			this._E000 = _E000 as ObservedGrenadeController;
		}

		public override void Update(float deltaTime)
		{
			Queue<_E4D8> queue = _E000.m__E000;
			if (queue.Count != 0 && queue.Dequeue().HighThrow)
			{
				_E191();
			}
			base.Update(deltaTime);
		}
	}

	private class _E724 : _E3BD
	{
		private new readonly ObservedGrenadeController _E000;

		public _E724(Player.GrenadeController _E000)
			: base(_E000)
		{
			this._E000 = _E000 as ObservedGrenadeController;
		}

		public override void Update(float deltaTime)
		{
			Queue<_E4D8> queue = _E000.m__E000;
			if (queue.Count != 0 && queue.Dequeue().LowThrow)
			{
				_E193();
			}
			base.Update(deltaTime);
		}
	}

	private new readonly Queue<_E4D8> m__E000 = new Queue<_E4D8>(100);

	internal new static ObservedGrenadeController _E000(ObservedPlayer _E000, _E31D _E001)
	{
		return Player.GrenadeController._E000<ObservedGrenadeController>(_E000, _E001);
	}

	internal static ObservedGrenadeController _E001(ObservedPlayer _E000, string _E001)
	{
		_E31D obj = ((!string.IsNullOrEmpty(_E001)) ? (((Player)_E000)._E003.Inventory.Equipment._E000(_E001) as _E31D) : null);
		if (obj != null)
		{
			return ObservedGrenadeController._E000(_E000, obj);
		}
		throw new Exception(_E914._E000(42063));
	}

	public void _E2B1(_E519 _E000)
	{
		_E4D8 grenadePacket = _E000.GrenadePacket;
		this.m__E000.Enqueue(grenadePacket);
	}

	protected override Dictionary<Type, OperationFactoryDelegate> GetOperationFactoryDelegates()
	{
		Dictionary<Type, OperationFactoryDelegate> operationFactoryDelegates = base.GetOperationFactoryDelegates();
		operationFactoryDelegates[typeof(_E3BB)] = () => new _E722(this);
		operationFactoryDelegates[typeof(_E3BC)] = () => new _E723(this);
		operationFactoryDelegates[typeof(_E3BD)] = () => new _E724(this);
		return operationFactoryDelegates;
	}

	[CompilerGenerated]
	private new Player._E3C1 _E002()
	{
		return new _E722(this);
	}

	[CompilerGenerated]
	private new Player._E3C1 _E003()
	{
		return new _E723(this);
	}

	[CompilerGenerated]
	private new Player._E3C1 _E004()
	{
		return new _E724(this);
	}
}
