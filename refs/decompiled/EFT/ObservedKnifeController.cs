using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace EFT;

internal sealed class ObservedKnifeController : NetworkPlayer.NetworkKnifeController, ObservedPlayer._E727
{
	private class _E739 : _E3C7
	{
		private new readonly ObservedKnifeController _E000;

		public _E739(Player.KnifeController _E000)
			: base(_E000)
		{
			this._E000 = _E000 as ObservedKnifeController;
		}

		public override void Update(float deltaTime)
		{
			base.Update(deltaTime);
			Queue<_E4D9> queue = _E000.m__E000;
			if (queue.Count != 0)
			{
				_E4D9 obj = queue.Dequeue();
				if (obj.ExamineWeapon)
				{
					_E138();
				}
				if (obj.MakeKnifeKick)
				{
					_E19E();
				}
			}
		}
	}

	private new readonly Queue<_E4D9> m__E000 = new Queue<_E4D9>(100);

	internal new static ObservedKnifeController _E000(ObservedPlayer _E000, _E2AC _E001)
	{
		return Player.KnifeController._E000<ObservedKnifeController>(_E000, _E001);
	}

	internal new static ObservedKnifeController _E001(ObservedPlayer _E000, string _E001)
	{
		_E2AC obj = ((!string.IsNullOrEmpty(_E001)) ? (((Player)_E000)._E003.Inventory._E001(_E001) as _E2AC) : null);
		if (obj != null)
		{
			return ObservedKnifeController._E000(_E000, obj);
		}
		throw new Exception(_E914._E000(42063));
	}

	public void _E2B1(_E519 _E000)
	{
		_E4D9 knifePacket = _E000.KnifePacket;
		this.m__E000.Enqueue(knifePacket);
	}

	protected override Dictionary<Type, OperationFactoryDelegate> GetOperationFactoryDelegates()
	{
		Dictionary<Type, OperationFactoryDelegate> operationFactoryDelegates = base.GetOperationFactoryDelegates();
		operationFactoryDelegates[typeof(_E3C7)] = () => new _E739(this);
		return operationFactoryDelegates;
	}

	[CompilerGenerated]
	private new Player._E3C1 _E002()
	{
		return new _E739(this);
	}
}
