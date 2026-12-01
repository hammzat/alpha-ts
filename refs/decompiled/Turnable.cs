using EFT;
using EFT.Ballistics;
using UnityEngine;

public abstract class Turnable : MonoBehaviour
{
	public enum State
	{
		TurningOn,
		TurningOff,
		On,
		Off,
		Destroyed
	}

	public string Id;

	public State LampState;

	public BallisticCollider BallisticCollider;

	public virtual void _E0BD(State _E000)
	{
		LampState = _E000;
	}

	public void _E000()
	{
		if ((bool)BallisticCollider)
		{
			BallisticCollider._E000 += _E001;
		}
		if (_E049<GameWorld>.Instantiated)
		{
			_E049<GameWorld>.Instance._E006(this);
		}
	}

	private void _E001(_E4DC _E000)
	{
		_E049<GameWorld>.Instance._E05D(this, State.Destroyed);
		if (BallisticCollider != null)
		{
			BallisticCollider._E000 -= _E001;
		}
	}

	public virtual void _E0BC(float _E000)
	{
	}
}
