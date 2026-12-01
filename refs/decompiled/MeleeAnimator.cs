using System;
using UnityEngine;

public class MeleeAnimator : ObjectInHandsAnimator
{
	public event Action _E000;

	public void _E000(bool _E000)
	{
		base.Animator.SetBool(_E914._E000(52571), _E000);
	}

	public void _E001(bool _E000)
	{
		base.Animator.SetBool(_E914._E000(52574), _E000);
	}

	public void _E002(int _E000)
	{
		base.Animator.SetInteger(_E914._E000(52550), _E000);
	}

	public void _E003(bool _E000)
	{
		base.Animator.SetBool(_E914._E000(52558), _E000);
	}

	public void _E004(int _E000)
	{
		base.Animator.SetInteger(_E914._E000(52533), _E000);
	}

	public void _E005(int _E000)
	{
		base.Animator.SetInteger(_E914._E000(52514), _E000);
	}

	public void _E006(bool _E000)
	{
		base.Animator.SetBool(_E914._E000(52522), _E000);
	}

	public void _E007()
	{
		Debug.Log(_E914._E000(52499));
		if (_E000 != null)
		{
			_E000();
		}
	}

	public void _E008()
	{
		if (_E000 != null)
		{
			_E000();
		}
	}

	public void _E009()
	{
		if (_E000 != null)
		{
			_E000();
		}
	}
}
